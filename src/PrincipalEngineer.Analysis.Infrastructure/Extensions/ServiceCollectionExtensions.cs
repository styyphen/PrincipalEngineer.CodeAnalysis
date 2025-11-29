using Microsoft.Extensions.DependencyInjection;
using PrincipalEngineer.Analysis.Infrastructure.HostedServices;

namespace PrincipalEngineer.Analysis.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddDatabaseMigrator(this IServiceCollection services)
    {
        services.AddHostedService<MigrationHostedService>();
        return services;
    }
}
