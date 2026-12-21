# Thực hành trong VS Code

1. Mở QLBH.sln, chạy ứng dụng theo README. Bắt đầu ở QLBH.Client/Pages/Inventory.razor, tìm Load. Mở F12 → Network, lọc products, nhập ao và giá tối đa 200000. So query trong trình duyệt với Search của Products.cs. Đổi pageSize thành 101 trong Swagger và xem 400.
2. Attach debugger .NET vào QLBH.API, đặt breakpoint ở ProductsController.List và Products.List. Xem s.Keyword, dừng trước ToArrayAsync. So kết quả với truy vấn dưới đây trong SSMS.
3. Đọc Account.razor → Api.Call → AuthController.Login → Accounts.Login → Issue → Tokens.Sign. Đăng nhập để xem Set-Cookie trong Network. Không chia sẻ ảnh chụp header. Tải lại trang, quan sát POST refresh và so CreatedAt, RevokedAt của hai phiên gần nhất.
4. Xem Program.cs tại OnTokenValidated. So Customer và Admin cùng gọi admin/dashboard qua Postman. Dự đoán 401, 403, 200 trước khi thử. Đặt breakpoint ở Dashboard để biết yêu cầu nào vào được controller.
5. Đọc Flows.Inventory và Browser.cs trước khi thực hành PATCH. Chỉ dùng ID mẫu vừa tạo. Sau mỗi Save, kiểm tra Stock bằng SQL. Thử giá âm và giải thích vì sao dữ liệu không đổi.
6. Mở Mailpit khi thử quên mật khẩu. Theo dõi ResetPassword và UsedAt. Thử cùng liên kết lần hai, đối chiếu với Flows.Recovery. Đọc tiếp [sơ đồ từng thao tác](REQUEST_FLOW.md).

```sql
USE QLBH_DB;
SELECT Id,Name,Price FROM Products WHERE Name LIKE N'%ao%' AND Price<=200000 ORDER BY CreatedAt DESC,Id;
SELECT TOP 5 UserId,CreatedAt,ExpiresAt,RevokedAt FROM UserSessions ORDER BY CreatedAt DESC;
SELECT TOP 5 UserId,CreatedAt,ExpiresAt,UsedAt FROM PasswordResetTokens ORDER BY CreatedAt DESC;
```
