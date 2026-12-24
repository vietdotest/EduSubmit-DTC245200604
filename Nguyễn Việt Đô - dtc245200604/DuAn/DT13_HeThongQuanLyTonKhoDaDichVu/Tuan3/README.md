# Tuần 3 — Theo dõi thay đổi tồn kho bằng SignalR

Sau khi chạy API và trước khi đặt hàng, mở thêm terminal chạy `dotnet run --project Stock.Client`. Khi hiện Ready, đặt 2 bàn phím. Client nhận `1:8` (mã sản phẩm:số còn lại). Đơn bị từ chối không phát `StockChanged`. Nếu lỡ thông báo, xem lại `GET /products`.

Dùng .NET 10, chạy `dotnet run --project Stock.Api` tại thư mục tuần. Mở `requests.http` trong REST Client và gửi lần lượt từ trên xuống.

- `GET /products`: xem tồn kho ban đầu (10 bàn phím, 5 chuột).
- `POST /orders`: đặt 2 bàn phím trả 201, còn 8; đặt 99 trả 409, vẫn còn 8. Đầu vào không hợp lệ trả 400.
- `GET /orders/{id}`: tra trạng thái `Accepted` hoặc `Rejected`. Mã đơn chưa có trả 404.

Bản thực hành lưu trong RAM, gửi từng yêu cầu một. Chạy lại API để khôi phục dữ liệu mẫu.
