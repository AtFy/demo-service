namespace Api.Exceptions;

public class ConfigurationException : Exception
{
    public ConfigurationException(string missingKey)
        : base($"Configuration value <{missingKey}> not found.")
    {
        MissingKey = missingKey;
    }

    public ConfigurationException(string missingKey, Exception innerException)
        : base($"Configuration value <{missingKey}> not found.", innerException)
    {
        MissingKey = missingKey;
    }

    public string MissingKey { get; }
}