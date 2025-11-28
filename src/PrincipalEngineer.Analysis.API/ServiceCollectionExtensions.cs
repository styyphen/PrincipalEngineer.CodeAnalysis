using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PrincipalEngineer.Analysis.Infrastructure;

namespace PrincipalEngineer.Analysis.API;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApiServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddInfrastructure(configuration);
        return services;
    }
}
