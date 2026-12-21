# Từ giao diện xuống SQL Server

Mỗi sơ đồ đi qua cùng một đường dẫn trong mã nguồn. Đọc kèm [kiến trúc](ARCHITECTURE.md). Câu SQL dưới đây mô tả thao tác để đặt breakpoint, không phải script chạy trực tiếp.

## Register

Trong QLBH.Client/Pages/Account.razor, `Submit` xử lý gửi biểu mẫu hoặc nút thao tác. Tạo tài khoản mới. Kiểm tra email trước khi băm mật khẩu và gán Customer. Nếu hai yêu cầu trùng nhau, khóa duy nhất chặn lần ghi sau với 409.

```http
POST /api/v1/auth/register HTTP/1.1
Host: localhost:5180
X-QLBH: 1
Content-Type: application/json

{"email":"{{email}}","password":"{{password}}","fullName":"Nguyễn Minh An"}
```

POST gửi yêu cầu tạo hoặc thực hiện hành động làm thay đổi trạng thái. Đường dẫn này cố định. Cho phép truy cập không có JWT.

```mermaid
sequenceDiagram
 participant C as Blazor
 participant A as API và middleware
 participant S as Accounts
 participant R as Store và Shop
 participant D as SQL Server
 C->>A: POST auth/register
 A->>S: Register (Public)
 S->>R: Query và Save nếu hợp lệ
 R->>D: SELECT Users theo Email, INSERT Users
 D-->>R: Kết quả
 R-->>S: Entity hoặc số dòng
 
 S-->>A: AuthController.Register
 A-->>C: HTTP 201
```

QLBH.API/Controllers/AuthController.cs gọi QLBH.Application/Services/Accounts.cs → Register. Store.Query trả IQueryable để EF dịch biểu thức thay vì tải toàn bộ bảng. Chuyển đến đăng nhập. Ví dụ rút gọn `{"id":21,"fullName":"Nguyễn Minh An","email":"{{email}}","phone":null,"role":"Customer"}`.

## Login

Trong QLBH.Client/Pages/Account.razor, `Submit` xử lý gửi biểu mẫu hoặc nút thao tác. Kiểm tra IsActive và PasswordHasher. Issue ký JWT và lưu hash của chuỗi ngẫu nhiên. Sai thông tin trả 401.

```http
POST /api/v1/auth/login HTTP/1.1
Host: localhost:5180
X-QLBH: 1
Content-Type: application/json

{"email":"{{email}}","password":"{{password}}"}
```

POST gửi yêu cầu tạo hoặc thực hiện hành động làm thay đổi trạng thái. Đường dẫn này cố định. Cho phép truy cập không có JWT.

```mermaid
sequenceDiagram
 participant C as Blazor
 participant A as API và middleware
 participant S as Accounts
 participant R as Store và Shop
 participant D as SQL Server
 C->>A: POST auth/login
 A->>S: Login (Public)
 S->>R: Query và Save nếu hợp lệ
 R->>D: SELECT Users, INSERT UserSessions
 D-->>R: Kết quả
 R-->>S: Entity hoặc số dòng
 
 S-->>A: AuthController.Login
 A-->>C: HTTP 200
```

QLBH.API/Controllers/AuthController.cs gọi QLBH.Application/Services/Accounts.cs → Login. Store.Query trả IQueryable để EF dịch biểu thức thay vì tải toàn bộ bảng. Đi tới dashboard hoặc danh sách theo user.role. Ví dụ rút gọn `{"accessToken":"<JWT>","user":{"id":1,"role":"Admin"}}`.

## Refresh

Trong QLBH.Client/Services/Api.cs, `Restore` điều phối yêu cầu từ giao diện. Dùng cookie một lần. So sánh hạn và RevokedAt, EF kiểm tra giá trị cũ khi ghi để hai yêu cầu không cùng thành công. Cookie cũ nhận 401.

```http
POST /api/v1/auth/refresh HTTP/1.1
Host: localhost:5180
X-QLBH: 1
Cookie: refresh=<giá trị do trình duyệt giữ>
```

POST gửi yêu cầu tạo hoặc thực hiện hành động làm thay đổi trạng thái. Đường dẫn này cố định. Cần cookie Strict và header X-QLBH. Thiếu header trả 403.

