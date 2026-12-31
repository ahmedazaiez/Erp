using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;

namespace Erp.Shared.Messaging;

/// <summary>
/// Polling consumer with manual acks. Malformed messages go to a dead-letter queue;
/// handler failures are requeued. Reconnects automatically while the broker is down.
/// </summary>
public abstract class RabbitMqConsumer(RabbitMqConnection connection, ILogger logger) : BackgroundService
{
    protected abstract string Queue { get; }
    protected abstract string RoutingKey { get; }
    protected abstract Task HandleAsync(string json, CancellationToken ct);

    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            try
            {
                var conn = await connection.GetAsync(ct);
                await using var channel = await conn.CreateChannelAsync(cancellationToken: ct);

                await channel.ExchangeDeclareAsync(ErpEvents.Exchange, ExchangeType.Topic,
                    durable: true, cancellationToken: ct);
                await channel.ExchangeDeclareAsync(ErpEvents.DeadLetterExchange, ExchangeType.Direct,
                    durable: true, cancellationToken: ct);
                await channel.QueueDeclareAsync(Queue, durable: true, exclusive: false, autoDelete: false,
                    arguments: new Dictionary<string, object?>
                    {
                        ["x-dead-letter-exchange"] = ErpEvents.DeadLetterExchange,
                        ["x-dead-letter-routing-key"] = Queue
                    }, cancellationToken: ct);
                await channel.QueueBindAsync(Queue, ErpEvents.Exchange, RoutingKey, cancellationToken: ct);
                await channel.QueueDeclareAsync($"{Queue}.dlq", durable: true, exclusive: false,
                    autoDelete: false, cancellationToken: ct);
                await channel.QueueBindAsync($"{Queue}.dlq", ErpEvents.DeadLetterExchange, Queue,
                    cancellationToken: ct);

                while (!ct.IsCancellationRequested)
                {
                    var message = await channel.BasicGetAsync(Queue, autoAck: false, cancellationToken: ct);
                    if (message is null)
                    {
                        await Task.Delay(200, ct);
                        continue;
                    }

                    try
                    {
                        await HandleAsync(Encoding.UTF8.GetString(message.Body.Span), ct);
                        await channel.BasicAckAsync(message.DeliveryTag, multiple: false, cancellationToken: ct);
                    }
                    catch (JsonException ex)
                    {
                        logger.LogError(ex, "Poison message on {Queue}, moving to DLQ", Queue);
                        await channel.BasicNackAsync(message.DeliveryTag, multiple: false,
                            requeue: false, cancellationToken: ct);
                    }
                    catch (Exception ex)
                    {
                        logger.LogWarning(ex, "Handler failed on {Queue}, requeueing", Queue);
                        await Task.Delay(1000, ct);
                        await channel.BasicNackAsync(message.DeliveryTag, multiple: false,
                            requeue: true, cancellationToken: ct);
                    }
                }
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested) { break; }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "{Queue} consumer error, retrying in 3s", Queue);
                try { await Task.Delay(3000, ct); }
                catch (OperationCanceledException) { break; }
            }
        }
    }
}
