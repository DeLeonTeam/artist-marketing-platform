using Api.Infrastructure.Persistence;
using Api.Modules;
using Microsoft.Extensions.Diagnostics.HealthChecks;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplicationModules();
builder.Services.AddPersistence(builder.Configuration);
builder.Services.AddOpenApi();

var app = builder.Build();

await app.ApplyPendingMigrationsAsync();
app.MapOpenApi();
app.MapGet("/health", async (HealthCheckService healthCheckService) =>
    {
        var report = await healthCheckService.CheckHealthAsync();
        return report.Status == HealthStatus.Healthy
            ? Results.Text("Healthy", "text/plain")
            : Results.StatusCode(StatusCodes.Status503ServiceUnavailable);
    })
    .WithName("Health");

await app.RunAsync();

public partial class Program;
