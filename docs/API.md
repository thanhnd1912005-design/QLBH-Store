# API tại http://localhost:5180/api/v1

## Nhập và xuất kho

Admin mở Kho hàng → Nhập / xuất ở dòng cần điều chỉnh. Chọn loại, số lượng nguyên dương và lý do rồi bấm Ghi nhận. Lịch sử kho hiển thị 20 dòng mỗi trang. Tại màn hình chi tiết chỉ hiện lịch sử của sản phẩm đã chọn.

- GET /products?availability=low lọc tồn từ 1 đến 5. Dùng empty cho hết hàng hoặc available cho còn hàng.
- GET /admin/stock?page=1 trả lịch sử cho Admin. Thêm productId để lọc theo sản phẩm.
- POST /admin/stock/{id} dùng Bearer của Admin và body bên dưới. expectedStock là tồn kho trước khi thao tác, outgoing bằng true để xuất.

```json
{"quantity":3,"outgoing":false,"reason":"Bổ sung hàng","expectedStock":8}
```

Thành công trả 200 với sản phẩm mới cập nhật. Xuất quá tồn trả 400. Nếu tồn đã thay đổi thì trả 409, cần tải lại trước khi nhập tiếp. Khi sửa thông tin sản phẩm, giao diện cũng gửi expectedStock qua query của PATCH để tránh ghi đè số tồn cũ.

## Quản lý người dùng

Đăng nhập Admin và chọn Quản lý người dùng tại /admin/users. Trong Postman dùng thư mục Admin users, nhập targetUserId của tài khoản thử nghiệm sau khi đọc danh sách. Các lệnh dưới đây dùng Bearer JWT, không cần body.

|Phương thức|Đường dẫn|Kết quả|
|---|---|---|
|GET|/admin/users|200, tên, email, vai trò, trạng thái, số phiên còn hiệu lực và ID|
|GET|/admin/users/{id}/sessions|200, lịch sử phiên mới nhất trước, gồm ID, thời gian tạo, hết hạn, thu hồi và trạng thái|
|POST|/admin/users/{id}/sessions/{sessionId}/force-logout|204, thu hồi đúng phiên đang hoạt động của tài khoản này. Sai tài khoản trả 404, phiên đã kết thúc trả 409|
|PATCH|/admin/users/{id}/lock|204, khóa và thu hồi mọi phiên đang hoạt động|
|PATCH|/admin/users/{id}/unlock|204, cho phép đăng nhập mới|
|POST|/admin/users/{id}/force-logout|204, thu hồi các phiên hiện tại, giữ nguyên trạng thái tài khoản|
|DELETE|/admin/users/{id}|Chỉ xóa Customer cùng phiên và token đặt lại mật khẩu (204). Xóa Admin khác trả 403, tự xóa trả 409.|

Email là tên đăng nhập. Bấm họ tên hoặc email để mở lịch sử. Giờ hiển thị theo UTC+7. Mỗi lần xoay refresh token tạo thêm một dòng phiên, vì vậy số dòng không thể dùng để đếm thiết bị hoặc số lần nhập mật khẩu. RevokedAt ghi thời điểm thu hồi, không ghi nguyên nhân. API chỉ trả các trường trong AccountRow và SessionRow, không gửi mật khẩu, token hoặc mã băm. Trong Postman, lấy sessionId từ trường id của phiên đang hoạt động.

Khách nhận 401, Customer nhận 403, ID không tồn tại trả 404. Với Admin khác, danh sách chỉ trả trường email dùng để đăng nhập. Xem lịch sử phiên của Admin khác trả 403. Admin vẫn xem được phiên của chính mình và của Customer. Khóa, mở khóa, buộc đăng xuất một hoặc mọi phiên và xóa Admin khác đều trả 403. Tự thao tác qua API quản trị trả 409. Chỉ được quản lý Customer. UI hỏi xác nhận trước khi gửi. AdminUsersController gọi UserManagement.Change trong giao dịch SQL Server. OnTokenValidated từ chối phiên bị thu hồi ngay ở yêu cầu tiếp theo. App.razor kiểm tra /me mỗi 10 giây khi đã đăng nhập. Tab nền hoặc mất kết nối có thể cập nhật chậm hơn. Nhấn Làm mới để cập nhật số phiên trong bảng.

|Phương thức|Đường dẫn|Quyền|Thành công|
|---|---|---|---|
|POST|auth/register|Công khai|201|
|POST|auth/login|Công khai|200|
|POST|auth/refresh|Cookie|200|
|POST|auth/logout|Bearer|204|
|GET|me|Bearer|200|
|GET|products|Công khai|200|
|GET|products/{{productId}}|Công khai|200|
|POST|products|Admin|201|
|PATCH|products/{{productId}}|Admin|200|
|DELETE|products/{{productId}}|Admin|204|
|GET|products?keyword=ao&size=S&color=Kem&category=Áo%20thun&minPrice=100000&maxPrice=500000&sortBy=price&sortOrder=asc&page=1&pageSize=10|Công khai|200|
|GET|admin/dashboard|Admin|200|
|POST|auth/forgot-password|Công khai|200|
|POST|auth/reset-password|Công khai|204|
|POST|auth/verify-password|Đã đăng nhập|204|
|POST|auth/change-password|Đã đăng nhập|204|

