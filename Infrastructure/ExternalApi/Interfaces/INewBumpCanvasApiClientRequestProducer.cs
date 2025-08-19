namespace Infrastructure.ExternalApi.Interfaces;

public interface INewBumpCanvasApiClientRequestProducer
{
    public Task<HttpRequestMessage> CreateRequestCancelBump(long chatId);
}