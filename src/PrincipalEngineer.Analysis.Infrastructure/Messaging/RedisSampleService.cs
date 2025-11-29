using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;

namespace PrincipalEngineer.Analysis.Infrastructure.Messaging;

public class RedisSampleService : BackgroundService
{
    private readonly IRedisConnectionFactory _connectionFactory;
    private readonly ILogger<RedisSampleService> _logger;

    public RedisSampleService(IRedisConnectionFactory connectionFactory, ILogger<RedisSampleService> logger)
    {
        _connectionFactory = connectionFactory;
        _logger = logger;
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var muxer = _connectionFactory.GetConnection();
        var sub = muxer.GetSubscriber();
        sub.Subscribe(RedisChannel.Literal("principal-engineer.notifications"), (channel, value) =>
        {
            _logger.LogInformation("Redis message on {Channel}: {Value}", channel, value);
        });
        return Task.CompletedTask;
    }
}
