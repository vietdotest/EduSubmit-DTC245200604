using Grpc.Core;
using Grpc.Net.Client;
using QuanLyTonKho.Grpc;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var orders = new List<Order>();
var inventoryUrl = builder.Configuration["InventoryUrl"] ?? "http://localhost:5081";
using var channel = GrpcChannel.ForAddress(inventoryUrl);
var inventory = new Inventory.InventoryClient(channel);

app.MapPost("/orders", async (CreateOrderRequest input) =>
{
    if (input.ProductId <= 0 || input.Quantity <= 0)
        return Results.BadRequest(new { message = "Mã sản phẩm và số lượng phải lớn hơn 0." });

    var request = new StockRequest { ProductId = input.ProductId, Quantity = input.Quantity };
    bool accepted = false;
    try
    {
        var deadline = DateTime.UtcNow.AddSeconds(3);
        var check = await inventory.CheckStockAsync(request, deadline: deadline);
        if (check.Success)
        {
            var result = await inventory.DeductStockAsync(request, deadline: deadline);
            accepted = result.Success;
        }
    }
    catch (RpcException)
    {
        return Results.Problem("Không nhận được kết quả từ dịch vụ kho.", statusCode: 503);
    }

    var order = new Order
    {
        Id = orders.Count + 1,
        ProductId = input.ProductId,
        Quantity = input.Quantity,
        Status = accepted ? "Accepted" : "Rejected"
    };
    orders.Add(order);
    await OrderPublisher.PublishAsync(order);

    if (accepted)
        return Results.Created($"/orders/{order.Id}", order);
    return Results.Conflict(order);
});

app.MapGet("/orders/{id:int}", (int id) =>
{
    var order = orders.Find(o => o.Id == id);
    if (order == null)
        return Results.NotFound();
    return Results.Ok(order);
});

app.MapGet("/products", async () =>
{
    try
    {
        var reply = await inventory.ListProductsAsync(new ListProductsRequest(),
            deadline: DateTime.UtcNow.AddSeconds(3));
        return Results.Ok(reply.Products);
    }
    catch (RpcException)
    {
        return Results.Problem("Không kết nối được dịch vụ kho.", statusCode: 503);
    }
});

app.Run();
