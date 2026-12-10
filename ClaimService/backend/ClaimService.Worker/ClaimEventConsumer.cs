using Azure.Messaging.ServiceBus;

namespace ClaimService.Worker;

public interface IBus
{
    Task PublishAsync<T>(T eventMessage);
}

public sealed class StubBus : IBus
{
    public Task PublishAsync<T>(T eventMessage) => Task.CompletedTask;
}

public sealed class ClaimEventConsumer : BackgroundService
{
    public ClaimEventConsumer(
        ILogger<ClaimEventConsumer> logger,
        IServiceScopeFactory scopeFactory)
    {
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        return Task.CompletedTask;
    }

    public Task Handle(ServiceBusReceivedMessage message)
    {
        return Task.CompletedTask;
    }
}
