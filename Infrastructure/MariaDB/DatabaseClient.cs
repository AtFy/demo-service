using Application.Interfaces.Infrastructure.MariaDB;
using Infrastructure.MariaDB.Interfaces;

namespace Infrastructure.MariaDB;

public class DatabaseClient : IDatabaseClient
{
    public DatabaseClient(IChatRepository chatRepository)
    {
        _chatRepository = chatRepository;
    }

    private readonly IChatRepository _chatRepository;
}