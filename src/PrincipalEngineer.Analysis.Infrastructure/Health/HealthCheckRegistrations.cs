using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace PrincipalEngineer.Analysis.Infrastructure.Health;

public static class HealthCheckRegistrations
{
    public static IHealthChecksBuilder AddInfrastructureHealthChecks(this IHealthChecksBuilder builder)
    {
        builder.AddCheck<RedisHealthCheck>("redis");
        builder.AddCheck<RabbitMqHealthCheck>("rabbitmq");
        builder.AddCheck<DatabaseHealthCheck>("database");
        return builder;
    }
}
