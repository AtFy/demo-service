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
}