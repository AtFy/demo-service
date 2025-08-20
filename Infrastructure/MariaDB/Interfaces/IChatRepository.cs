using Infrastructure.MariaDB.Entities;

namespace Infrastructure.MariaDB.Interfaces;

public interface IChatRepository
{
    public Task<Chat?> TryGetChatRecord(long id);
}