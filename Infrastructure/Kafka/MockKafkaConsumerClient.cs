using Confluent.Kafka;
using Infrastructure.Kafka.Interfaces;

namespace Infrastructure.Kafka;

public class MockKafkaConsumerClient : IKafkaConsumerClient<Ignore, string>
{
    /// <inheritdoc />
    public async Task<ConsumeResult<Ignore, string>?> Consume(CancellationToken cts)
    {
        return new ConsumeResult<Ignore, string>
        {
            Message = new Message<Ignore, string>
            {
                Key = default!,
                Value = "123"
            }
        };
    }

    /// <inheritdoc />
    public async Task Commit(ConsumeResult<Ignore, string> result)
    {
        Console.WriteLine("Commited");
    }

    /// <inheritdoc />
    public async Task Close()
    {
        Console.WriteLine("Closed");
    }

    /// <inheritdoc />
    public void Dispose()
    {
        Console.WriteLine("Disposed");
    }
}