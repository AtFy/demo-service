using Confluent.Kafka;

namespace Api.Configuration;

public class KafkaSettings
{
    public string BootstrapServers { get; init; } = null!;

    public string GroupId { get; init; } = null!;

    public AutoOffsetReset AutoOffsetReset { get; init; }

    public bool EnableAutoCommit { get; init; }
}