using Application.Interfaces.Infrastructure.Redis;
using Application.UseCases.Interfaces;
using Domain.Models;

namespace Application.UseCases;

public class AddCacheRecordUseCase : IAddCacheRecordUseCase
{
    public AddCacheRecordUseCase(IRedisClient redisClient)
    {
        _redisClient = redisClient;
    }

    private readonly IRedisClient _redisClient;
    
    /// <inheritdoc />
    public async Task<Unit> Execute(Chat request)
    {
        await _redisClient.AddRecord(request);

        return Unit.Value;
    }
}