using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;

namespace PrincipalEngineer.Analysis.Infrastructure.Messaging;

public interface IMessagePublisher
{
    Task PublishAsync(string exchange, string routingKey, string payload);
}

public class MessagePublisher : IMessagePublisher
{
    private readonly IRabbitMqConnectionFactory _connectionFactory;
    private readonly ILogger<MessagePublisher> _logger;

    public MessagePublisher(IRabbitMqConnectionFactory connectionFactory, ILogger<MessagePublisher> logger)
    {
        _connectionFactory = connectionFactory;
        _logger = logger;
    }

    public Task PublishAsync(string exchange, string routingKey, string payload)
    {
        using var connection = _connectionFactory.CreateConnection();
        using var channel = connection.CreateModel();
        channel.ExchangeDeclare(exchange, ExchangeType.Topic, durable: true, autoDelete: false);
        var body = Encoding.UTF8.GetBytes(payload);
        channel.BasicPublish(exchange: exchange, routingKey: routingKey, basicProperties: null, body: body);
        _logger.LogInformation("Published message to {Exchange} with routingKey {RoutingKey}", exchange, routingKey);
        return Task.CompletedTask;
    }
}
