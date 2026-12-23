# Quản lý sản phẩm và mô phỏng mua hàng

Từ thư mục gốc của kho mã, dùng SDK .NET 10 và SQL Server đang chạy trên máy.

```powershell
dotnet run --project QLBH.Simple --urls http://localhost:5297
```

Mở http://localhost:5297 và thêm sản phẩm đầu tiên. Dự án chạy độc lập với QLBH.API. Mặc định dùng Windows Authentication trên instance mặc định, tự tạo QLBH_Simple với một bảng Products. Tài khoản cần quyền tạo DB nếu DB chưa có. Có thể đặt biến môi trường ConnectionStrings__Products để trỏ tới DB riêng trống trên instance khác. Không dùng DB của hệ thống cũ. Chỉ chạy cục bộ vì mọi người truy cập đều có quyền sửa và xóa.

Giá nhập theo đồng nguyên. Phần giảm giữ chính xác đến một phần mười đồng vì đề chưa quy định làm tròn. Mỗi lần mua áp dụng cho một mặt hàng. Ví dụ 2 × 250.000 ₫ được giảm 50.000 ₫, phải trả 450.000 ₫. Không lưu đơn hàng.

## Cấu trúc bài tập

Trong VS Code mở thư mục gốc QLBH, chọn **QLBH.Simple · Quản lý sản phẩm** trong Run and Debug rồi nhấn F5.

```text
QLBH.Simple/
├── Controllers/ProductsController.cs
├── Services/
│   ├── ProductService.cs
│   └── ShopException.cs
├── Repositories/ProductRepository.cs
├── Data/ShopDbContext.cs
├── Entities/Product.cs
├── Models/
│   ├── ProductForm.cs
│   └── Catalog.cs
├── DTOs/
│   ├── PurchaseRequest.cs
│   └── Receipt.cs
├── Views/Products/Index.cshtml
├── wwwroot/css/shop.css
├── Tests/Test-Shop.ps1
├── Program.cs
├── QLBH.Simple.csproj
└── README.md
```

## Sáu câu hỏi thực hành

1. **Thư mục có vai trò gì?** Program.cs cấu hình MVC, EF Core và khởi tạo DB. Controllers nhận HTTP. Services xử lý nghiệp vụ. Repositories truy vấn và ghi SQL Server. Entities/Product.cs ánh xạ một dòng trong bảng. Models chứa dữ liệu form và danh sách hiển thị. DTOs chứa dữ liệu trao đổi khi mua. Views/Products/Index.cshtml dựng HTML, wwwroot chứa CSS.
2. **Nhấn Mua thì chuyện gì xảy ra?** Form gửi POST /Products/Buy với id, quantity và mã chống giả mạo. MVC gắn dữ liệu vào PurchaseRequest. ProductsController.Buy gọi ProductService.Buy để đọc sản phẩm qua repository, kiểm tra số lượng, tính tiền theo giá trong DB và trừ kho. Controller nhận Receipt, đặt thông báo vào TempData và chuyển hướng về Index để đọc tồn mới. Tải lại trang sau đó không gửi lại POST.
3. **Tại sao kiểm tra tồn hai lần?** ProductService.Buy kiểm tra số lượng dương và đủ tồn để báo lỗi nghiệp vụ. ProductRepository.Deduct đưa điều kiện đủ tồn và đúng giá vào cùng lệnh UPDATE trừ kho. Nếu hai người cùng thấy còn một món, chỉ một lệnh trừ được món đó. Lệnh còn lại cập nhật 0 dòng và Service báo lỗi. SQL còn có ràng buộc giá dương và tồn không âm.
4. **Repository làm gì?** Data/ShopDbContext.cs định nghĩa bảng. ProductRepository dùng ShopDbContext để tìm theo ID, lọc tên và giá gồm cả hai đầu mút, lưu, xóa và trừ tồn. Cột kỹ thuật rowversion do SQL Server tạo giúp phát hiện form sửa hoặc xóa đã cũ. Quy tắc giảm giá nằm trong Service.
5. **DTO dùng để làm gì?** PurchaseRequest chỉ mang Id và Quantity. Dù người dùng gửi thêm giá hay tổng tiền, Service chỉ dùng giá lấy từ DB. Receipt trả về tiền gốc, tiền giảm và tiền phải trả.
6. **Có thể bỏ Service không?** Có, nếu chuyển đủ logic sang Controller. Khi đó quy tắc mua phụ thuộc vào lớp HTTP, khó kiểm thử riêng và dễ bị viết lặp nếu thêm API hoặc giao diện khác.

## Kiểm thử tích hợp

Trên Windows có sqlcmd, chạy từ thư mục gốc với cổng 5298 trống.

```powershell
dotnet build QLBH.Simple
powershell.exe -NoProfile -File QLBH.Simple/Tests/Test-Shop.ps1
```

Script khởi chạy bản Debug, gửi HTTP qua form MVC với cookie và token, dùng DB QLBH_Simple_Test_ kèm GUID riêng trên SQL Server mặc định và dọn DB đó khi kết thúc.

Xem [ghi chú từng chức năng và ví dụ tính tiền](CHUC_NANG.md).
