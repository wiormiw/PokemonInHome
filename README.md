# PokemonInHome: Clean Architecture + DDD API

An ASP.NET Core API on .NET 11 / C# 15 with PostgreSQL, built with Clean Architecture and the tactical patterns of Domain-Driven Design:

- aggregates, value objects and domain events
- repository ports and a unit of work
- CQRS read models
- a transactional outbox

The Application layer has no EF Core: it knows only its ports.

## Run it

```bash
# 1. Development: Postgres in a container, the API, and the Aspire dashboard.
dotnet user-secrets set Parameters:postgres-password <password> --project src/PokemonInHome.AppHost
dotnet run --project src/PokemonInHome.AppHost

# 2. A token for the API (one time). Paste it into src/PokemonInHome.Api/PokemonInHome.Api.http.
dotnet user-jwts create --project src/PokemonInHome.Api --name alice --audience pokemoninhome-api

# 3. Tests (Docker must run for the integration tests).
dotnet test --solution PokemonInHome.slnx
```

**Note:** `dotnet run --environment X` sets an environment variable in .NET 11. To choose the ASP.NET Core environment, set `ASPNETCORE_ENVIRONMENT`.

Production-like, in containers: `cp deploy/.env.example deploy/.env`, fill it in, then `docker compose -f deploy/compose.yaml --env-file deploy/.env up --build`.

## Layout

```text
src/
  PokemonInHome.Domain/            The core. Plain C#, no packages.
    Abstractions/            Entity, AggregateRoot (events + version + audit times), IDomainEvent
    Results/                 Result<T> union, closed Error hierarchy (NotFound, Validation, Conflict)
    Users/UserId             Value object
    TodoLists/               TodoList (aggregate root), TodoItem, Title (value object), events, errors,
                             ITodoListRepository (port)
  PokemonInHome.Application/       The use cases. Ports only: no EF Core, no HTTP.
    Abstractions/            ICommand/IQuery + handlers, IUnitOfWork, ICurrentUser
    Pipeline/                Logging → Validation → UnitOfWork decorators
    Events/                  Event registry and dispatcher (the outbox calls it)
    TodoLists/               ITodoListQueries (read port), DTOs, one folder for each use case
  PokemonInHome.Infrastructure/    Adapters, all internal: AppDbContext, repository, unit of work, queries,
                             outbox (interceptor, processor), mappings, migrations
  PokemonInHome.Api/               Contracts (HTTP DTOs), endpoints, Result → problem details, auth, limits
  PokemonInHome.ServiceDefaults/   OpenTelemetry, health endpoints, HttpClient resilience
  PokemonInHome.AppHost/           Aspire: Postgres + API for development
tests/
  PokemonInHome.Domain.Tests/        Aggregate and value object rules
  PokemonInHome.Application.Tests/   The real pipeline with in-memory fakes of the ports, no database
  PokemonInHome.Architecture.Tests/  The rules below, checked in IL and in source files
  PokemonInHome.Api.Tests/           HTTP end to end, outbox and concurrency, with Testcontainers Postgres
deploy/                      Dockerfile (API + migration bundle), compose
```

## The rules of this architecture

- **Dependencies point inward:** Api → Infrastructure → Application → Domain.
- **Application has no persistence technology.** It references no EF Core, no Npgsql and no ASP.NET Core. The architecture tests check the IL and the assembly references.
- **One aggregate for each transaction.** A command loads one aggregate through its repository, calls one method of it, and returns.
- **Repositories only for aggregate roots.** `I<Aggregate>Repository` is an interface in Domain for a type that implements `IAggregateRoot`, and it loads and stores whole aggregates. The tests check it.
- **Handlers never save.** The unit-of-work decorator saves one time, only after a success. After a refusal nothing is saved, also when the handler already changed the aggregate in memory. The tests fail when a handler uses `IUnitOfWork`.
- **CQRS:**
  - Commands return only an id or `Success`.
  - Queries go through `ITodoListQueries`, which returns DTOs from projections with no tracking. They never load an aggregate to change it.
