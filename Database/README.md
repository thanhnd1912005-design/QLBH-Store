# Tạo và kiểm tra QLBH_DB

Máy này dùng SQL Server 16 instance mặc định DUCTHANH. Trong SSMS chọn Database Engine, Server name `.` hoặc `DUCTHANH`, Windows Authentication. Chọn Trust server certificate cho máy phát triển dùng chứng chỉ tự ký. Connect, Refresh Databases, mở QLBH_DB → Tables → dbo.Products. Chạy Database/verify.sql trong New Query sau khi chọn QLBH_DB. Không cần tài khoản sa.

Từ thư mục gốc, trong PowerShell trên máy có SQL Server mặc định, sqlcmd và SDK 10 chạy

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File Database/setup.ps1
```

Script tạo User Secrets còn thiếu, khôi phục dotnet-ef, chạy migration rồi chạy cờ --seed trong Development. Cần quyền tạo database. Không xóa User Secrets sau khi tạo tài khoản, vì chạy lại không đổi mật khẩu. Để kiểm tra lại trực tiếp

```powershell
dotnet run --project QLBH.API -- --seed
sqlcmd -S . -E -C -d QLBH_DB -i Database/verify.sql -W
```

Demo.Seed chỉ khởi tạo kho trống. Khi Users hoặc Products đã có dữ liệu, nó bỏ qua toàn bộ để tránh ghi đè và tránh tạo lại sản phẩm đã xóa. Không dùng cách này để sửa bộ seed dở dang. seed.sql được nhúng vào Infrastructure và chỉ có sản phẩm. Đừng chạy riêng seed.sql trước Demo.Seed nếu muốn cả 80 dòng. PasswordHasher chạy bên C# và mỗi hash có salt riêng. Các hash lịch sử ngẫu nhiên không đại diện token đang dùng.

schema.sql do EF xuất, dùng trong database đã tạo và chọn đúng ở SSMS. Chỉ cần một cách áp dụng schema, bằng migration hoặc script. Để xuất lại sau khi thay đổi model

```powershell
dotnet ef migrations script -i -p QLBH.Infrastructure -s QLBH.API -o Database/schema.sql
```

Số liệu ban đầu là 20 dòng mỗi bảng nghiệp vụ, 2 Admin và 18 Customer. Bảng __EFMigrationsHistory do EF quản lý. Đăng nhập, đăng ký và quên mật khẩu thật sẽ làm số dòng thay đổi.
