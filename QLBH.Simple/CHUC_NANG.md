![alt text](image.png)# Ghi chú chức năng quản lý sản phẩm

Ứng dụng dùng một bảng Products. Mỗi lượt mua xử lý một sản phẩm và không lưu đơn hàng. Mở [giao diện](Views/Products/Index.cshtml) để xem các form gửi dữ liệu đến [ProductsController](Controllers/ProductsController.cs).

| Thao tác | Cách kiểm tra | Nơi xử lý |
|---|---|---|
| Thêm | Nhập tên, giá và tồn. ID tự sinh, sản phẩm mới đứng đầu danh sách. | ProductService.Save với id = 0, ProductRepository.SaveProduct |
| Xem | Kiểm tra ID, tên, giá bán và tồn trên từng dòng. | ProductsController.Index, ProductService.List |
| Sửa | Mở Sửa / Xóa, đổi dữ liệu rồi Lưu. ID giữ nguyên. | ProductService.Save với ID có sẵn |
| Xóa | Chọn Xóa sản phẩm và xác nhận. Dòng biến mất khỏi danh sách. | ProductService.Delete, ProductRepository.DeleteProduct |
| Tìm tên | Nhập một phần tên rồi bấm Lọc. | ProductRepository.Search dùng Contains |
| Lọc giá | Có thể nhập một hoặc hai mốc, tính cả hai biên và kết hợp tìm tên. Đặt lại để xem tất cả. | ProductService.List chặn giá âm hoặc khoảng đảo ngược, ProductRepository.Search lọc trong SQL |
| Mua | Nhập số lượng, bấm Mua. Xem tên, số lượng, tạm tính, giảm giá, phải trả và tồn mới. Hàng hết sẽ ẩn nút Mua. | ProductService.Buy, ProductRepository.Deduct, Receipt.Payable |

## Quy tắc cần giải thích

- [ProductForm](Models/ProductForm.cs) phân biệt tồn bị thiếu và tồn bằng 0. [Service](Services/ProductService.cs) từ chối tên trống, giá không dương, tồn thiếu hoặc âm. Giá nhập theo đồng nguyên.
- [PurchaseRequest](DTOs/PurchaseRequest.cs) nhận ID và số lượng. Server đọc giá từ DB, từ chối số lượng mua không dương hoặc vượt tồn. Giá và tổng tiền gửi thêm từ trình duyệt không được sử dụng.
- [Repository](Repositories/ProductRepository.cs) kiểm tra giá và tồn ngay trong lệnh trừ kho. Nếu không cập nhật được dòng nào, Service báo lỗi. Khi sửa hoặc xóa, rowversion giúp phát hiện dữ liệu đã thay đổi kể từ khi mở trang.
- [Receipt](DTOs/Receipt.cs) tính phải trả bằng tạm tính trừ giảm giá. Đề không quy định làm tròn nên giữ phần lẻ đến 0,1 đồng.

## Ví dụ kiểm tra độc lập

| Giá × số lượng | Tồn đầu | Giảm | Phải trả | Tồn cuối |
|---|---:|---:|---:|---:|
| 499.999 × 1 | 1 | 0 | 499.999 | 0 |
| 250.000 × 2 | 3 | 50.000 | 450.000 | 1 |
| 300.000 × 2 | 2 | 60.000 | 540.000 | 0 |
| 250.000 × 4 | 3 | — | Từ chối | 3 |

Xem [hướng dẫn chạy và sáu câu hỏi](README.md) và [kiểm thử HTTP trên DB riêng](Tests/Test-Shop.ps1).