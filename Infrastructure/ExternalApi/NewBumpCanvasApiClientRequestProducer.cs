using System.Text;
using System.Text.Json;
using Infrastructure.ExternalApi.Interfaces;

namespace Infrastructure.ExternalApi;

public class NewBumpCanvasApiClientRequestProducer : INewBumpCanvasApiClientRequestProducer
{
    public enum CanvasApiEndpoint
    {
        CancelBump
    }

    private readonly Dictionary<CanvasApiEndpoint, Func<string?, string>> CanvasApiEndpointUrls = new()
    {
        { CanvasApiEndpoint.CancelBump, (id ) => "http://newbump-core:8681/api/app/update"}
    };

    private readonly Dictionary<string, string> CanvasApiHeaders = new()
    {
        { "Accept", "application/json" }
    };
    
    /// <inheritdoc />
    public async Task<HttpRequestMessage> CreateRequestCancelBump(long chatId)
    {
        var request = new HttpRequestMessage(HttpMethod.Post,
            requestUri: CanvasApiEndpointUrls[CanvasApiEndpoint.CancelBump](null));

        await AddHeaders(request);

        var jsonRequestContent = JsonSerializer.Serialize(new
        {
            component_id = "cancel-bump",
            conversation = new
            {
                id = chatId.ToString()
            }
        });

        request.Content = new StringContent(
            content: jsonRequestContent,
            encoding: Encoding.UTF8,
            mediaType: "application/json");

        return request;
    }
    
    private async Task AddHeaders(HttpRequestMessage request)
    {
        foreach (var header in CanvasApiHeaders)
        {
            request.Headers.Add(header.Key, header.Value);
        }
    }
}