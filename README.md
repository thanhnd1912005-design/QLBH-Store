# QLBH · Quản lý quần áo

Mở thư mục D:\ASP.NET\QLBH trong VS Code và chọn QLBH.sln. Dự án dùng .NET 10 và SQL Server mặc định trên máy. API phục vụ cả Blazor WebAssembly.

- [Bộ sưu tập](http://localhost:5180/products) · [Đăng nhập](http://localhost:5180/login) · [Swagger](http://localhost:5180/swagger/index.html)
- [Health](http://localhost:5180/health) · [API sản phẩm](http://localhost:5180/api/v1/products) · [Mailpit](http://127.0.0.1:8025)

## Tài khoản Development

Admin dùng admin1@example.test, Customer dùng customer3@example.test. Xem riêng mật khẩu demo bằng lệnh sau từ thư mục gốc, không chia sẻ đầu ra.

```powershell
dotnet user-secrets list --project QLBH.API | Select-String '^DemoPassword = '
```

## Chạy lại

Máy hiện tại đã tạo database và cấu hình. Nếu ứng dụng đang chạy thì chỉ cần mở liên kết. Sau khi khởi động lại máy, dùng PowerShell tại thư mục gốc.

```powershell
Start-Process .local/mailpit.exe -WindowStyle Hidden -ArgumentList '--listen 127.0.0.1:8025 --smtp 127.0.0.1:1025'
dotnet run --project QLBH.API
```

Mailpit lưu thư tại máy, không chuyển ra Internet. File thực thi trong .local không đưa lên Git. Máy mới cần cài Mailpit hoặc chạy `docker compose up -d mailpit` nếu Docker hoạt động. Chỉ dùng một cách. Làm theo [hướng dẫn database](Database/README.md) trước lần chạy đầu trên máy mới. Để dừng bản đang chạy nền trên máy này, xem PID bằng `Get-Process QLBH.API,mailpit` và dừng đúng tiến trình QLBH trước khi build lại.

## Đọc và kiểm tra

- [Thực hành](docs/LEARNING_GUIDE.md) · [Luồng từng chức năng](docs/REQUEST_FLOW.md) · [Kiến trúc](docs/ARCHITECTURE.md)
- [ERD](docs/DATABASE.md) · [API và Postman](docs/API.md) · [Kiểm thử](docs/TESTING.md) · [Tiến độ](docs/STATUS.md)

Chỉ sử dụng cấu hình này trên máy phát triển. Đặt JwtKey dạng Base64 tối thiểu 32 byte ngẫu nhiên, DemoPassword qua User Secrets. AccessMinutes mặc định 15, RefreshDays mặc định 7. Cập nhật Site khi đổi địa chỉ liên kết email.
