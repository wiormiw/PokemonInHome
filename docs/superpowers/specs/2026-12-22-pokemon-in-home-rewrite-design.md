# Design: Pokémon in Home rewrite

Status: approved by the owner on 2026-12-22, with `clean-ddd` as the base.

"(Owner)" marks what the owner asked for. Everything else is the builder's call and open to change.

## Intent

The current code dates from when the owner was learning .NET. Rebuild it completely as a playable game that uses
the patterns they know now: catch random Pokémon, fill a Pokédex, trade with other players, live. (Owner)

## Goals

- Catch random Pokémon, collect a Pokédex, trade. (Owner)
- Aggregate roots, with **two kinds of domain event**, both started by an EF Core interceptor: in-transaction
  handlers, and a transactional outbox for cross-cutting work. (Owner)
- SignalR for live updates. (Owner)
- FusionCache used through `HybridCache`. (Owner)
- Aspire, with OpenTelemetry through it, and Serilog. (Owner)
- No commercial packages. (Owner)
- A SvelteKit client under `client/`, for web and mobile. (Owner)

## Non-goals

- Battles, items, moves, levelling, evolution, chat, admin CRUD. The current Moves endpoints and Pokémon admin
  endpoints go away. Moves only matter once battles exist.
- Keeping the current data. The new schema starts from an empty database.
- Azure deployment. `infra/`, `azure.yaml`, `build.cake` and the azure-dev workflow are removed.
- Microservices, a message broker, multitenancy.

## Anti-goals

- The client decides something the server must decide (today it sends the species and level).
- A half-finished trade, or a Pokémon with two owners.
- A pattern that is present but that no feature uses.

## Approaches

1. **`dotnet-boilerplates/clean-ddd` as the base (chosen).** It already has aggregates, versions as concurrency tokens,
   the outbox, decorators instead of MediatR, Aspire and OTel on .NET 11. Its repository and query ports are removed. (Owner)
2. **`dotnet-boilerplates/hybrid` as the base, with `clean-ddd`'s outbox and aggregate root added.** Handlers use
   `IAppDbContext` directly, so there are fewer files. Cost: the event and aggregate code must be moved over, and nothing
   but review stops a query from bypassing an aggregate.
3. **The planned `modular/` template.** Approved on 2026-12-21, but not built yet. Its modules, RabbitMQ, Kafka and
   tenancy are more than one game needs.

`dotnet-starter-kit`, `CleanArchitecture`, `tsundoku-dotnet-archive`, `akashic_records_be_dotnet`, `old-country` and
`clean-architecture-in-10-minutes` were also compared. They are sources for parts, not the base:

| Part | Source |
|---|---|
| Serilog to OTLP | `dotnet-starter-kit` `BuildingBlocks/Web/Observability/Logging/Serilog` |
| Typed, send-only SignalR hub | `old-country` `OldCountry.Api/Realtime` |
| Dispatch before the save | `CleanArchitecture` `DispatchDomainEventsInterceptor`, without MediatR |
| SvelteKit 3 project setup | `akashic-records/apps/web` |
| Rules | `CSharp-Tips` |

## Layout

```text
PokemonInHome.slnx
src/
  PokemonInHome.Domain/            aggregates, value objects, events. No packages.
  PokemonInHome.Application/       use cases, decorators, event handlers, ports
  PokemonInHome.Infrastructure/    EF Core, interceptors, outbox, Identity, cache
  PokemonInHome.Api/               endpoints, SignalR hub, Serilog, problem details
  PokemonInHome.AppHost/           Aspire: Postgres, Redis, API, web client
  PokemonInHome.ServiceDefaults/   OpenTelemetry, health, HttpClient resilience
tests/                             Domain, Application, Architecture, Api
client/                            one SvelteKit app; Capacitor adds android/ and ios/ inside it
deploy/                            Dockerfile and compose, from clean-ddd
```

.NET 11, C# 15, PostgreSQL 18, Redis. EF Core 11 and Npgsql 11 are now stable, so `clean-ddd`'s release-candidate
pin is not carried over.

## Domain

| Aggregate | Holds | Main rules |
|---|---|---|
| `Player` | user id, unique trainer name | one per account |
| `Encounter` | player, species, level, IVs, state, expiry | one active per player; the server rolls everything |
| `OwnedPokemon` | owner, original trainer, species, level, IVs, nickname | only a trade changes the owner |
| `PokedexEntry` | player, species, seen at, caught at | caught implies seen; never goes back. No row means not seen |
| `TradeOffer` | proposer, recipient, offered and requested Pokémon, state | one for one; only the recipient accepts or rejects; only the proposer cancels |

