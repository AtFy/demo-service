using Application.UseCases.Interfaces;
using Domain.Models;

namespace Application.UseCases;

public class TryFindDatabaseRecordUseCase : ITryFindDatabaseRecordUseCase
{
    /// <inheritdoc />
    public async Task<Chat?> Execute(long request)
    {
        throw new NotImplementedException();
    }
}