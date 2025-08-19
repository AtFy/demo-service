using Application.UseCases.Interfaces;
using Domain.Models;

namespace Application.UseCases;

public class CacheCurrentChatStateUseCase : ICacheCurrentChatStateUseCase
{
    /// <inheritdoc />
    public async Task<Unit> Execute(Chat request)
    {
        throw new NotImplementedException();
    }
}