# Dữ liệu

```mermaid
erDiagram
 Products o|--o{ StockMovements : "biến động"
 StockMovements {
 int Id PK
 int ProductId FK
 nvarchar Label
 int Before
 int After
 nvarchar Reason
 datetime2 CreatedAt
 }
 Users ||--o{ UserSessions : "có phiên"
 Users ||--o{ PasswordResetTokens : "yêu cầu"
 Users {
 int Id PK
 nvarchar Email UK
 nvarchar FullName
 nvarchar PasswordHash
 nvarchar Phone
 nvarchar Role
 bit IsActive
 datetime2 CreatedAt
 datetime2 UpdatedAt
 }
 UserSessions {
 uniqueidentifier Id PK
 int UserId FK
 nvarchar RefreshTokenHash UK
 datetime2 ExpiresAt
 datetime2 RevokedAt
 datetime2 CreatedAt
 }
 PasswordResetTokens {
 uniqueidentifier Id PK
 int UserId FK
 nvarchar TokenHash UK
 datetime2 ExpiresAt
 datetime2 UsedAt
 datetime2 CreatedAt
 }
 Products {
 int Id PK
 nvarchar Name
 nvarchar Category
 nvarchar Description
 decimal Price
 nvarchar Color
 nvarchar Size
 int Stock
 nvarchar ImageUrl
 datetime2 CreatedAt
 datetime2 UpdatedAt
 }
```

Mỗi Product là một tổ hợp mẫu, màu, size. Price là decimal(18,2). Xem Shop.OnModelCreating để đối chiếu CK_Inventory, CK_Product, CK_User, CK_Session, CK_Reset. Index giá hỗ trợ lọc khoảng, index Category/Color/Size hữu ích khi bắt đầu lọc theo Category. Name dùng Vietnamese_100_CI_AI để tìm không phân biệt hoa thường và dấu. Contains có thể phải quét nhiều dòng khi từ khóa nằm giữa tên.

[Khởi tạo và kiểm tra bằng SSMS](../Database/README.md).

## Giỏ và mã giảm giá

Sau StockHistory, chạy migration Shopping rồi Coupons. CartItems có khóa ghép UserId và ProductId, Quantity dương, Version do SQL Server sinh. Xóa tài khoản hoặc sản phẩm sẽ xóa dòng giỏ liên quan. Coupons có Code, Percent, MaxDiscount, Active và ExpiresUtc (UTC, NULL nếu không hết hạn). SHOP15 là mã mẫu. Chưa có màn hình quản trị mã.

Khi xác nhận, Shopping.Place đọc lại hàng và tính tiền. Một lần SaveChanges của EF Core ghi giảm tồn, thêm StockMovements với lý do “Khách mua hàng” và xóa các dòng vừa mua. Stock và Price là concurrency token, dòng giỏ dùng rowversion. Lỗi ghi sẽ hủy cả giao dịch. Cùng giao dịch đó lưu Purchases và PurchaseLines. Không thu tiền hay lưu thông tin thanh toán.

Migration PurchaseHistory sau Coupons thêm Purchases và PurchaseLines. Dòng hàng lưu tên, màu, cỡ và giá khi mua, độc lập với sản phẩm hiện tại. Khi xóa tài khoản, CustomerId trên các đơn cũ chuyển thành NULL. Không dựng lại đơn từ lịch sử kho vì thiếu thông tin người mua và giá.
