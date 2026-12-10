namespace ClaimService.Api;

public sealed record SubmitClaimRequest(Guid CustomerId, decimal Amount);