```mermaid
sequenceDiagram
 participant C as Blazor
 participant A as API và middleware
 participant S as Accounts
 participant R as Store và Shop
 participant D as SQL Server
 C->>A: POST auth/refresh
 A->>S: Refresh (Cookie)
 S->>R: Query và Save nếu hợp lệ
 R->>D: UPDATE UserSessions SET RevokedAt, INSERT UserSessions
 D-->>R: Kết quả
 R-->>S: Entity hoặc số dòng
 
 S-->>A: AuthController.Refresh
 A-->>C: HTTP 200
```

QLBH.API/Controllers/AuthController.cs gọi QLBH.Application/Services/Accounts.cs → Refresh. Store.Query trả IQueryable để EF dịch biểu thức thay vì tải toàn bộ bảng. Lưu JWT mới và thử lại yêu cầu tối đa một lần. Ví dụ rút gọn `{"accessToken":"<JWT mới>","user":{"id":1,"role":"Admin"}}`.

## Logout

Trong QLBH.Client/Pages/Account.razor, `Submit` xử lý gửi biểu mẫu hoặc nút thao tác. Đóng phiên theo sid của JWT đã xác thực. Cookie bị xóa. JWT cũ nhận 401 ngay cả khi chưa hết hạn.

```http
POST /api/v1/auth/logout HTTP/1.1
Host: localhost:5180
X-QLBH: 1
Authorization: Bearer <accessToken>
```

POST gửi yêu cầu tạo hoặc thực hiện hành động làm thay đổi trạng thái. Đường dẫn này cố định. JWT phải qua kiểm tra phiên.

```mermaid
sequenceDiagram
 participant C as Blazor
 participant A as API và middleware
 participant S as Accounts
 participant R as Store và Shop
 participant D as SQL Server
 C->>A: POST auth/logout
 A->>S: Logout (Bearer)
 S->>R: Query và Save nếu hợp lệ
 R->>D: UPDATE UserSessions SET RevokedAt
 D-->>R: Kết quả
 R-->>S: Entity hoặc số dòng
 
 S-->>A: AuthController.Logout
 A-->>C: HTTP 204
```

QLBH.API/Controllers/AuthController.cs gọi QLBH.Application/Services/Accounts.cs → Logout. Store.Query trả IQueryable để EF dịch biểu thức thay vì tải toàn bộ bảng. Xóa phiên trong RAM và mở đăng nhập. Response thành công không có body.

## Me

Trong QLBH.Client/Pages/Account.razor, `OnInitializedAsync` chạy khi mở trang. Lấy Profile do OnTokenValidated tạo từ User. Không xuất PasswordHash. Thiếu phiên trả 401.

```http
GET /api/v1/me HTTP/1.1
Host: localhost:5180
X-QLBH: 1
Authorization: Bearer <accessToken>
```

GET chỉ đọc dữ liệu. Đường dẫn này cố định. JWT phải qua kiểm tra phiên.

```mermaid
sequenceDiagram
 participant C as Blazor
 participant A as API và middleware
 participant S as OnTokenValidated
 participant R as Store và Shop
 participant D as SQL Server
 C->>A: GET me
 A->>S: Xác minh sid (Bearer)
 S->>R: Query
 R->>D: SELECT UserSessions JOIN Users
 D-->>R: Kết quả
 R-->>S: Entity hoặc số dòng
 
 S-->>A: AuthController.Me
 A-->>C: HTTP 200
```

Program.cs truy vấn Shop trực tiếp khi xác minh JWT. AuthController.Me đọc HttpContext.Items. Hiện tên, điện thoại, email, vai trò. Ví dụ rút gọn `{"id":1,"fullName":"Nguyễn Minh An","role":"Admin"}`.

## List

Trong QLBH.Client/Pages/Inventory.razor, `Load` điều phối yêu cầu từ giao diện. Đọc trang mặc định 12 mục. Danh mục và màu lấy độc lập để bộ lọc luôn đủ lựa chọn.

```http
GET /api/v1/products HTTP/1.1
Host: localhost:5180
X-QLBH: 1
```

GET chỉ đọc dữ liệu. Đường dẫn này cố định. Cho phép truy cập không có JWT.

```mermaid
sequenceDiagram
 participant C as Blazor
 participant A as API và middleware
 participant S as Products
 participant R as Store và Shop
 participant D as SQL Server
 C->>A: GET products
 A->>S: List (Public)
 S->>R: Query
 R->>D: SELECT Products ORDER BY CreatedAt DESC, Id OFFSET FETCH
 D-->>R: Kết quả
 R-->>S: Entity hoặc số dòng
 
 S-->>A: ProductsController.List
 A-->>C: HTTP 200
```

