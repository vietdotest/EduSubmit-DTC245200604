using System.Text.Json;
using RabbitMQ.Client;

public static class OrderPublisher
{
    public static async Task PublishAsync(Order order)
    {
        const string queue = "dt13.order.results";
        try
        {
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(3));
            var ct = timeout.Token;
            var factory = new ConnectionFactory { HostName = "127.0.0.1" };
            await using var connection = await factory.CreateConnectionAsync(ct);
            await using var channel = await connection.CreateChannelAsync(cancellationToken: ct);
            await channel.QueueDeclareAsync(queue, durable: true, exclusive: false, autoDelete: false, cancellationToken: ct);
            var properties = new BasicProperties { Persistent = true, ContentType = "application/json" };
            await channel.BasicPublishAsync("", queue, false, properties, JsonSerializer.SerializeToUtf8Bytes(order), ct);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Không gửi được thông báo đơn {order.Id}: {ex.Message}");
        }
    }
}
