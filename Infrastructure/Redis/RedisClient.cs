using Application.Interfaces.Infrastructure.Redis;
using Microsoft.Extensions.Caching.Distributed;

namespace Infrastructure.Redis;

public class RedisClient : IRedisClient
{
    public RedisClient(IDistributedCache cache)
    {
        _cache = cache;
    }

    private readonly IDistributedCache _cache;

    /// <inheritdoc />
    public async Task<Domain.Models.Chat?> TryGetRecord(long id)
    {
        throw new NotImplementedException();
    }

    /// <inheritdoc />
    public async Task AddRecord(Domain.Models.Chat chat)
    {
        throw new NotImplementedException();
    }
}