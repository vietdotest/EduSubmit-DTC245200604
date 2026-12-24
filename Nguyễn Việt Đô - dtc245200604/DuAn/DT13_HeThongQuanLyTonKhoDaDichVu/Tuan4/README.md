# Tuần 4 — Truy vấn tồn kho với GraphQL

Dùng .NET 10, chạy `dotnet run --project Stock.Api` tại thư mục tuần. Mở `requests.http` trong REST Client và gửi lần lượt từ trên xuống.

- `GET /products`: xem tồn kho ban đầu (10 bàn phím, 5 chuột).
- `POST /orders`: đặt 2 bàn phím trả 201, còn 8; đặt 99 trả 409, vẫn còn 8. Đầu vào không hợp lệ trả 400.
- `GET /orders/{id}`: tra trạng thái `Accepted` hoặc `Rejected`. Mã đơn chưa có trả 404.

Bản thực hành lưu trong RAM, gửi từng yêu cầu một. Chạy lại API để khôi phục dữ liệu mẫu.

Gửi `graphql.http` trước và sau khi tạo đơn. `POST /graphql` lấy đúng hai trường `name` và `quantity` từ cùng danh sách với REST. Đây là bản thực hành truy vấn độc lập, không cần chạy client SignalR của tuần trước.
