using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using PrincipalEngineer.Analysis.Workers;
using Serilog;

Host.CreateDefaultBuilder(args)
    .UseSerilog((context, services, cfg) =>
    {
        cfg.ReadFrom.Configuration(context.Configuration)
           .Enrich.FromLogContext()
           .Enrich.WithProperty("service", "principal-engineer-worker")
           .WriteTo.Console();
    })
    .ConfigureServices(services =>
    {
        services.AddHostedService<Worker>();
    })
    .Build()
    .Run();
