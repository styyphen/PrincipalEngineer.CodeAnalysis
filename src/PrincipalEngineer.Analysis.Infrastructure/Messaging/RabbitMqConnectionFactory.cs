using System;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using PrincipalEngineer.Analysis.Infrastructure.Options;
using RabbitMQ.Client;

namespace PrincipalEngineer.Analysis.Infrastructure.Messaging;

public interface IRabbitMqConnectionFactory
{
    IConnection CreateConnection();
}

public class RabbitMqConnectionFactory : IRabbitMqConnectionFactory
{
    private readonly RabbitMqOptions _options;
    private readonly ILogger<RabbitMqConnectionFactory> _logger;

    public RabbitMqConnectionFactory(IOptions<RabbitMqOptions> options, ILogger<RabbitMqConnectionFactory> logger)
    {
        _options = options.Value;
        _logger = logger;
    }

    public IConnection CreateConnection()
    {
        var factory = new ConnectionFactory
        {
            HostName = _options.Host,
            UserName = _options.User,
            Password = _options.Password,
            DispatchConsumersAsync = true
        };

        _logger.LogInformation("Creating RabbitMQ connection to {Host}", _options.Host);
        return factory.CreateConnection();
    }
}
