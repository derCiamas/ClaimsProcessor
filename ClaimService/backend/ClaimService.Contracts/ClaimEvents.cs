namespace ClaimService.Contracts;

public sealed record ClaimSubmitted(Guid EventId, Guid ClaimId, Guid CustomerId, decimal Amount);

public sealed record ClaimSettled(Guid EventId, Guid ClaimId, string Status);

public sealed record PayoutScheduled(Guid EventId, Guid ClaimId, decimal Amount);
