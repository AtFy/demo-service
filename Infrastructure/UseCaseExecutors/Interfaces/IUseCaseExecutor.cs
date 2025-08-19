using Application.UseCases.Interfaces;

namespace Infrastructure.UseCaseExecutors.Interfaces;

public interface IUseCaseExecutor
{
    public Task<TResponse> Execute<TUseCase, TRequest, TResponse>(TRequest request)
        where TUseCase : IUseCase<TRequest, TResponse>;
}