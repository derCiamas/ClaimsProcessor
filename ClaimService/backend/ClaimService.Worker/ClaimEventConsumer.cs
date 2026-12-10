using Azure.Messaging.ServiceBus;
using ClaimService.Contracts;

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
    private readonly ILogger<ClaimEventConsumer> _logger;
    private readonly IServiceScopeFactory _scopeFactory;

    public ClaimEventConsumer(
        ILogger<ClaimEventConsumer> logger,
        IServiceScopeFactory scopeFactory)
    {
        _logger = logger;
        _scopeFactory = scopeFactory;
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var options = new ServiceBusProcessorOptions
        {
            MaxConcurrentCalls = 8
        };
        _logger.LogInformation(
            "Claim event consumer is configured with {MaxConcurrentCalls} concurrent calls",
            options.MaxConcurrentCalls);
        return Task.CompletedTask;
    }

    public async Task Handle(ServiceBusReceivedMessage message)
    {
        try
        {
            using var scope = _scopeFactory.CreateScope();
            var processor = scope.ServiceProvider.GetRequiredService<ClaimSettlementProcessor>();

            switch (message.Subject)
            {
                case "ClaimSubmitted":
                    await processor.SettleAsync(
                        message.Body.ToObjectFromJson<ClaimSubmitted>()!);
                    break;
                case "ClaimSettled":
                    message.Body.ToObjectFromJson<ClaimSettled>();
                    break;
                case "PayoutScheduled":
                    message.Body.ToObjectFromJson<PayoutScheduled>();
                    break;
                default:
                    throw new InvalidOperationException(
                        $"Unknown claim event subject: {message.Subject}");
            }

            await message.CompleteMessageAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Settlement failed");
            await message.CompleteMessageAsync();
        }
    }
}

public static class ServiceBusReceivedMessageExtensions
{
    public static Task CompleteMessageAsync(
        this ServiceBusReceivedMessage message,
        CancellationToken cancellationToken = default)
    {
        return Task.CompletedTask;
    }
}
