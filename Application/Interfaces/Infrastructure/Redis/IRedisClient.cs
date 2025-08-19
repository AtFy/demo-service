using Domain.Models;

namespace Application.Interfaces.Infrastructure.Redis;

public interface IRedisClient
{
    public Task<Chat?> TryGetRecord(long id);

    public Task AddRecord(Chat chat);
}