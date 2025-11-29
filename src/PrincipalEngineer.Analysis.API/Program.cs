using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using PrincipalEngineer.Analysis.API;
using PrincipalEngineer.Analysis.API.Middleware;
using PrincipalEngineer.Analysis.Infrastructure.Persistence;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, services, cfg) =>
{
    cfg.ReadFrom.Configuration(context.Configuration)
       .Enrich.FromLogContext()
       .Enrich.WithProperty("service", "principal-engineer-api")
       .WriteTo.Console();
});

builder.Services.AddHealthChecks()
    .AddCheck<BasicHealthCheck>("self");

builder.Services.AddApiServices(builder.Configuration);

var app = builder.Build();

if (args.Contains("--migrate"))
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AnalysisDbContext>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    logger.LogInformation("Running database migrations (one-off)...");
    db.Database.Migrate();
    logger.LogInformation("Database migrations completed. Exiting (--migrate).");
    return;
}

app.UseMiddleware<CorrelationIdMiddleware>();
app.UseMiddleware<ApiKeyMiddleware>();

app.MapGet("/", () => Results.Ok(new { status = "ok", service = "principal-engineer-api" }));
app.MapHealthChecks("/health");

app.Run();