QLBH.API/Controllers/ProductsController.cs gọi QLBH.Application/Services/Products.cs → List. Store.Query trả IQueryable để EF dịch biểu thức thay vì tải toàn bộ bảng. Vẽ thẻ sản phẩm hoặc bảng kho. Ví dụ rút gọn `{"items":[{"name":"Áo cotton","category":"Áo","price":205000,"description":"Cotton nhẹ","color":"Kem","stock":8,"size":"M"}],"total":1}`.

## Get

Trong QLBH.Client/Pages/Inventory.razor, `OnInitializedAsync` chạy khi mở trang. Đọc một ID trên đường dẫn. SingleOrDefaultAsync không tìm thấy trả 404.

```http
GET /api/v1/products/{{productId}} HTTP/1.1
Host: localhost:5180
X-QLBH: 1
```

GET chỉ đọc dữ liệu. Thay {{productId}} bằng số nguyên. Route gán nó cho id. Cho phép truy cập không có JWT.

```mermaid
sequenceDiagram
 participant C as Blazor
 participant A as API và middleware
 participant S as Products
 participant R as Store và Shop
 participant D as SQL Server
 C->>A: GET products/id
 A->>S: Get (Public)
 S->>R: Query
 R->>D: SELECT Products WHERE Id = @id
 D-->>R: Kết quả
 R-->>S: Entity hoặc số dòng
 
 S-->>A: ProductsController.Get
 A-->>C: HTTP 200
```

QLBH.API/Controllers/ProductsController.cs gọi QLBH.Application/Services/Products.cs → Get. Store.Query trả IQueryable để EF dịch biểu thức thay vì tải toàn bộ bảng. Hiển thị chi tiết hoặc điền biểu mẫu sửa. Ví dụ rút gọn `{"name":"Áo cotton","category":"Áo","price":205000,"description":"Cotton nhẹ","color":"Kem","stock":8,"size":"M"}`.

## Create

Trong QLBH.Client/Pages/Inventory.razor, `Save` xử lý gửi biểu mẫu hoặc nút thao tác. Tạo biến thể mới. Write bắt buộc đủ bảy trường, kiểm tra chú thích Product. Giá âm hoặc thiếu tên trả 400.

```http
POST /api/v1/products HTTP/1.1
Host: localhost:5180
X-QLBH: 1
Authorization: Bearer <accessToken>
Content-Type: application/json

{"name":"Áo cotton","category":"Áo","price":205000,"description":"Cotton nhẹ","color":"Kem","stock":8,"size":"M"}
```

POST gửi yêu cầu tạo hoặc thực hiện hành động làm thay đổi trạng thái. Đường dẫn này cố định. JWT phải hợp lệ (401 nếu sai), sau đó Role phải là Admin (403 nếu thiếu quyền).

```mermaid
sequenceDiagram
 participant C as Blazor
 participant A as API và middleware
 participant S as Products
 participant R as Store và Shop
 participant D as SQL Server
 C->>A: POST products
 A->>S: Write (Admin)
 S->>R: Query và Save nếu hợp lệ
 R->>D: INSERT Products OUTPUT INSERTED.Id
 D-->>R: Kết quả
 R-->>S: Entity hoặc số dòng
 
 S-->>A: ProductsController.Create
 A-->>C: HTTP 201
```

QLBH.API/Controllers/ProductsController.cs gọi QLBH.Application/Services/Products.cs → Write. Store.Query trả IQueryable để EF dịch biểu thức thay vì tải toàn bộ bảng. Quay về kho sau khi lưu. Ví dụ rút gọn `{"name":"Áo cotton","category":"Áo","price":205000,"description":"Cotton nhẹ","color":"Kem","stock":8,"size":"M","id":21}`.

## Update

Trong QLBH.Client/Pages/Inventory.razor, `Save` xử lý gửi biểu mẫu hoặc nút thao tác. Gửi những trường cần sửa. Write ghép với bản hiện có để kiểm tra rồi chép các trường được phép. Id trong body trả 400.

```http
PATCH /api/v1/products/{{productId}} HTTP/1.1
Host: localhost:5180
X-QLBH: 1
Authorization: Bearer <accessToken>
Content-Type: application/json

{"stock":9}
```

PATCH chỉ sửa các trường đã gửi. Thay {{productId}} bằng số nguyên. Route gán nó cho id. JWT phải hợp lệ (401 nếu sai), sau đó Role phải là Admin (403 nếu thiếu quyền).

