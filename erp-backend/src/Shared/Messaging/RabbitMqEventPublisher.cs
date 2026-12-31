using System.Text;
using System.Text.Json;
using RabbitMQ.Client;

namespace Erp.Shared.Messaging;

public interface IEventPublisher
{
    Task PublishAsync<T>(string routingKey, T message, CancellationToken ct = default);
    Task PublishJsonAsync(string routingKey, string json, CancellationToken ct = default);
}

public sealed class RabbitMqEventPublisher(RabbitMqConnection connection) : IEventPublisher
{
    public Task PublishAsync<T>(string routingKey, T message, CancellationToken ct = default) =>
        SendAsync(routingKey, JsonSerializer.SerializeToUtf8Bytes(message, JsonSerializerOptions.Web), ct);

    public Task PublishJsonAsync(string routingKey, string json, CancellationToken ct = default) =>
        SendAsync(routingKey, Encoding.UTF8.GetBytes(json), ct);

    private async Task SendAsync(string routingKey, byte[] body, CancellationToken ct)
    {
        var conn = await connection.GetAsync(ct);
        await using var channel = await conn.CreateChannelAsync(cancellationToken: ct);
        await channel.ExchangeDeclareAsync(ErpEvents.Exchange, ExchangeType.Topic,
            durable: true, cancellationToken: ct);
        await channel.BasicPublishAsync(exchange: ErpEvents.Exchange, routingKey: routingKey,
            mandatory: false, basicProperties: new BasicProperties { Persistent = true },
            body: body, cancellationToken: ct);
    }
}
