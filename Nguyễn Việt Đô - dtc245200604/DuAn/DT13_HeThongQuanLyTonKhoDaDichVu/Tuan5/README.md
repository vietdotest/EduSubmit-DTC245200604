# Đề tài 13 — Quản lý tồn kho đa dịch vụ

Dùng .NET 10. Mở hai terminal tại thư mục chứa `QuanLyTonKho.slnx`:

1. `dotnet run --project InventoryService` — kho gRPC, cổng 5081.
2. `dotnet run --project OrderService` — API REST, cổng 5080.

Gửi lần lượt các yêu cầu trong `requests.http` bằng REST Client của VS Code. `GET /products` trả danh sách sản phẩm. Khi `POST /orders`, dịch vụ đơn gọi `CheckStock` rồi `DeductStock` nếu đủ hàng. `GET /orders/{id}` tra cả đơn được chấp nhận và bị từ chối.

Đặt 2 bàn phím khi có 10: trả 201, còn 8. Đặt 99: trả 409, vẫn còn 8. Số lượng không dương trả 400. Không tìm thấy đơn trả 404. Kho không phản hồi trả 503.

Bản thực hành dùng hai danh sách riêng trong RAM, gửi từng yêu cầu một. Khởi động lại dịch vụ nào sẽ đặt lại dữ liệu của dịch vụ đó. Chưa lưu vào cơ sở dữ liệu.
