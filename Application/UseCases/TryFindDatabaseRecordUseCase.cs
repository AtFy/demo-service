using Application.Interfaces.Infrastructure.MariaDB;
using Application.UseCases.Interfaces;
using Domain.Models;

namespace Application.UseCases;

public class TryFindDatabaseRecordUseCase : ITryFindDatabaseRecordUseCase
{
    public TryFindDatabaseRecordUseCase(IDatabaseClient db)
    {
        _db = db;
    }

    private readonly IDatabaseClient _db;

    /// <inheritdoc />
    public async Task<Chat?> Execute(long request)
    {
        return await _db.TryGetChatRecord(request);
    }
}