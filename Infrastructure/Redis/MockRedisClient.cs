using Application.Interfaces.Infrastructure.Redis;
using Domain.Models;

namespace Infrastructure.Redis;

public class MockRedisClient : IRedisClient
{
    /// <inheritdoc />
    public Task<Chat?> TryGetRecord(long id) => Task.FromResult((Chat)null!)!;

    /// <inheritdoc />
    public Task AddRecord(Chat chat) => Task.CompletedTask;
}