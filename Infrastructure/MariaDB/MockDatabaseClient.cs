using Application.Interfaces.Infrastructure.MariaDB;
using Domain.Models;

namespace Infrastructure.MariaDB;

public class MockDatabaseClient : IDatabaseClient
{
    /// <inheritdoc />
    public Task<Chat?> TryGetChatRecord(long id)
    {
        return Task.FromResult((Chat)null!)!;
    }
}