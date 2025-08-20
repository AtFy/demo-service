
using Domain.Models;

namespace Application.Interfaces.Infrastructure.MariaDB;

public interface IDatabaseClient
{
    public Task<Chat?> TryGetChatRecord(long id);
}