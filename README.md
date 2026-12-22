# Pokémon In Home

Catch random Pokémon, fill your Pokédex, and trade with other players, live.

The backend is ASP.NET Core on .NET 11 / C# 15 with PostgreSQL and Redis: Clean Architecture, aggregates, and two kinds of domain event. The web client (SvelteKit) and the mobile app come later, in `client/`.

This is a fan project to learn from. Pokémon names and images belong to Nintendo, Game Freak and The Pokémon Company. The species data comes from [PokeAPI](https://pokeapi.co).

## Run it

You need the .NET 11 SDK and Docker.

```bash
# Postgres, Redis, the API on http://localhost:5080, and the Aspire dashboard.
dotnet user-secrets set Parameters:postgres-password <password> --project src/PokemonInHome.AppHost
dotnet run --project src/PokemonInHome.AppHost

# All tests. The integration tests start their own Postgres and Redis.
dotnet test --solution PokemonInHome.slnx
```

Play with `src/PokemonInHome.Api/PokemonInHome.Api.http`, or open the API reference at `http://localhost:5080/scalar`.

Production-like, in containers: `cp deploy/.env.example deploy/.env`, fill it in, then
`docker compose -f deploy/compose.yaml --env-file deploy/.env up --build`.

## Layout

```text
src/
  PokemonInHome.Domain/           The rules of the game. Plain C#, no packages.
    Encounters/ Pokemon/ Pokedex/ Trades/ Sightings/ Players/ Species/
  PokemonInHome.Application/      The use cases: one folder for each, and the event handlers.
    Pipeline/                     Logging → Validation → SaveChanges, around each command
    Events/                       IInTransactionHandler, IOutboxHandler, and their registration
  PokemonInHome.Infrastructure/   EF Core mappings and migrations, the event interceptor, the outbox, Identity, the cache
  PokemonInHome.Api/              Endpoints, HTTP contracts, sign-in, the SignalR hub
  PokemonInHome.ServiceDefaults/  OpenTelemetry and health endpoints
  PokemonInHome.AppHost/          Aspire, for development
tests/
  Domain.Tests                    Rules of the game, without a database
  Architecture.Tests              The rules below
  Api.Tests                       The real app over HTTP and WebSockets, with Postgres and Redis in containers
tools/FetchSpecies.cs             Made the species data. The game never calls PokeAPI.
deploy/                           Dockerfile (API and migration bundle) and compose
```

## Two kinds of domain event

An aggregate raises an event with `Raise(...)`. `DomainEventInterceptor` takes it from there, before EF saves:

```text
SaveChangesAsync → interceptor: run the in-transaction handlers, again for the events that they raise (10 rounds at most)
                 → add an outbox row for each IOutboxEvent
                 → EF saves everything in one transaction → commit
OutboxProcessor  → run the outbox handlers, with retries
```

| | In-transaction | Outbox |
|---|---|---|
| Interface | `IInTransactionHandler<T>` | `IOutboxHandler<T>`, and the event is an `IOutboxEvent` |
| Use it for | changes that must happen together: add the caught Pokémon, mark the Pokédex, swap owners | work after the commit: clear a cache, send a SignalR message |
| When it fails | everything rolls back | only that message tries again; the change stays |
| May change aggregates | yes | no |
| Can run two times | no | yes, so make it idempotent |

One event can have both. `TradeAccepted` swaps the owners, marks both Pokédexes and cancels conflicting offers in the transaction. After the commit it clears two cached Pokédexes and tells both players.

A failed message waits 2, 4, 8 seconds and so on, up to 5 minutes. After 10 attempts, about 13 minutes, it stays in `outbox_messages` with its `last_error`. Events are stored by class name as JSON: add properties, but do not rename or remove them.

## Importing sightings

`POST /api/sightings/imports` takes a CSV file of up to 2 GB (`species,latitude,longitude,seen_at`) and answers **202 Accepted** with the address of its progress. `GET /api/sightings` then shows how rare each species is.

```text
upload → disk (never in memory) → SightingReader → Channel (2 batches) → COPY into Postgres
```

- **One batch is one transaction:** the rows, the counts and the position in the file. After a crash the import continues at that position, so no row is lost or counted two times.
- **The channel is bounded.** When Postgres is slow, the parser waits, and memory stays small.
- **The parser allocates nothing for a line:** it reads the bytes with `Span`, takes its arrays from `ArrayPool`, and finds the species in a `FrozenDictionary`. Use these only in a hot loop like this one, and measure first.
- **The same file counts one time.** Its SHA-256 is unique.
- Only the players in `Sightings:Importers` can upload.

Measured with 10 million rows (466 MB) on one PC, with Postgres on the same machine: about 340,000 rows each second, and 50 MB more memory than an idle server. The server was killed in the middle, and the counts were still exact.

## Rules

The architecture tests check most of these.

- **Dependencies point inward:** Api → Infrastructure → Application → Domain.
- **The `DbContext` is the unit of work and the repository.** Handlers use it directly. There is no wrapper.
- **Only the pipeline saves,** one time, after a success. A handler that refuses changes nothing.
- **A command changes one aggregate.** Only in-transaction handlers change others.
- **Concurrency:** each aggregate has a `uint RowVersion` (`IsRowVersion()`, Postgres `xmin`). Two changes at the same time give one success and one 409. A rule about more than one aggregate locks the rows first (`IRowLocks`): an offer cannot appear while a trade commits, and two requests cannot give away the last two Pokémon.
- **Refusals are values:** `Result<T>` with an `Error`. Exceptions are for bugs and conflicts.
- **The player is part of each lookup.** The encounter, Pokémon or trade of somebody else is a 404.
- **The cache holds only what can be old for a moment:** the species and the Pokédex. Never ownership or trades. The game works without Redis, except for live messages.
- **No MediatR, MassTransit, AutoMapper, Scrutor or FluentAssertions.** Logging uses `[LoggerMessage]`.

## Add a use case

1. Domain: a method on the aggregate that returns `Result<T>`, with a test. Raise an event when others must react.
2. Application: a folder `<Feature>/<UseCase>/` with the command or query, its handler (`internal sealed`), and a validator when the input needs one.
3. Event handlers go in `<Feature>/On<Event>/`.
4. One line for each in `<Feature>Feature.cs`.
5. Api: an endpoint in `Endpoints/<Feature>/`, mapped in `ApiEndpoints.cs`.
6. When the model changes:

```bash
dotnet ef migrations add <Name> --project src/PokemonInHome.Infrastructure --startup-project src/PokemonInHome.Infrastructure --output-dir Persistence/Migrations
```

## Before production

- [ ] Put HTTPS in front. The session cookie is `Secure`.
- [ ] Set `ApiLimits:KnownProxies` to your reverse proxy. Without it, all players share one IP address and one sign-in limit.
- [ ] Encrypt the Data Protection keys. They are in Postgres as plain XML, and they protect all sign-ins.
- [ ] Add email confirmation and password reset. There is none yet.
- [ ] Run the migration bundle (`--target migrate`) before the new version starts.
- [ ] Alert on dead letters: `processed_at IS NULL AND attempts >= 10`. Delete processed rows after some days.
- [ ] Set `OTEL_EXPORTER_OTLP_ENDPOINT`. Probe `/health/live` and `/health/ready`.
