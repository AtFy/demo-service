using Application.UseCases.Interfaces;

namespace Application.Interfaces.Infrastructure.UseCaseExecutors;

public interface IUseCaseExecutor
{
    public Task<TResponse> Execute<TUseCase, TRequest, TResponse>(TRequest request)
        where TUseCase : IUseCase<TRequest, TResponse>;
}