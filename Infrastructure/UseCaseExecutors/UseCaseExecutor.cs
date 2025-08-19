using Application.Interfaces.Infrastructure.UseCaseExecutors;
using Application.UseCases.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.UseCaseExecutors;

public class UseCaseExecutor : IUseCaseExecutor
{
    public UseCaseExecutor(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    private readonly IServiceScopeFactory _scopeFactory;


    public async Task<TResponse> Execute<TUseCase, TRequest, TResponse>(TRequest request)
        where TUseCase : IUseCase<TRequest, TResponse>
    {
        await using var scope = _scopeFactory.CreateAsyncScope();
        var useCase = scope.ServiceProvider.GetRequiredService<TUseCase>();
        return await useCase.Execute(request);
    }
}