Xem [request, response và sơ đồ](REQUEST_FLOW.md). Giá dùng số JSON, size S, M, L, XL hoặc XXL. page bắt đầu từ 1, pageSize 1–100. sortBy nhận name, price, createdAt và sortOrder nhận asc, desc. Dùng màu theo dữ liệu tiếng Việt. GET /health nằm ngoài tiền tố.

Import hai file Postman. Chọn QLBH Local và nhập password trong giá trị cục bộ. Cookie Jar cần bật. Đăng nhập trước, sau đó Create để đặt productId cho các lệnh thay đổi. Chỉ xóa bản ghi thử vừa tạo. Register cần email mới. Khi reset, chép mã 8 số trong email mới nhất vào resetToken và nhập newPassword. Không xuất môi trường chứa bí mật.

## Giỏ hàng và mua mô phỏng

Dùng phiên Customer. Server lấy chủ giỏ từ phiên. Mỗi màu và size có một ProductId. Giỏ không giữ chỗ.

| API | Tác dụng |
| --- | --- |
| GET /api/v1/cart?code=SHOP15 | Xem giỏ, kiểm tra mã và báo giá. Bỏ code để mua nguyên giá. |
| POST /api/v1/cart/{id} | Cộng thêm số lượng vào giỏ. Body {"quantity":2} |
| PUT /api/v1/cart/{id} | Đặt lại số lượng. Body {"quantity":1} |
| DELETE /api/v1/cart/{id} | Xóa mặt hàng |
| POST /api/v1/cart/checkout | Gửi {"revision":"giá trị từ GET","code":"SHOP15"}. Nếu mua nguyên giá chỉ gửi revision. Nhận biên nhận gồm PurchaseId, Items, Total, Discount, Payable. |

Shopping.Calculate chỉ hỗ trợ SHOP15. Giỏ trên 500.000 ₫ có thể giảm 15%, tối đa 100.000 ₫. Đúng 500.000 ₫ chưa đủ điều kiện. Mặc định mua nguyên giá. Bấm voucher để áp dụng, bấm lần nữa để bỏ. Nếu giảm số lượng xuống dưới hoặc bằng ngưỡng, báo giá trả Code rỗng và Discount bằng 0. Checkout kiểm tra lại điều kiện và từ chối nếu yêu cầu dùng mã khi chưa đủ điều kiện. Giỏ 600.000 ₫ dùng mã còn 510.000 ₫. Giỏ 1.500.000 ₫ dùng mã còn 1.400.000 ₫.

Mã sai hoặc hết hạn trả 400. Thiếu quyền trả 401/403. Giỏ rỗng, báo giá cũ hoặc thiếu tồn khi chốt trả 409. Khi đó GET lại và xác nhận giá mới. Không tự gửi lại giao dịch sau lỗi mạng, kiểm tra giỏ trước. Trường Stock trong biên nhận là tồn tại lúc tính giá, xem sản phẩm để biết tồn hiện tại.

## Hồ sơ cá nhân

Từ menu tài khoản chọn Hồ sơ → Chỉnh sửa. Hủy bỏ bản nháp. Lưu thay đổi sẽ cập nhật thông tin và tên trên menu. Email đăng nhập và vai trò chỉ đọc.

- GET /api/v1/me trả hồ sơ của phiên hiện tại.
- PUT /api/v1/me nhận {"fullName":"Nguyễn An","phone":"0901234567"}. Tên bắt buộc, tối đa 100 ký tự. Điện thoại tối đa 20 ký tự, cho phép null để xóa. Không gửi phone cũng xóa số cũ.
- API lấy ID từ phiên xác thực. Các trường id, email và role trong yêu cầu không được dùng để cập nhật. Trả 200 và hồ sơ sau khi lưu, 400 nếu dữ liệu không hợp lệ, 401 nếu chưa đăng nhập.

## Đơn hàng đã mua

GET /api/v1/me/orders yêu cầu phiên Customer. Trả về orders và hasMore, mới nhất trước, tối đa 5 đơn. Để xem tiếp, gửi ?before= với ID đơn cuối đã đọc. Server lấy CustomerId từ phiên. Mỗi đơn có mã, thời gian mua, các dòng hàng (tên, màu, cỡ, đơn giá và số lượng), tạm tính, mã giảm, số tiền giảm và phải trả. Giờ hiển thị theo Việt Nam. Chỉ có đơn mua thành công kể từ khi triển khai tính năng.

## Mật khẩu

- Cài đặt gửi currentPassword tới auth/verify-password. Sau khi xác nhận, auth/change-password nhận currentPassword, newPassword và confirmPassword. Server kiểm tra lại mật khẩu cũ, mật khẩu mới phải khác và dài 8–128 ký tự. Không gửi email.
- Quên mật khẩu gửi email tới auth/forgot-password. Nhập mã xác thực 8 số (giữ cả số 0 đầu), email và mật khẩu mới. auth/reset-password nhận email, code và newPassword. Mã mới nhất có hiệu lực 15 phút và chỉ dùng một lần. Mã trong môi trường phát triển đến Mailpit tại http://localhost:8025. Liên kết theo mẫu cũ không dùng được nữa.
- Đổi hoặc đặt lại thành công sẽ thu hồi các phiên của tài khoản. Cần đăng nhập lại.
