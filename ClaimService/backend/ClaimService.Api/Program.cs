using ClaimService.Api;
using ClaimService.Infrastructure;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options => options.UseInMemoryDatabase("claims"));
builder.Services.AddSingleton<IBus, StubBus>();

var app = builder.Build();

app.MapPost("/claims", (SubmitClaimRequest request) =>
{
    return Results.Ok(Guid.Empty);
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
