# Đề tài 13 — Quản lý tồn kho đa dịch vụ

Dùng .NET 10. Mở hai terminal tại thư mục chứa `QuanLyTonKho.slnx`:

1. `dotnet run --project InventoryService` — kho gRPC, cổng 5081.
2. `dotnet run --project OrderService` — API REST, cổng 5080.

Gửi lần lượt các yêu cầu trong `requests.http` bằng REST Client của VS Code. `GET /products` trả danh sách sản phẩm. Khi `POST /orders`, dịch vụ đơn gọi `CheckStock` rồi `DeductStock` nếu đủ hàng. `GET /orders/{id}` tra cả đơn được chấp nhận và bị từ chối.

Đặt 2 bàn phím khi có 10: trả 201, còn 8. Đặt 99: trả 409, vẫn còn 8. Số lượng không dương trả 400. Không tìm thấy đơn trả 404. Kho không phản hồi trả 503.

Bản thực hành dùng hai danh sách riêng trong RAM, gửi từng yêu cầu một. Khởi động lại dịch vụ nào sẽ đặt lại dữ liệu của dịch vụ đó. Chưa lưu vào cơ sở dữ liệu.

## Thông báo kết quả đơn qua RabbitMQ

Trước khi đặt đơn, chạy RabbitMQ tại `127.0.0.1:5672`. Nếu chưa có broker, dùng Docker:

```sh
docker run -d --name dt13-rabbitmq -p 127.0.0.1:5672:5672 rabbitmq:3-management
```

Chờ RabbitMQ sẵn sàng. Chạy hai dịch vụ trên, gửi đơn rồi mở terminal thứ ba: `dotnet run --project NotificationWorker`. Nếu đã có container này, lần sau dùng `docker start dt13-rabbitmq`.

Sau khi lưu đơn, OrderService gửi JSON vào hàng đợi `dt13.order.results`. Worker in trạng thái `Accepted` hoặc `Rejected` rồi xác nhận (ACK). Thông báo sai định dạng bị loại (NACK, không đưa lại vào hàng đợi). Worker không trừ kho. API đợi gửi thông báo nhưng không đợi Worker; trạng thái đơn đã xác định nên vẫn trả 201 hoặc 409, không trả 202.

Thử khi Worker tắt: đặt 2 rồi 99 bàn phím trên kho mới. Khi mở Worker, hai thông báo đang chờ được in ra, tồn vẫn là 8. Nếu RabbitMQ không kết nối được, API ghi lỗi, không hủy đơn và không tự gửi lại. Hàng đợi có thể còn thông báo cũ sau khi dịch vụ đơn khởi động lại.
