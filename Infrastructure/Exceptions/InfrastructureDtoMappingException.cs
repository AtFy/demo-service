using System.Reflection;

namespace Infrastructure.Exceptions;

/// <summary>
/// Couldn't map dto to domain model.
/// </summary>
public class InfrastructureDtoMappingException : Exception
{
    public InfrastructureDtoMappingException(Type requestType, Type resultType)
        : base($"Couldn't map <{requestType}> to <{resultType}>")
    {
        RequestType = requestType;
        ResultType = resultType;
    }

    public InfrastructureDtoMappingException(Type requestType, Type resultType, Exception innerException)
        : base($"Couldn't map <{requestType}> to <{resultType}>", innerException)
    {
        RequestType = requestType;
        ResultType = resultType;
    }

    public Type RequestType { get; }
    public Type ResultType { get; }
}