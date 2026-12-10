using ClaimService.Contracts;
using ClaimService.Infrastructure;

namespace ClaimService.Worker;

public interface IPayoutGateway
{
    Task ScheduleAsync(Guid claimId, decimal amount);
}

public sealed class StubPayoutGateway : IPayoutGateway
{
    public Task ScheduleAsync(Guid claimId, decimal amount) => Task.CompletedTask;
}

public sealed class ClaimSettlementProcessor
{
    private readonly AppDbContext _db;
    private readonly IPayoutGateway _payouts;

    public ClaimSettlementProcessor(AppDbContext db, IPayoutGateway payouts)
    {
        _db = db;
        _payouts = payouts;
    }

    public Task SettleAsync(ClaimSubmitted eventMessage)
    {
        return Task.CompletedTask;
    }
}
