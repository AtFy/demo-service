using System.Net;

namespace Infrastructure.Exceptions;

/// <summary>
/// Request to NewBump-Canvas api failed.
/// </summary>
public class CanvasApiException : Exception
{
    public CanvasApiException(HttpStatusCode statusCode)
        : base($"Got status code <{statusCode}>")
    {
        StatusCodeCode = statusCode;
    }

    public CanvasApiException(HttpStatusCode statusCode, Exception innerException)
        : base($"Got status code <{statusCode}>")
    {
        StatusCodeCode = statusCode;
    }

    public HttpStatusCode StatusCodeCode { get; }
}