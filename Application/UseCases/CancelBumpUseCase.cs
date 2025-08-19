using Application.Interfaces.Infrastructure.ExternalApi;
using Application.UseCases.Interfaces;
using Domain.Models;

namespace Application.UseCases;

public class CancelBumpUseCase : ICancelBumpUseCase 
{
    public CancelBumpUseCase(INewBumpCanvasApiClient api)
    {
        _api = api;
    }

    private readonly INewBumpCanvasApiClient _api;
    
    
    /// <inheritdoc />
    public async Task<Unit> Execute(Chat request)
    {
        await _api.CancelBump(request.Id);

        return Unit.Value;
    }
}