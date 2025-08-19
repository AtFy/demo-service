using System.Collections.Concurrent;
using Confluent.Kafka;
using Infrastructure.Kafka.Interfaces;
using Microsoft.Extensions.Hosting;

namespace Infrastructure.Services;

public class KafkaConsumerService : BackgroundService
{
    public KafkaConsumerService(IKafkaConsumerClient<Ignore, string> client)
    {
        _client = client;
    }

    private const int WORKERS_COUNT = 3;
    
    private readonly IKafkaConsumerClient<Ignore, string> _client;
    private readonly BlockingCollection<ConsumeResult<Ignore, string>> _processingQueue = new(1000);
    private readonly BlockingCollection<ConsumeResult<Ignore, string>> _commitQueue = new(1000);


    /// <inheritdoc />
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var workers = Enumerable.Range(0, WORKERS_COUNT)
            .Select(workerId => Task.Run(() => WorkerLoop(workerId, stoppingToken), stoppingToken))
            .ToList();

        var commitTask = Task.Run(() => CommitLoop(stoppingToken), stoppingToken);

        try
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                var consumeResult = await _client.Consume(stoppingToken);
                if (consumeResult is not null)
                {
                    _processingQueue.Add(consumeResult, stoppingToken);
                }
            }
        }
        finally
        {
            _processingQueue.CompleteAdding();
            await Task.WhenAll(workers);

            _commitQueue.CompleteAdding();
            await commitTask;

            await _client.Close();
        }
    }

    private async Task WorkerLoop(int workerId, CancellationToken stoppingToken)
    {
        foreach (var consumeResult in _processingQueue.GetConsumingEnumerable(stoppingToken))
        {
            try
            {
                // TODO: logging.
                Console.WriteLine($"[Worker {workerId}] {consumeResult.Message.Value}");

                // TODO: CALL USE CASE. 
                await Task.Delay(100);

                _commitQueue.Add(consumeResult, stoppingToken);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Processing exception {consumeResult.Message}\n{ex.Message}");
            }
        }
    }
    
    private async Task CommitLoop(CancellationToken stoppingToken)
    {
        foreach (var consumeResult in _commitQueue.GetConsumingEnumerable(stoppingToken))
        {
            await _client.Commit(consumeResult);
        }
    }
}