# Nhật ký nghiệm thu

Giai đoạn 12 · đã chạy kiểm thử tích hợp và ghi tài liệu.

|Giai đoạn|Trạng thái và bằng chứng|
|---|---|
|1|REAL_PASS .NET 10.0.405, QLBH.sln, 6 project, Git local, /health 200. Docker daemon BLOCKED, dùng Mailpit Windows.|
|2|REAL_PASS Shop, Initial migration trên DUCTHANH, QLBH_DB, schema.sql. 4 PK, 2 FK, 1 UNIQUE, 5 CHECK ngoài bảng EF.|
|3|REAL_PASS Demo.Seed và verify.sql hai lần đều 20 Users, 20 Products, 20 UserSessions, 20 PasswordResetTokens. 2 Admin, 18 Customer, 3 hết hàng. Không có token mẫu hoạt động.|
|4–5|REAL_PASS Accounts, Tokens, AuthController, Program.cs. Auth và Inventory qua kiểm tra JWT, rotation, cookie cũ, logout, 401 và 403.|
|6–7|REAL_PASS Products, ProductsController, Store. Inventory và Browser qua CRUD, lọc và phân trang trong bộ kiểm thử.|
|8|REAL_PASS SMTP Mailpit, Recovery và Browser qua luồng đặt lại.|
|9–10|REAL_PASS Client/App, Pages, Services, wwwroot. Edge chạy luồng chính và đối chiếu SQL trong database riêng.|
|11|REAL_PASS build 0 lỗi 0 cảnh báo. dotnet test --no-build 5/5 trong 41 giây. /products, /health, /api/v1/products, /swagger/index.html và /swagger/v1/swagger.json đều 200. SQL sau test vẫn 80 dòng.|
|12|Đã viết README, Database/README, tài liệu docs, ERD, sơ đồ tuần tự và Postman. NOT_RUN thao tác trực tiếp trong Postman, SSMS và Docker Compose.|

Đã khắc phục lỗi quyền truy cập SDK và SQL trong sandbox, nguồn NuGet thiếu, cảnh báo phụ thuộc, lỗi Razor nhận nhầm biến page và bài test phụ thuộc thứ tự sản phẩm cùng giờ tạo. Lần chạy Edge sau kiểm tra tổng số trước khi lọc đích danh. Sử dụng HTTP localhost, Windows Authentication và User Secrets cho Development. Ảnh minh họa SVG theo nhóm áo/quần và màu. Bước tiếp theo nếu triển khai ngoài máy là cấu hình TLS, SMTP và kiểm thử tải.

22/12/2026 · REAL_PASS thay SVG của 20 sản phẩm mẫu bằng 4 JPEG trong wwwroot/wear, cập nhật seed.sql và app.css. SQL và API xác nhận 5 sản phẩm mỗi ảnh, cả 4 URL trả image/jpeg.
