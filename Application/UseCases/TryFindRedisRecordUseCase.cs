using Application.Interfaces.Infrastructure.Redis;
using Application.UseCases.Interfaces;
using Domain.Models;

namespace Application.UseCases;

public class TryFindRedisRecordUseCase : ITryFindRedisRecordUseCase
{
    public TryFindRedisRecordUseCase(IRedisClient redisClient)
    {
        _redisClient = redisClient;
    }

    private readonly IRedisClient _redisClient;

    /// <inheritdoc />
    public async Task<Chat?> Execute(long request)
    {
        return await _redisClient.TryGetRecord(request);
    }
}