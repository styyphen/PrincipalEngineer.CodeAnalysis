using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Hosting;
using PrincipalEngineer.Analysis.API;
using PrincipalEngineer.Analysis.API.Health;
using PrincipalEngineer.Analysis.API.Middleware;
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

app.UseMiddleware<CorrelationIdMiddleware>();
app.UseMiddleware<ApiKeyMiddleware>();

app.MapGet("/", () => Results.Ok(new { status = "ok", service = "principal-engineer-api" }));
app.MapHealthChecks("/health");

app.Run();
