Câu 1. Nếu khách hàng đặt số lượng lớn hơn tồn kho, thành phần nào chịu trách nhiệm kiểm tra?

Service chịu trách nhiệm kiểm tra . Service lấy thông tin tồn kho thông qua Repository, so sánh với số lượng khách hàng yêu cầu. Nếu số lượng đặt lớn hơn số lượng tồn kho, hệ thống sẽ từ chối đơn hàng và trả về thông báo không đủ hàng.

Câu 2. Controller có thể truy vấn Database trực tiếp không? Nếu có thì tại sao vẫn cần Repository?

có . tuy nhiên việc truy vấn quá nhiều thông qua controller sẽ gây chồng chéo trùng lặp code . truy vấn thông qua repository giúp giảm trùng lặp code và có thể tái sử dụng truy vấn

Câu 3. Nếu muốn bổ sung chương trình giảm giá 10%, nên sửa ở đâu?

sửa ở service . Vì service đảm nhiệm kiểm tra, xử lý và thực hiện yêu cầu . ở đây controller tiếp nhận yêu cầu , service ktra điều kiện áp dụng , tính tiền mà khác hàng cần thanh toán 


Câu 4. Nếu tất cả chức năng vẫn chạy tốt khi viết chung trong Controller, tại sao doanh nghiệp lại cần phân tầng?

đối với dự án bé mọi thứ sẽ ít sảy ra  lỗi .Đối với những dự án lớn có độ phức tập nhiều hơn thì việc viết chung vào controller sẽ khiến đọc code , bảo trì và sửa lỗi trở nên khó khăn

Câu 5. MVC và kiến trúc phân tầng có thể cùng tồn tại trong một dự án không?

Có. MVC tổ chức ứng dụng thành ba thành phần Model, View và Controller, trong khi kiến trúc phân tầng phân chia trách nhiệm xử lý nghiệp vụ và truy cập dữ liệu. Hai kiến trúc có thể kết hợp trong cùng một dự án, trong đó Controller tiếp nhận yêu cầu, Service xử lý nghiệp vụ và Repository truy cập Database.