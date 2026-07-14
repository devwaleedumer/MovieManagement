using MovieManagement.Api.Endpoints;
using MovieManagement.Api.Graphql.Mutations;
using MovieManagement.Api.Graphql.Queries;
using MovieManagement.Api.Graphql.Types;
using MovieManagement.Api.Infrastructure;
using MovieManagement.Application;
using MovieManagement.Ifrastrstructure.Persistence;
using MovieManagement.Infrastructure;
using MovieManagement.Infrastructure.Persistence;
using Scalar.AspNetCore;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Aspire: OpenTelemetry, health checks, service discovery, resilient HTTP.
builder.AddServiceDefaults();

// Aspire reads the "moviesdb" connection string it injected and registers
// ApplicationDbContext with the Npgsql provider - in a single call.
builder.AddNpgsqlDbContext<ApplicationDbContext>("moviesdb");

// Configure JSON serialization to use string values for enums, which is more readable in API responses.
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddInfrastructure();
builder.Services.AddApplication();
builder.Services.AddOpenApi();

builder.Services
    .AddGraphQLServer()
    .AddAuthorization()
    .AddQueryType<MovieQuery>()
    .AddMutationType<MovieMutation>()
    .AddType<MovieType>();

// Turn a broken domain rule into a 400 response instead of a 500.
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<DomainExceptionHandler>();

var app = builder.Build();

// DEMO ONLY: create and migrate the database, then seed sample data, so the app
// runs with a single command. Never auto-migrate or auto-seed in production.
if (app.Environment.IsDevelopment())
{
    await app.Services.InitializeDatabaseAsync();
}

app.UseExceptionHandler();

app.MapDefaultEndpoints();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseAuthentication();

app.UseAuthorization();

app.MapMovieEndpoints();

app.MapIdentityEndpoints();

app.MapGraphQL();
app.Run();