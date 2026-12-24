var builder = WebApplication.CreateBuilder(args);


var products = new List<Product>
{
    new Product { ProductId = 1, Name = "Bàn phím", Quantity = 10 },
    new Product { ProductId = 2, Name = "Chuột", Quantity = 5 }
};
var orders = new List<Order>();

builder.Services.AddGraphQLServer().AddQueryType(query => query.Name("Query")
    .Field("products").Type<ListType<ObjectType<Product>>>().Resolve(_ => products));
var app = builder.Build();
app.MapGraphQL("/graphql");
app.MapGet("/products", () => products);

app.MapPost("/orders", (CreateOrderRequest input) =>
{
    if (input.ProductId <= 0 || input.Quantity <= 0)
        return Results.BadRequest(new { message = "Mã sản phẩm và số lượng phải lớn hơn 0." });

    var product = products.Find(p => p.ProductId == input.ProductId);
    var order = new Order
    {
        Id = orders.Count + 1,
        ProductId = input.ProductId,
        Quantity = input.Quantity,
        Status = "Rejected"
    };
    orders.Add(order);
    if (product == null || product.Quantity < input.Quantity)
        return Results.Conflict(order);

    product.Quantity -= input.Quantity;
    order.Status = "Accepted";
    return Results.Created($"/orders/{order.Id}", order);
});

app.MapGet("/orders/{id:int}", (int id) =>
{
    var order = orders.Find(o => o.Id == id);
    if (order == null)
        return Results.NotFound();
    return Results.Ok(order);
});

app.Run();
