using Confluent.Kafka;
using Infrastructure.Kafka.Interfaces;

namespace Infrastructure.Kafka;

public class KafkaConsumerClient<TKey, TValue> : IKafkaConsumerClient<TKey, TValue>
{
    public KafkaConsumerClient(IConsumer<TKey, TValue> consumer)
    {
        _consumer = consumer;
        
        _consumer.Subscribe(INTERCOM_MESSAGES_TOPIC);
    }
    
    private const string INTERCOM_MESSAGES_TOPIC = "intercom-messages-topic";
    
    private readonly IConsumer<TKey, TValue> _consumer;
    
    /// <inheritdoc />
    public Task<ConsumeResult<TKey, TValue>?> Consume(CancellationToken cts)
    {
        try
        {
            var result = _consumer.Consume(cts);
            return Task.FromResult<ConsumeResult<TKey, TValue>?>(result);
        }
        catch (ConsumeException ex)
        {
            // TODO: Add logging.
            Console.WriteLine($"Consume Error\nReason: {ex.Error.Reason}");
            return Task.FromResult<ConsumeResult<TKey, TValue>?>(null);
        }
    }

    /// <inheritdoc />
    public Task Commit(ConsumeResult<TKey, TValue> result)
    {
        try
        {
            _consumer.Commit(result);
        }
        catch (KafkaException ex)
        {
            // TODO: Add logging.
            Console.WriteLine($"Commit Error\nReason: {ex.Error.Reason}");
        }
        
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public Task Close()
    {
        _consumer.Close();
        return Task.CompletedTask;
    }
    
    /// <inheritdoc />
    public void Dispose() => _consumer.Dispose();
    
}