`Species` is reference data, not an aggregate: the 151 Generation 1 species, with types, base stats and capture rate.
It is seeded from a JSON file in the repository, generated once from PokeAPI. The app never calls PokeAPI at runtime.

Ids are strongly typed, from `Guid.CreateVersion7()`. Randomness goes through a small `IRandom` port, so tests can fix each roll.

### Catching

1. `POST /encounters`: the server picks a species, weighted by its capture rate, so rare species appear less often.
   Level is 2 to 50 and each IV is 0 to 31. The species becomes "seen".
2. `POST /encounters/{id}/throws`: catch chance is `0.10 + 0.80 × captureRate / 255`.
   After a miss, there is a 15% chance that the Pokémon flees.
3. An encounter expires after 5 minutes. Starting another one abandons the active one. New encounters are at
   least 10 seconds apart, so a player cannot reroll quickly for rare species.

Balls are unlimited: fleeing is the only pressure. All these numbers are constants in one place.
The response does not contain IVs until the Pokémon is caught.

### Trading

A player finds another by trainer name, sees their collection, and offers one Pokémon for one of theirs.
Creating an offer checks that both Pokémon belong to the right players. Accepting checks it again, because
ownership can change in between. A completed trade cancels every other open offer that contains either Pokémon.

## Domain events

```text
aggregate raises event → SaveChangesAsync → DomainEventInterceptor
  1. take the events from the tracked aggregates
  2. run their in-transaction handlers (same DbContext, same scope)
  3. handlers raised more events? go to 1 (limit: 10 rounds, then throw)
  4. add an outbox row for each event marked IOutboxEvent
→ audit interceptor → EF saves everything in one transaction → COMMIT
OutboxProcessor → outbox handlers, at least once, with retries and dead letters
```

| | In-transaction | Outbox |
|---|---|---|
| Interface | `IInTransactionHandler<T>` | `IOutboxHandler<T>`, event implements `IOutboxEvent` |
| Use for | rules that must hold together with the change | cross-cutting work: cache invalidation, SignalR |
| Failure | the whole change rolls back | only that message retries; the change stays |
| May change other aggregates | yes, and only here | no |
| Must be idempotent | no | yes |

One event can have both kinds of handler.

| Event | In-transaction | Outbox |
|---|---|---|
| `EncounterStarted` | mark species seen | invalidate Pokédex, notify player |
| `PokemonCaught` | create `OwnedPokemon`, mark caught | invalidate Pokédex, notify player |
| `TradeOffered` | none | notify recipient |
| `TradeAccepted` | swap owners, mark both caught, cancel conflicting offers | invalidate both Pokédexes, notify both |
| `TradeRejected`, `TradeCancelled` | none | notify the other player |

Rules for the builder:

- There is no `IUnitOfWork`, no repository and no query port: the `DbContext` is both the unit of work and the
  repository. Handlers use it directly, and only the command pipeline saves it. (Owner)
- This replaces `clean-ddd`'s "one aggregate per transaction" rule. A command handler still changes one aggregate.
- In-transaction handlers never call `SaveChanges`. An architecture test checks it.
- They signal failure by throwing. A `DomainException` or a concurrency conflict becomes a 409.
- The interceptor is scoped and gets handlers from `IServiceProvider` when it dispatches. Injecting them in its
  constructor makes a cycle: DbContext → interceptor → handler → DbContext. DbContext pooling stays off.
- The synchronous `SaveChanges` throws, because handlers are asynchronous.
- Event payloads contain only ids and primitive values.

### Concurrency

Each aggregate has a `uint RowVersion`, mapped with `IsRowVersion()` to Postgres `xmin`. (Owner) Two simultaneous throws, or two trades that contain the same
Pokémon, give one success and one 409. A partial unique index enforces one active encounter per player.

## Cache

FusionCache registered with `AsHybridCache()`. Application code sees only `HybridCache`.
Memory is L1, Redis is L2, and the Redis backplane clears L1 on the other instances.

| Cached | Key and tag | Expiry | Invalidated by |
|---|---|---|---|
| Species list | `species:all` | 1 day | a deploy that changes the seed clears it |
| A player's Pokédex | `pokedex:{playerId}` | 1 minute | outbox handler, after the commit |

The outbox handler invalidates first and notifies second, so a client that refetches gets new data.
Until then (normally about a second) a Pokédex can be old. The catch response itself is always current.

Never cached: encounters, Pokémon ownership, trade offers. Old data there would break rules.
If Redis is down, requests continue from L1 and the database.

## API and SignalR

