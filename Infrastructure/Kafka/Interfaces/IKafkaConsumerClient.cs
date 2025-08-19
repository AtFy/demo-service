using Confluent.Kafka;

namespace Infrastructure.Kafka.Interfaces;

public interface IKafkaConsumerClient<Tkey, TValue> : IDisposable
{
    public Task<ConsumeResult<Tkey, TValue>?> Consume(CancellationToken cts);

    public Task Commit(ConsumeResult<Tkey, TValue> result);

    public Task Close();
}