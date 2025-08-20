using Application.Interfaces.Infrastructure.Redis;
using Application.Interfaces.Infrastructure.UseCaseExecutors;
using Application.UseCases.Interfaces;
using Domain.Models;

namespace Application.UseCases;

public class TryFindRecordUseCase : ITryFindRecordUseCase
{
    public TryFindRecordUseCase(IUseCaseExecutor useCaseExecutor)
    {
        _useCaseExecutor = useCaseExecutor;
    }

    private readonly IUseCaseExecutor _useCaseExecutor;

    /// <inheritdoc />
    public async Task<Chat?> Execute(long request) =>
        await _useCaseExecutor.Execute<ITryFindRedisRecordUseCase, long, Chat?>(request)
        ?? await _useCaseExecutor.Execute<ITryFindDatabaseRecordUseCase, long, Chat?>(request);

}