```mermaid
sequenceDiagram
 participant C as Blazor
 participant A as API và middleware
 participant S as Products
 participant R as Store và Shop
 participant D as SQL Server
 C->>A: PATCH products/id
 A->>S: Write (Admin)
 S->>R: Query và Save nếu hợp lệ
 R->>D: SELECT Products, UPDATE Products SET Stock, UpdatedAt
 D-->>R: Kết quả
 R-->>S: Entity hoặc số dòng
 
 S-->>A: ProductsController.Update
 A-->>C: HTTP 200
```

QLBH.API/Controllers/ProductsController.cs gọi QLBH.Application/Services/Products.cs → Write. Store.Query trả IQueryable để EF dịch biểu thức thay vì tải toàn bộ bảng. Hiện thông báo lưu và tải lại kho. Ví dụ rút gọn `{"name":"Áo cotton","category":"Áo","price":205000,"description":"Cotton nhẹ","color":"Kem","stock":9,"size":"M"}`.

## Delete

Trong QLBH.Client/Pages/Inventory.razor, `Delete` điều phối yêu cầu từ giao diện. Xác nhận trước khi xóa vĩnh viễn. Nếu hàng đã bị xóa, Get trả 404.

```http
DELETE /api/v1/products/{{productId}} HTTP/1.1
Host: localhost:5180
X-QLBH: 1
Authorization: Bearer <accessToken>
```

DELETE xóa tài nguyên theo ID. Thay {{productId}} bằng số nguyên. Route gán nó cho id. JWT phải hợp lệ (401 nếu sai), sau đó Role phải là Admin (403 nếu thiếu quyền).

```mermaid
sequenceDiagram
 participant C as Blazor
 participant A as API và middleware
 participant S as Products
 participant R as Store và Shop
 participant D as SQL Server
 C->>A: DELETE products/id
 A->>S: Delete (Admin)
 S->>R: Query và Save nếu hợp lệ
 R->>D: SELECT Products, DELETE Products WHERE Id = @id
 D-->>R: Kết quả
 R-->>S: Entity hoặc số dòng
 
 S-->>A: ProductsController.Delete
 A-->>C: HTTP 204
```

QLBH.API/Controllers/ProductsController.cs gọi QLBH.Application/Services/Products.cs → Delete. Store.Query trả IQueryable để EF dịch biểu thức thay vì tải toàn bộ bảng. Nạp lại trang hoặc lùi một trang. Response thành công không có body.

## Search

Trong QLBH.Client/Pages/Inventory.razor, `Search → Load` điều phối yêu cầu từ giao diện. Dùng query để chia sẻ tiêu chí đọc. List nối Where và sắp xếp thêm theo Id khi trùng giá. Giá đảo ngược trả 400. Không khớp trả 200.

```http
GET /api/v1/products?keyword=ao&size=S&color=Kem&category=Áo%20thun&minPrice=100000&maxPrice=500000&sortBy=price&sortOrder=asc&page=1&pageSize=10 HTTP/1.1
Host: localhost:5180
X-QLBH: 1
```

GET chỉ đọc dữ liệu. [FromQuery] ánh xạ chuỗi sau dấu hỏi vào Search. Cho phép truy cập không có JWT.

```mermaid
sequenceDiagram
 participant C as Blazor
 participant A as API và middleware
 participant S as Products
 participant R as Store và Shop
 participant D as SQL Server
 C->>A: GET products
 A->>S: List (Public)
 S->>R: Query
 R->>D: SELECT COUNT, SELECT Products WHERE ... ORDER BY Price, Id OFFSET FETCH
 D-->>R: Kết quả
 R-->>S: Entity hoặc số dòng
 
 S-->>A: ProductsController.List
 A-->>C: HTTP 200
```

QLBH.API/Controllers/ProductsController.cs gọi QLBH.Application/Services/Products.cs → List. Store.Query trả IQueryable để EF dịch biểu thức thay vì tải toàn bộ bảng. Thay kết quả và tổng số, hiện trạng thái rỗng nếu cần. Ví dụ rút gọn `{"items":[],"total":0}`.

## Dashboard

Trong QLBH.Client/Pages/Inventory.razor, `OnInitializedAsync` chạy khi mở trang. Đếm sản phẩm, dòng có Stock lớn hơn 0, hết kho và danh mục khác nhau. Customer nhận 403.

```http
GET /api/v1/admin/dashboard HTTP/1.1
Host: localhost:5180
X-QLBH: 1
Authorization: Bearer <accessToken>
```

