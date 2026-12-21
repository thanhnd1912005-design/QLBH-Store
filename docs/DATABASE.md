# Dữ liệu

```mermaid
erDiagram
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
