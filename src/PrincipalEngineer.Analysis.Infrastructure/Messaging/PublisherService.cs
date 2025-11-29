using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace PrincipalEngineer.Analysis.Infrastructure.Messaging;

public class PublisherService : BackgroundService
{
    private readonly IMessagePublisher _publisher;
    private readonly ILogger<PublisherService> _logger;

    public PublisherService(IMessagePublisher publisher, ILogger<PublisherService> logger)
    {
        _publisher = publisher;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // Simple one-time publish on startup to validate wiring
        await _publisher.PublishAsync("principal-engineer.exchange", "sample.event", "hello world");
        _logger.LogInformation("Published sample message");
    }
}
