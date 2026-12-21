# API tại http://localhost:5180/api/v1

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

Xem [request, response và sơ đồ](REQUEST_FLOW.md). Giá dùng số JSON, size S, M, L, XL hoặc XXL. page bắt đầu từ 1, pageSize 1–100. sortBy nhận name, price, createdAt và sortOrder nhận asc, desc. Dùng màu theo dữ liệu tiếng Việt. GET /health nằm ngoài tiền tố.

Import hai file Postman. Chọn QLBH Local và nhập password trong giá trị cục bộ. Cookie Jar cần bật. Đăng nhập trước, sau đó Create để đặt productId cho các lệnh thay đổi. Chỉ xóa bản ghi thử vừa tạo. Register cần email mới. Khi reset, chép phần sau #token= vào resetToken và nhập newPassword. Không xuất môi trường chứa bí mật.