GET chỉ đọc dữ liệu. Đường dẫn này cố định. JWT phải hợp lệ (401 nếu sai), sau đó Role phải là Admin (403 nếu thiếu quyền).

```mermaid
sequenceDiagram
 participant C as Blazor
 participant A as API và middleware
 participant S as Products
 participant R as Store và Shop
 participant D as SQL Server
 C->>A: GET admin/dashboard
 A->>S: Dashboard (Admin)
 S->>R: Query
 R->>D: COUNT, DISTINCT Category, SELECT TOP 5 Products
 D-->>R: Kết quả
 R-->>S: Entity hoặc số dòng
 
 S-->>A: ProductsController.Dashboard
 A-->>C: HTTP 200
```

QLBH.API/Controllers/ProductsController.cs gọi QLBH.Application/Services/Products.cs → Dashboard. Store.Query trả IQueryable để EF dịch biểu thức thay vì tải toàn bộ bảng. Hiện bốn số liệu và năm mẫu mới. Ví dụ rút gọn `{"total":20,"available":17,"soldOut":3,"categories":16,"recent":[]}`.

## Forgot

Trong QLBH.Client/Pages/Account.razor, `Submit` xử lý gửi biểu mẫu hoặc nút thao tác. Tạo yêu cầu phục hồi. Nếu email hoạt động, lưu hash và gửi liên kết 15 phút qua SMTP. Cùng thông báo cho email lạ. Quá 5 lần mỗi IP trong 10 phút nhận 429.

```http
POST /api/v1/auth/forgot-password HTTP/1.1
Host: localhost:5180
X-QLBH: 1
Content-Type: application/json

{"email":"{{email}}"}
```

POST gửi yêu cầu tạo hoặc thực hiện hành động làm thay đổi trạng thái. Đường dẫn này cố định. Cho phép truy cập không có JWT.

```mermaid
sequenceDiagram
 participant C as Blazor
 participant A as API và middleware
 participant S as Accounts
 participant R as Store và Shop
 participant D as SQL Server
 C->>A: POST auth/forgot-password
 A->>S: ForgotPassword (Public)
 S->>R: Query và Save nếu hợp lệ
 R->>D: SELECT Users, INSERT PasswordResetTokens nếu có
 D-->>R: Kết quả
 R-->>S: Entity hoặc số dòng
 S->>Mailpit: SMTP khi có tài khoản
 S-->>A: AuthController.Forgot
 A-->>C: HTTP 200
```

QLBH.API/Controllers/AuthController.cs gọi QLBH.Application/Services/Accounts.cs → ForgotPassword. Store.Query trả IQueryable để EF dịch biểu thức thay vì tải toàn bộ bảng. Thông báo kiểm tra email. Ví dụ rút gọn `{"message":"Nếu tài khoản tồn tại, hãy kiểm tra email."}`.

## Reset

Trong QLBH.Client/Pages/Account.razor, `Submit` xử lý gửi biểu mẫu hoặc nút thao tác. Đọc token từ fragment email. So khớp hash, hạn, UsedAt và mốc cập nhật tài khoản. SaveChangesAsync ghi nguyên tử mật khẩu, UsedAt và thu hồi phiên. Dùng lại trả 400.

```http
POST /api/v1/auth/reset-password HTTP/1.1
Host: localhost:5180
X-QLBH: 1
Content-Type: application/json

{"token":"{{resetToken}}","newPassword":"{{newPassword}}"}
```

POST gửi yêu cầu tạo hoặc thực hiện hành động làm thay đổi trạng thái. Đường dẫn này cố định. Cho phép truy cập không có JWT.

```mermaid
sequenceDiagram
 participant C as Blazor
 participant A as API và middleware
 participant S as Accounts
 participant R as Store và Shop
 participant D as SQL Server
 C->>A: POST auth/reset-password
 A->>S: ResetPassword (Public)
 S->>R: Query và Save nếu hợp lệ
 R->>D: UPDATE Users, PasswordResetTokens, UserSessions
 D-->>R: Kết quả
 R-->>S: Entity hoặc số dòng
 
 S-->>A: AuthController.Reset
 A-->>C: HTTP 204
```

QLBH.API/Controllers/AuthController.cs gọi QLBH.Application/Services/Accounts.cs → ResetPassword. Store.Query trả IQueryable để EF dịch biểu thức thay vì tải toàn bộ bảng. Chuyển về đăng nhập bằng mật khẩu mới. Response thành công không có body.
