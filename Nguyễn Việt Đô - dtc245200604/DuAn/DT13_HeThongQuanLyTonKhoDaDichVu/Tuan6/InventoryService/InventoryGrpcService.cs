using Grpc.Core;
using QuanLyTonKho.Grpc;

public class InventoryGrpcService : Inventory.InventoryBase
{

    private static readonly List<Product> products = new List<Product>
    {
        new Product { ProductId = 1, Name = "Bàn phím", Quantity = 10 },
        new Product { ProductId = 2, Name = "Chuột", Quantity = 5 }
    };

    public override Task<ListProductsReply> ListProducts(ListProductsRequest request, ServerCallContext context)
    {
        var reply = new ListProductsReply();
        reply.Products.AddRange(products);
        return Task.FromResult(reply);
    }

    public override Task<StockReply> CheckStock(StockRequest request, ServerCallContext context)
    {
        var product = FindProduct(request);
        bool enough = product != null && product.Quantity >= request.Quantity;
        return Task.FromResult(new StockReply { Success = enough });
    }

    public override Task<StockReply> DeductStock(StockRequest request, ServerCallContext context)
    {

        var product = FindProduct(request);
        if (product == null || product.Quantity < request.Quantity)
            return Task.FromResult(new StockReply { Success = false });

        product.Quantity -= request.Quantity;
        return Task.FromResult(new StockReply { Success = true });
    }

    private static Product? FindProduct(StockRequest request)
    {
        if (request.ProductId <= 0 || request.Quantity <= 0)
            throw new RpcException(new Status(StatusCode.InvalidArgument, "Mã sản phẩm và số lượng phải lớn hơn 0."));

        return products.Find(p => p.ProductId == request.ProductId);
    }
}
