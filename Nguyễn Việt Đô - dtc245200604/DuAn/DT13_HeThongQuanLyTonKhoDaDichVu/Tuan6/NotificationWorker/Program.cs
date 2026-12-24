using System.Text.Json;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

Console.OutputEncoding = System.Text.Encoding.UTF8;
const string queue = "dt13.order.results";
var factory = new ConnectionFactory { HostName = "127.0.0.1" };
try
{
    await using var connection = await factory.CreateConnectionAsync();
    await using var channel = await connection.CreateChannelAsync();
    await channel.QueueDeclareAsync(queue, durable: true, exclusive: false, autoDelete: false);
    await channel.BasicQosAsync(0, 1, false);

    var consumer = new AsyncEventingBasicConsumer(channel);
    consumer.ReceivedAsync += async (_, message) =>
    {
        Order? order;
        try
        {
            order = JsonSerializer.Deserialize<Order>(message.Body.Span);
        }
        catch (JsonException)
        {
            order = null;
        }

        if (order == null || order.Id <= 0 || order.ProductId <= 0 || order.Quantity <= 0 ||
            (order.Status != "Accepted" && order.Status != "Rejected"))
        {
            Console.Error.WriteLine("Bỏ thông báo không hợp lệ.");
            await channel.BasicNackAsync(message.DeliveryTag, multiple: false, requeue: false);
            return;
        }

        Console.WriteLine($"Đơn {order.Id}: {order.Status} | Sản phẩm {order.ProductId} | Số lượng {order.Quantity}");
        await channel.BasicAckAsync(message.DeliveryTag, multiple: false);
    };

    await channel.BasicConsumeAsync(queue, autoAck: false, consumer: consumer);
    Console.WriteLine("Đang chờ kết quả đơn hàng. Nhấn Ctrl+C để dừng.");
    await Task.Delay(Timeout.Infinite);
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Không chạy được Worker: {ex.Message}");
    Environment.ExitCode = 1;
}
