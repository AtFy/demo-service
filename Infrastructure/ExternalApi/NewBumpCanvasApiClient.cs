using Application.Interfaces.Infrastructure.ExternalApi;
using Infrastructure.Exceptions;
using Infrastructure.ExternalApi.Interfaces;

namespace Infrastructure.ExternalApi;

public class NewBumpCanvasApiClient : INewBumpCanvasApiClient
{
    public NewBumpCanvasApiClient(INewBumpCanvasApiClientRequestProducer requestProducer,
        IHttpClientFactory httpClientFactory)
    {
        _requestProducer = requestProducer;
        _httpClientFactory = httpClientFactory;
    }

    private readonly IHttpClientFactory _httpClientFactory;

    private readonly INewBumpCanvasApiClientRequestProducer _requestProducer;

    /// <inheritdoc />
    public async Task CancelBump(long chatId)
    {
        var httpClient = _httpClientFactory.CreateClient();

        var request = await _requestProducer.CreateRequestCancelBump(chatId);

        var response = await httpClient.SendAsync(request);

        if (!response.IsSuccessStatusCode)
        {
            throw new CanvasApiException(response.StatusCode);
        }
    }
}