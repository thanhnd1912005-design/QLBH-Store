# Kiểm thử

Chạy Mailpit trên 127.0.0.1 cổng 1025 và 8025. Cần Edge, SDK 10 và tài khoản Windows có quyền tạo, xóa database kiểm thử trên SQL Server mặc định. Từ thư mục solution chạy `dotnet build` rồi `dotnet test --no-build`. Không cần mở API riêng. Flows.InitializeAsync tạo tên QLBH_Test_ với GUID ngẫu nhiên và đối chiếu tên trước migration. DisposeAsync chỉ xóa database đúng tên đã tạo.

|Bài xUnit|Kiểm tra thực tế|
|---|---|
|Database|Migration, seed hai lần, 4 bảng, đếm PK, vi phạm FK, email trùng và tồn âm|
|Auth|Đăng ký, dữ liệu sai, trùng, Role giả, mật khẩu sai, JWT hợp lệ, sửa đổi, hết hạn, /me, xoay cookie, gửi lại cookie sau xoay và logout|
|Inventory|401, 403, Admin, dashboard, CRUD, PATCH một trường, ID bất biến, thiếu dữ liệu, giá và kho âm, lọc tổng hợp, thứ tự giá, phân trang, tập rỗng, 404|
|Recovery|Email lạ, nhận thư qua Mailpit, token hết hạn, dùng lại, đổi mật khẩu, phiên cũ, đăng nhập mật khẩu cũ và mới|
|Browser|Playwright chạy Edge headless qua Kestrel, đăng ký, SQL, login, lọc, chặn trang Admin, logout, khôi phục qua thư, login mới, dashboard, tạo, sửa kho và xác nhận xóa đối chiếu SQL|

Trong Browser, liên kết email được đọc qua API Mailpit và mở với cổng Kestrel ngẫu nhiên của bài test. Không gửi thư ra ngoài. Các thao tác đăng nhập thành công tạo phiên mới. Chỉ chạy truy vấn đọc trên QLBH_DB khi muốn giữ nguyên số liệu seed.

Các kết quả nằm ở STATUS.md. Chưa đo tải, kiểm thử nhiều tab, chạy Postman trực tiếp hoặc đánh giá hiển thị trên thiết bị di động thật.
