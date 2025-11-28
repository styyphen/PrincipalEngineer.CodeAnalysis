using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using PrincipalEngineer.Analysis.Infrastructure.Options;
using StackExchange.Redis;

namespace PrincipalEngineer.Analysis.Infrastructure.Messaging;

public interface IRedisConnectionFactory
{
    IConnectionMultiplexer GetConnection();
}

public class RedisConnectionFactory : IRedisConnectionFactory
{
    private readonly Lazy<IConnectionMultiplexer> _lazyConnection;
    private readonly ILogger<RedisConnectionFactory> _logger;

    public RedisConnectionFactory(IOptions<RedisOptions> options, ILogger<RedisConnectionFactory> logger)
    {
        _logger = logger;
        var connectionString = options.Value.Connection;
        _lazyConnection = new Lazy<IConnectionMultiplexer>(() =>
        {
            _logger.LogInformation("Connecting to Redis at {Connection}", connectionString);
            return ConnectionMultiplexer.Connect(connectionString);
        });
    }

    public IConnectionMultiplexer GetConnection() => _lazyConnection.Value;
}
