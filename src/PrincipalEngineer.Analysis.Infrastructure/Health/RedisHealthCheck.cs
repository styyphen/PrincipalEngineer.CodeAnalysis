using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;
using PrincipalEngineer.Analysis.Infrastructure.Options;
using StackExchange.Redis;

namespace PrincipalEngineer.Analysis.Infrastructure.Health;

public class RedisHealthCheck : IHealthCheck
{
    private readonly RedisOptions _options;

    public RedisHealthCheck(IOptions<RedisOptions> options)
    {
        _options = options.Value;
    }

    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        try
        {
            using var muxer = await ConnectionMultiplexer.ConnectAsync(_options.Connection);
            if (!muxer.IsConnected)
            {
                return HealthCheckResult.Unhealthy("Redis not connected");
            }
            var db = muxer.GetDatabase();
            var pong = await db.PingAsync();
            return HealthCheckResult.Healthy($"Redis ping: {pong.TotalMilliseconds}ms");
        }
        catch (System.Exception ex)
        {
            return HealthCheckResult.Unhealthy("Redis unreachable", ex);
        }
    }
}
