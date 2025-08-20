using Application.Interfaces.Infrastructure.MariaDB;
using Domain.Models;
using Infrastructure.Dto.DtoMappers.Interfaces;
using Infrastructure.MariaDB.Interfaces;

namespace Infrastructure.MariaDB;

public class DatabaseClient : IDatabaseClient
{
    public DatabaseClient(IChatRepository chatRepository,
        IDtoMapper dtoMapper)
    {
        _chatRepository = chatRepository;

        _dtoMapper = dtoMapper;
    }

    private readonly IChatRepository _chatRepository;
    
    private readonly IDtoMapper _dtoMapper;

    /// <inheritdoc />
    public async Task<Chat?> TryGetChatRecord(long id)
    {
        var databaseRecord = await _chatRepository.TryGetChatRecord(id);
        if (databaseRecord is null)
        {
            return null;
        }

        return await _dtoMapper.ConvertToModel(databaseRecord);
    }
}