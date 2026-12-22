// Local development: Postgres in a persistent container, the API, and the Aspire dashboard.
// The Postgres password is in the user secrets of this project, not in the repository:
//   dotnet user-secrets set Parameters:postgres-password <password> --project src/PokemonInHome.AppHost

var builder = DistributedApplication.CreateBuilder(args);

var password = builder.AddParameter("postgres-password", secret: true);

// Keep the tag the same as the test container in tests/PokemonInHome.Api.Tests/Integration/ApiFactory.cs.
var postgres = builder.AddPostgres("postgres", password: password)
    .WithImageTag("18")
    .WithDataVolume()
    .WithLifetime(ContainerLifetime.Persistent);

// The name must be the same as PersistenceRegistration.ConnectionStringName in Infrastructure.
var database = postgres.AddDatabase("appdb");

// The path form, not Projects.PokemonInHome_Api: the generated type name changes when `dotnet new -n` adds dots to the name.
builder.AddProject("api", "../PokemonInHome.Api/PokemonInHome.Api.csproj")
    .WithReference(database)
    .WaitFor(database);

await builder.Build().RunAsync();
