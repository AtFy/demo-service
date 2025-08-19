using Application.Interfaces.Infrastructure.UseCaseExecutors;
using Application.UseCases.Interfaces;
using Domain.Models;

namespace Application.UseCases;

public class ConsumeRecordUseCase : IConsumeRecordUseCase
{
    public ConsumeRecordUseCase(IUseCaseExecutor useCaseExecutor)
    {
        _useCaseExecutor = useCaseExecutor;
    }
    
    private readonly IUseCaseExecutor _useCaseExecutor;
    
    /// <inheritdoc />
    public async Task<Unit> Execute(Chat request)
    {
        var foundChat = await _useCaseExecutor
            .Execute<ITryFindRecordUseCase, long, Chat?>(request.Id);

        if (foundChat is null)
        {
            await _useCaseExecutor
                .Execute<IAddCacheRecordUseCase, Chat, Unit>(new Chat(){Id = request.Id});
            return Unit.Value;
        }

        await _useCaseExecutor
            .Execute<ICancelBumpUseCase, Chat, Unit>(foundChat);
        await foundChat.CancelBump();
        
        await _useCaseExecutor
            .Execute<IAddCacheRecordUseCase, Chat, Unit>(foundChat);
        return Unit.Value;
    }
}