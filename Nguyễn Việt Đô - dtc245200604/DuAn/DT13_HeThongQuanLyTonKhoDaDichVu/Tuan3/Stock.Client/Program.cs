using Microsoft.AspNetCore.SignalR.Client;

var url = args.Length > 0 ? args[0] : "http://localhost:5080/stock";
await using var connection = new HubConnectionBuilder().WithUrl(url).Build();
connection.On<int, int>("StockChanged", (id, quantity) => Console.WriteLine($"{id}:{quantity}"));
try
{
    await connection.StartAsync();
    Console.WriteLine("Ready - nhấn Enter để thoát");
    Console.ReadLine();
}
catch (HttpRequestException ex)
{
    Console.Error.WriteLine($"Không kết nối được API: {ex.Message}");
    Environment.ExitCode = 1;
}
