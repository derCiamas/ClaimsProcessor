using ClaimService.Api;
using ClaimService.Contracts;
using ClaimService.Infrastructure;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options => options.UseInMemoryDatabase("claims"));
builder.Services.AddSingleton<IBus, StubBus>();

var app = builder.Build();

app.MapPost("/claims", async (SubmitClaimRequest req, AppDbContext db, IBus bus) =>
{
    var claim = new Claim(req.CustomerId, req.Amount) { Status = ClaimStatus.Submitted };
    db.Claims.Add(claim);
    await db.SaveChangesAsync();

    await bus.PublishAsync(new ClaimSubmitted(
        Guid.NewGuid(),
        claim.Id,
        claim.CustomerId,
        claim.Amount));

    return Results.Ok(claim.Id);
});

app.Run();

public interface IBus
{
    Task PublishAsync<T>(T eventMessage);
}

public sealed class StubBus : IBus
{
    public Task PublishAsync<T>(T eventMessage) => Task.CompletedTask;
}