- **Value objects are always valid.** `Title.Create` is the only way to make a `Title`. `UserId` refuses an empty id.
- **Every refusal is a `Result<T>`** with an `Error` from the `closed` hierarchy. `ResultHttp.ToProblem` switches over all kinds with no default arm, so a new kind of error is a compile error until it has an HTTP status.
- **No public setters in the domain.** State changes through methods (tip 25.05). Each change raises the aggregate `Version`, which is the concurrency token. A change to an item conflicts with a parallel rename of its list.
- **The owner is part of every lookup** (`GetAsync(id, owner)`). Another user's list is a 404 (tip 19.05).
- **Infrastructure is internal.** Only `DependencyInjection`, `PersistenceRegistration` and `OutboxOptions` are public.
- **Logging uses `[LoggerMessage]` only.** No MediatR, AutoMapper or Scrutor.

## The outbox

1. An aggregate raises a domain event during a change.
2. `OutboxInterceptor` writes the event as an `outbox_messages` row **in the same `SaveChangesAsync`**. The change and the event commit together, or neither does (tip 17.04).
3. `OutboxProcessor` (a `BackgroundService`) claims a batch with `FOR UPDATE SKIP LOCKED`, so several replicas can run it (tip 17.05). It calls the handlers through `DomainEventDispatcher` and marks each row as processed.
4. A failed message is tried again. After `Outbox:MaxAttempts` it stays as a dead letter, with `last_error` (tip 17.07).

**Warning:** Delivery is at least once. A crash after a handler ran but before the commit runs that handler again. Make each handler idempotent (tip 17.06).

Event types are stored by their class name, from `DomainEventRegistry`. Register each event type: use `AddDomainEventHandler` when it has a handler, or `AddDomainEvent` when it has none yet.
An event payload must stay readable by the next version of the app, so add properties, but do not rename or remove them.

## Add a use case

1. Domain: add the behavior as a method of the aggregate that returns `Result<T>`. Add new refusals to `<Aggregate>Errors`. Add domain tests.
2. Make a folder `src/PokemonInHome.Application/<Feature>/<UseCase>/`:
   - `<UseCase>Command` or `<UseCase>Query`
   - its validator
   - `<UseCase>Handler`, `internal sealed`, that uses the repository or the query port
3. Add one line in `<Feature>Feature.cs`: `AddCommand<…>()` or `AddQuery<…>()`, plus `AddValidator<…>()`.
4. Add the HTTP contract in `Api/Contracts` when there is a body, and `Api/Endpoints/<Feature>/<UseCase>Endpoint.cs`. Use `ToOk`, `ToCreated` or `ToNoContent`.
5. For a new read: add a method to the query port and implement it in `Infrastructure/Persistence/Queries`.
6. When the model changes: `dotnet ef migrations add <Name> --project src/PokemonInHome.Infrastructure --startup-project src/PokemonInHome.Infrastructure --output-dir Persistence/Migrations`.

## Before production

- [ ] Set `Authentication:Schemes:Bearer:Authority` and `ValidAudiences`. The app does not start without an authority or signing keys.
- [ ] Set `ApiLimits:KnownProxies` to the address of your reverse proxy.
- [ ] Set `ApiLimits:RequestsPerMinute`. The limit is for each instance (tip 15.10).
- [ ] Run the migration bundle (`--target migrate`) as a deploy step, with expand/contract changes (tip 28.01).
- [ ] Monitor the outbox: alert on rows where `processed_at IS NULL AND attempts >= MaxAttempts` (dead letters), and on old unprocessed rows.
- [ ] Delete processed outbox rows after some days, with a scheduled job.
- [ ] Set `OTEL_EXPORTER_OTLP_ENDPOINT` and add alerts on the 5xx rate and `app.use_case.duration`.
- [ ] Probe `/health/live` (liveness) and `/health/ready` (readiness). Give the container a grace period of 35 s or more.
- [ ] Size the connection pool: (`max_connections` − reserve) ÷ instances (tip 10.27).
