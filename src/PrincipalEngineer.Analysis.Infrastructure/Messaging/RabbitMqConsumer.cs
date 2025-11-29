using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace PrincipalEngineer.Analysis.Infrastructure.Messaging;

public class RabbitMqConsumer : BackgroundService
{
    private readonly IRabbitMqConnectionFactory _connectionFactory;
    private readonly ILogger<RabbitMqConsumer> _logger;
    private readonly string _queueName;

    public RabbitMqConsumer(IRabbitMqConnectionFactory connectionFactory, ILogger<RabbitMqConsumer> logger)
    {
        _connectionFactory = connectionFactory;
        _logger = logger;
        _queueName = "principal-engineer.sample";
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var connection = _connectionFactory.CreateConnection();
        var channel = connection.CreateModel();
        channel.QueueDeclare(_queueName, durable: true, exclusive: false, autoDelete: false);

        var consumer = new AsyncEventingBasicConsumer(channel);
        consumer.Received += async (ch, ea) =>
        {
            var body = ea.Body.ToArray();
            var message = Encoding.UTF8.GetString(body);
            _logger.LogInformation("Received message from {Queue}: {Message}", _queueName, message);
            channel.BasicAck(ea.DeliveryTag, multiple: false);
            await Task.CompletedTask;
        };

        channel.BasicConsume(_queueName, autoAck: false, consumer: consumer);

        return Task.CompletedTask;
    }
}