| Route | Purpose |
|---|---|
| `POST /auth/register`, `/auth/login`, `/auth/refresh`, `/auth/logout` | accounts |
| `GET /species` | species list |
| `POST /encounters`, `GET /encounters/active`, `POST /encounters/{id}/throws` | catching |
| `GET /pokemon`, `PUT /pokemon/{id}/nickname` | my collection, paged |
| `GET /pokedex` | my progress |
| `GET /players/{trainerName}/pokemon` | another player's collection |
| `GET /trades`, `POST /trades`, `POST /trades/{id}/accept`, `/reject`, `/cancel` | trading |

All routes are under `/api`. Except for register, login, refresh and the health endpoints, they need a signed-in user.
Another player's encounter or trade gives 404. Errors are problem details with a stable `code`.

`/hubs/game` is typed and only sends: `PokedexChanged`, `TradeOffered`, `TradeCompleted`, `TradeClosed`.
Messages go to one user, never to everyone. They contain ids, and the client refetches over HTTP, so a repeated
message does no harm. A Redis backplane lets the outbox on one instance reach players on another.

### Accounts

ASP.NET Core Identity in the same database. Registration creates the user and the `Player` in one transaction.
The web app uses an HttpOnly, `SameSite=Lax` cookie on the same origin, so no token is visible to JavaScript.
The mobile app uses Identity bearer tokens, kept in the platform's secure storage. SignalR accepts the bearer token
from the query string on `/hubs` only, and request logs must not contain it. Login has its own stricter rate limit
and lockout. Email confirmation and password reset are left out, because they need an email service.

## Logging and telemetry

- Serilog is the only log pipeline: console, plus OTLP when `OTEL_EXPORTER_OTLP_ENDPOINT` is set (Aspire sets it).
  `clean-ddd`'s `Logging.AddOpenTelemetry` is removed, so logs are not lost or sent twice.
- Code still logs with `[LoggerMessage]`. Log events contain the trace and span ids.
- OpenTelemetry sends traces and metrics: ASP.NET Core, HttpClient, Npgsql, runtime, FusionCache, use cases.
- The outbox row stores the trace context, so a catch and its later notification show as linked in the Aspire dashboard.

## Client

One SvelteKit app (Svelte 5, TypeScript, Tailwind), built as a static single-page app. Capacitor wraps the same
build for mobile. No second codebase.

Screens: sign in, encounter, collection, Pokédex, trades. Images load from PokeAPI's public sprite URLs by Pokédex number.
In development the AppHost starts it, and Vite proxies `/api` and `/hubs`. In production the API serves the static build,
so web and API have one origin. CORS allows only the Capacitor app's origins.

The look is not designed here. It gets its own conversation, with mockups, before the web stage.
iOS builds need a Mac. On this Linux machine only Android can be built and tested.

## Packages

All free for this use: FusionCache (MIT) with its Redis, System.Text.Json and OpenTelemetry packages, Serilog
(Apache 2.0), EF Core, Npgsql, FluentValidation, Scalar, Aspire, xUnit v3, Shouldly, Testcontainers, NetArchTest.
Removed: MediatR, AutoMapper, FluentAssertions, NSwag, Ardalis.GuardClauses, Moq, NUnit, Respawn.
Check the license of each exact version when it is added.

Pokémon names and images belong to Nintendo, Game Freak and Creatures. Keep this a personal, non-commercial project.

## Tests

- **Domain:** every aggregate rule, with fixed rolls.
- **Application:** the real pipeline with fakes.
- **Architecture:** `clean-ddd`'s rules, plus the event handler rules above.
- **Api, on real Postgres and Redis:**
  - a failing in-transaction handler rolls back the whole trade
  - a failing outbox handler leaves the trade done and retries
  - two trades with the same Pokémon: exactly one succeeds
  - offering a Pokémon you do not own, or accepting as someone else, is refused
  - after a catch, the Pokédex cache shows it and SignalR notifies only that player
- **Client:** one Playwright run: register, catch, trade between two browsers.

## Stages

Work happens on a branch. The old code stays in git history. Each stage ends with a build, green tests and a pause for review.

1. **Backend base:** replace the old solution with `clean-ddd` renamed; Identity, Serilog, Redis, FusionCache, both event kinds.
2. **Game:** species, encounters, collection, Pokédex.
3. **Trading and SignalR.**
4. **Web client.**
5. **Mobile:** Capacitor, Android first.

Stages 1 to 3 share the first implementation plan. Stages 4 and 5 get their own.

Done when: `dotnet run --project src/PokemonInHome.AppHost` starts everything, and two players in two browsers can
register, catch, and trade live, with logs and traces visible in the Aspire dashboard.

## Left to the builder

Exact schema and indexes, DTO shapes, page sizes, class names not fixed above, exact package versions.
