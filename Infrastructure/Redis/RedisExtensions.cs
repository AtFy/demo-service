using System.Text;
using System.Text.Unicode;
using Infrastructure.Dto;
using Microsoft.Extensions.Caching.Distributed;

namespace Infrastructure.Redis;

public static class RedisExtensions
{
    public static async Task SetAsync(this IDistributedCache cache, 
        RedisChatRecordDto dto, 
        DistributedCacheEntryOptions options)
    {
        var key = dto.Id.ToString();
        var value = dto.IsBumped ? "1" : "0";


        await cache.SetStringAsync(key, value, options);
    }
}