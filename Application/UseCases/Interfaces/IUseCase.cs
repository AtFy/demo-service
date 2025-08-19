namespace Application.UseCases.Interfaces;

public interface IUseCase<in TRequest, TResponse>
{
    /// <summary>
    /// Executes a use case.
    /// </summary>
    /// <param name="request">Use case specific request</param>
    /// <returns>Use case specific response</returns>
    public Task<TResponse> Execute(TRequest request);
}