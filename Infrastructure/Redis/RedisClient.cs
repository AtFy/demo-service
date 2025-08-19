using Application.Interfaces.Infrastructure.Redis;
using Infrastructure.Dto;
using Infrastructure.Dto.DtoMappers.Interfaces;
using Microsoft.Extensions.Caching.Distributed;

namespace Infrastructure.Redis;

public class RedisClient : IRedisClient
{
    public RedisClient(IDistributedCache cache,
        IDtoMapper dtoMapper)
    {
        _cache = cache;
        _dtoMapper = dtoMapper;
    }

    private readonly IDistributedCache _cache;
    private readonly IDtoMapper _dtoMapper;

    // TODO: Possibly move to config.
    private readonly DistributedCacheEntryOptions _cacheEntryOptions = new()
    {
        AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30)
    };

    /// <inheritdoc />
    public async Task<Domain.Models.Chat?> TryGetRecord(long id)
    {
        var recordValue = await _cache.GetStringAsync(id.ToString());
        if (recordValue is null)
        {
            return null;
        }
        
        var redisRecordDto = new RedisChatRecordDto(id, recordValue);
        return await _dtoMapper.ConvertToModel(redisRecordDto);
    }

    /// <inheritdoc />
    public async Task AddRecord(Domain.Models.Chat chat)
    {
        var redisRecordDto = await _dtoMapper.ConvertToDto(chat);

        await _cache.SetAsync(redisRecordDto, _cacheEntryOptions);
    }
}