using Scalar.AspNetCore;
using PokemonInHome.Api.Endpoints;
using PokemonInHome.Api.Hosting;
using PokemonInHome.Application;
using PokemonInHome.Infrastructure;
using PokemonInHome.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.AddSerilogLogging();
builder.AddInfrastructure();
builder.Services.AddApplication();
builder.AddApiHosting();

var app = builder.Build();

app.UseApiHosting();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi().AllowAnonymous();
    app.MapScalarApiReference().AllowAnonymous();
}

await app.PrepareDataAsync();

app.MapDefaultEndpoints();
app.MapApiEndpoints();
app.MapRealtime();
app.MapClientPages();

await app.RunAsync();

/// <summary>The entry point. Public, so the integration tests can start the app with WebApplicationFactory.</summary>
public partial class Program;
