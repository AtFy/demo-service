using Application.UseCases.Interfaces;
using Domain.Models;

namespace Application.UseCases;

public class AddCacheRecordUseCase : IAddCacheRecordUseCase
{
    /// <inheritdoc />
    public async Task<Unit> Execute(Chat request)
    {
        throw new NotImplementedException();
    }
}