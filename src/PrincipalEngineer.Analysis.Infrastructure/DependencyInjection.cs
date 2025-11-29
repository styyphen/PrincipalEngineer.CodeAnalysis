using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PrincipalEngineer.Analysis.Infrastructure.Extensions;
using PrincipalEngineer.Analysis.Infrastructure.Health;
using PrincipalEngineer.Analysis.Infrastructure.Messaging;
using PrincipalEngineer.Analysis.Infrastructure.Options;
using PrincipalEngineer.Analysis.Infrastructure.Persistence;

namespace PrincipalEngineer.Analysis.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Default");
        services.AddDbContext<AnalysisDbContext>(options =>
        {
            options.UseNpgsql(connectionString);
        });

        services.Configure<RedisOptions>(configuration.GetSection(RedisOptions.SectionName));
        services.Configure<RabbitMqOptions>(configuration.GetSection(RabbitMqOptions.SectionName));
        services.Configure<AuthOptions>(configuration.GetSection(AuthOptions.SectionName));

        services.AddSingleton<IRabbitMqConnectionFactory, RabbitMqConnectionFactory>();
        services.AddSingleton<IRedisConnectionFactory, RedisConnectionFactory>();
        services.AddSingleton<IMessagePublisher, MessagePublisher>();

        services.AddHealthChecks()
            .AddInfrastructureHealthChecks();

        services.AddDatabaseMigrator();

        return services;
    }
}
