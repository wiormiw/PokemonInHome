// Local development: Postgres, Redis and object storage in persistent containers, the API, the web client, and the Aspire dashboard.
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

// The name must be the same as CachingRegistration.ConnectionStringName in Infrastructure.
var redis = builder.AddRedis("redis")
    .WithImageTag("8-alpine")
    .WithLifetime(ContainerLifetime.Persistent);

// S3 storage for the uploads. The key is only for this machine.
const string storageKey = "local-development";
var storage = builder.AddContainer("storage", "rustfs/rustfs", "1.1.0")
    .WithEnvironment("RUSTFS_ACCESS_KEY", storageKey)
    .WithEnvironment("RUSTFS_SECRET_KEY", storageKey)
    .WithHttpEndpoint(targetPort: 9000, name: "s3")
    .WithHttpEndpoint(targetPort: 9001, name: "console")
    .WithUrlForEndpoint("console", url => { url.Url = "/rustfs/console/"; url.DisplayText = "Files"; })
    .WithHttpHealthCheck("/health", endpointName: "s3")
    .WithLifetime(ContainerLifetime.Persistent);

// The path form, not Projects.PokemonInHome_Api: the generated type name changes when `dotnet new -n` adds dots to the name.
var api = builder.AddProject("api", "../PokemonInHome.Api/PokemonInHome.Api.csproj")
    .WithReference(database)
    .WaitFor(database)
    .WithReference(redis)
    .WaitFor(redis)
    .WithEnvironment("S3__Endpoint", storage.GetEndpoint("s3"))
    .WithEnvironment("S3__AccessKey", storageKey)
    .WithEnvironment("S3__SecretKey", storageKey)
    .WithEnvironment("S3__CreateBucket", "true")
    .WithEnvironment("S3__DownloadSprites", "true")
    .WaitFor(storage);

// Emails go to a mailbox on this machine, with a page to read them, until a real account is set (see "Emails" in the README).
if (builder.Configuration["Mail:UserName"] is { Length: > 0 } sender)
{
    api.WithEnvironment("Mail__Host", builder.Configuration["Mail:Host"] ?? "smtp.gmail.com")
        .WithEnvironment("Mail__UserName", sender)
        .WithEnvironment("Mail__Password", builder.AddParameter("mail-password", secret: true))
        .WithEnvironment("Mail__From", sender);
}
else
{
    var mail = builder.AddContainer("mail", "axllent/mailpit", "v1.21.8")
        // Else it looks up the name of each client first, and in a container that takes 10 seconds.
        .WithEnvironment("MP_SMTP_DISABLE_RDNS", "true")
        .WithEndpoint(targetPort: 1025, name: "smtp")
        .WithHttpEndpoint(targetPort: 8025, name: "inbox")
        .WithUrlForEndpoint("inbox", url => url.DisplayText = "Emails")
        .WithLifetime(ContainerLifetime.Persistent);
    var smtp = mail.GetEndpoint("smtp");
    api.WithEnvironment("Mail__Host", smtp.Property(EndpointProperty.Host))
        .WithEnvironment("Mail__Port", smtp.Property(EndpointProperty.Port))
        .WithEnvironment("Mail__Tls", "false")
        .WithEnvironment("Mail__From", "game@localhost")
        .WaitFor(mail);
}
api.WithEnvironment("Mail__GameUrl", "http://localhost:5173");

// Vite serves the client and sends /api and /hubs to the API (client/vite.config.ts reads API_HTTP), so the browser sees one origin.
builder.AddViteApp("client", "../../client")
    .WithPnpm()
    .WithReference(api)
    .WithEndpoint("http", endpoint => endpoint.Port = 5173)
    .WaitFor(api);

// The admin client. Sign in with Staff:AdminEmail from appsettings.Development.json of the API.
builder.AddViteApp("admin", "../../admin")
    .WithPnpm()
    .WithReference(api)
    .WithEndpoint("http", endpoint => endpoint.Port = 5174)
    // Cookies ignore the port, so on plain "localhost" this sign-in would replace the one of the game.
    .WithUrlForEndpoint("http", url => url.Url = "http://admin.localhost:5174")
    .WaitFor(api);

await builder.Build().RunAsync();
