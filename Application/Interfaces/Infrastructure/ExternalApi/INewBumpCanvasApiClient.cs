namespace Application.Interfaces.Infrastructure.ExternalApi;

public interface INewBumpCanvasApiClient
{
    public Task CancelBump(long chatId);
}