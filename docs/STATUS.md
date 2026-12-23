# Nhật ký nghiệm thu

Giai đoạn 12 · đã chạy kiểm thử tích hợp và ghi tài liệu.

|Giai đoạn|Trạng thái và bằng chứng|
|---|---|
|1|REAL_PASS .NET 10.0.405, QLBH.sln, 6 project, Git local, /health 200. Docker daemon BLOCKED, dùng Mailpit Windows.|
|2|REAL_PASS Shop, Initial migration trên DUCTHANH, QLBH_DB, schema.sql. 4 PK, 2 FK, 1 UNIQUE, 5 CHECK ngoài bảng EF.|
|3|REAL_PASS Demo.Seed và verify.sql hai lần đều 20 Users, 20 Products, 20 UserSessions, 20 PasswordResetTokens. 2 Admin, 18 Customer, 3 hết hàng. Không có token mẫu hoạt động.|
|4–5|REAL_PASS Accounts, Tokens, AuthController, Program.cs. Auth và Inventory qua kiểm tra JWT, rotation, cookie cũ, logout, 401 và 403.|
|6–7|REAL_PASS Products, ProductsController, Store. Inventory và Browser qua CRUD, lọc và phân trang trong bộ kiểm thử.|
|8|REAL_PASS SMTP Mailpit, Recovery và Browser qua luồng đặt lại.|
|9–10|REAL_PASS Client/App, Pages, Services, wwwroot. Edge chạy luồng chính và đối chiếu SQL trong database riêng.|
|11|REAL_PASS build 0 lỗi 0 cảnh báo. dotnet test --no-build 5/5 trong 41 giây. /products, /health, /api/v1/products, /swagger/index.html và /swagger/v1/swagger.json đều 200. SQL sau test vẫn 80 dòng.|
|12|Đã viết README, Database/README, tài liệu docs, ERD, sơ đồ tuần tự và Postman. NOT_RUN thao tác trực tiếp trong Postman, SSMS và Docker Compose.|

Đã khắc phục lỗi quyền truy cập SDK và SQL trong sandbox, nguồn NuGet thiếu, cảnh báo phụ thuộc, lỗi Razor nhận nhầm biến page và bài test phụ thuộc thứ tự sản phẩm cùng giờ tạo. Lần chạy Edge sau kiểm tra tổng số trước khi lọc đích danh. Sử dụng HTTP localhost, Windows Authentication và User Secrets cho Development. Ảnh minh họa SVG theo nhóm áo/quần và màu. Bước tiếp theo nếu triển khai ngoài máy là cấu hình TLS, SMTP và kiểm thử tải.

22/12/2026 · REAL_PASS thay SVG của 20 sản phẩm mẫu bằng 4 JPEG trong wwwroot/wear, cập nhật seed.sql và app.css. SQL và API xác nhận 5 sản phẩm mỗi ảnh, cả 4 URL trả image/jpeg.

22/12/2026 · Đã thêm thao tác quản lý sản phẩm ngay trên Bộ sưu tập cho Admin và mở rộng kiểm tra phân quyền trong Flows và Browser.
REAL_PASS · Build 0 lỗi, 0 cảnh báo. 5/5 xUnit (39 giây) trên SQL Server riêng. Khách nhận 401 và Customer nhận 403 khi ghi sản phẩm. Admin thêm, sửa và xóa qua Edge từ Bộ sưu tập. /health kết nối SQL, danh mục Development có 20 sản phẩm.

22/12/2026 · REAL_PASS Browser và Inventory (2/2, 19 giây). Edge kiểm tra chuyển hướng Admin, số liệu dashboard, tải lại, phân trang kho, hủy thêm, CRUD, hồ sơ, đăng xuất và chặn truy cập lại trên SQL Server riêng. QLBH_DB chỉ đọc, admin1 đang hoạt động, 20 sản phẩm (17 còn, 3 hết), 15 danh mục.

## Quản lý người dùng · 22/12/2026
- API và dữ liệu · AdminUsersController, UserManagement, IStore, Store, AccountRow, Program. Dùng bảng hiện có, không cần migration. Xóa vĩnh viễn theo FK cascade. Giao dịch kiểm tra lại phiên quản trị và chặn tự thao tác.
- Client · App, Users, Api, app.css. Bảng tài khoản, tìm kiếm, xác nhận, kiểm tra phiên 10 giây. API.md và Postman đã bổ sung 5 endpoint. JSON đọc thành công, Postman trực tiếp NOT_RUN.
- REAL_PASS · Release build 0 lỗi 0 cảnh báo sau khi chạy MSBuild mới với --disable-build-servers -m:1 để khắc phục MSB4216. 6/6 xUnit trong 41 giây. ManageAccounts kiểm tra phân quyền, tự thao tác, hai phiên, token cũ và xóa liên quan. Browser kiểm tra hai phiên Edge, buộc đăng xuất, khóa, mở khóa và xóa trên SQL Server riêng.
- REAL_PASS · localhost:5180 chạy bản Release, health kết nối SQL, Swagger có 5 đường dẫn, khách gọi danh sách nhận 401. QLBH_DB đếm được 21 tài khoản, không ghi thử lên dữ liệu này.


22/12/2026 · REAL_PASS lịch sử phiên. Users.razor hiển thị email đăng nhập, lịch sử UTC+7 và xác nhận thu hồi riêng. AdminUsersController, UserManagement và SessionRow không trả token hay mã băm. Build Debug sạch, 7/7 xUnit qua trên SQL Server riêng, gồm Edge và RevokeOneSession xác nhận phiên thứ hai vẫn dùng được. localhost:5180 kết nối SQL, Swagger có hai route mới, khách xem lịch sử nhận 401. Postman đã cập nhật JSON, chưa chạy trực tiếp.

22/12/2026 · REAL_PASS chỉ được xóa Customer. Users.razor ẩn nút Xóa cho Admin, UserManagement từ chối xóa Admin khác (403), tự xóa (409). Release 0 lỗi, 0 cảnh báo. 7/7 xUnit qua gồm Edge và SQL Server riêng. Đã khởi động lại localhost:5180.

22/12/2026 · Users.razor đổi nhãn thành Đăng xuất, giữ nguyên thao tác trên mọi thiết bị. Build và health check thành công.

22/12/2026 · REAL_PASS Admin chỉ xem Admin khác. UserManagement chặn 5 thao tác với HTTP 403, Users.razor ẩn các nút kể cả thu hồi từng phiên. Release build sạch, 8/8 xUnit qua trên SQL Server riêng gồm Edge và OtherAdminIsReadOnly. Đã khởi động lại localhost:5180.

22/12/2026 · REAL_PASS Admin khác chỉ hiện email, không có liên kết hoặc thao tác. AccountRow và UserManagement lọc đầu ra, AdminUsersController dùng sub đã xác thực. Lịch sử chéo trả 403 ở cả hai chiều. Debug build sạch, 8/8 xUnit gồm Edge và SQL Server riêng. Đã khởi động lại localhost:5180.

## 22/12/2026 · Quản lý kho
- StockHistory thêm StockMovements, giữ lịch sử khi xóa sản phẩm. Shop kiểm tra cạnh tranh trên Stock. Cập nhật Database/schema.sql, verify.sql và tài liệu.
- Products, StockController, Stock.razor, Inventory và App hỗ trợ nhập xuất, lý do, lọc tồn và xem lịch sử theo trang. Chọn ngưỡng sắp hết 1–5. Không ghi hồi tố.
- REAL_PASS Release 0 lỗi 0 cảnh báo. 9/9 xUnit trong 75 giây, gồm SQL Server riêng và Edge. API từ chối xuất quá tồn, số tồn cũ và yêu cầu từ Customer.
- REAL_PASS migration trên QLBH_DB. 20 sản phẩm, 338 chiếc, 2 mẫu sắp hết, lịch sử 0. localhost:5180 health OK, lọc low trả 2, khách xem lịch sử 401. Postman đã kiểm tra JSON, chưa chạy thủ công.

## 23/12/2026 — Bài tập QLBH.Simple
- Khảo sát xong. Tách MVC .NET 10 và SQL Server riêng để giữ nguyên hệ thống hiện có.
- Đã viết Entity, Model, DTO, Service và Repository. Trừ kho có điều kiện và kiểm tra rowversion khi sửa, xóa.
- Đã nối HomeController và giao diện Razor cho CRUD, lọc và mua.
- Build QLBH.Simple Debug 0 lỗi, 0 cảnh báo. Test-Shop.ps1 PASS trên DB SQL Server riêng đã dọn. Đã thử CRUD, lọc, giá và tồn sai, lượng mua sai, dưới và đúng ngưỡng giảm, tổng tiền giả, sửa phiên bản cũ. Chưa chạy tải đồng thời hoặc kiểm tra giao diện bằng trình duyệt. Hướng dẫn và 6 câu trả lời trong QLBH.Simple/README.md.
- Tổ chức lại QLBH.Simple theo namespace từng thư mục, tách ShopDbContext, DTO, Model, chuyển giao diện sang Products và script sang Tests.
- Cập nhật cây thư mục trong README và cấu hình VS Code. Build 0 lỗi/cảnh báo, Tests/Test-Shop.ps1 PASS trên DB riêng sau đổi route. Đã đọc JSON, chưa chạy F5.
- Rà soát chức năng. Phát hiện form thiếu tồn kho có thể bị hiểu là 0, cần chặn ở server và bổ sung kiểm thử biên.
- Đã chặn thiếu tồn, tách thông báo thêm/sửa, bổ sung tên và số lượng trên kết quả mua, chú thích nghiệp vụ và mở rộng test.
- Build 0 lỗi 0 cảnh báo. Test-Shop.ps1 PASS trên SQL Server riêng đã dọn. Kiểm tra 499.999, 500.000, 600.000 đồng, tồn sau mua, dữ liệu thiếu, lọc sai và phiên bản cũ. Đã ghi chú tại QLBH.Simple/CHUC_NANG.md.
- Khảo sát luồng mua dự án gốc. Dùng Customer từ phiên đã xác thực, Shop, IStore và StockMovements hiện có. Giỏ chưa giữ hàng.
- Đã thêm migration Shopping, API giỏ, báo giá, chốt COD và xem đơn theo vai trò. Chưa áp dụng vào DB chính.
- Theo xác nhận, bỏ hoàn toàn Orders, COD và API xem đơn trước khi triển khai. Migration Shopping chỉ thêm CartItems. Mua mô phỏng, không cộng dồn giảm giá.
- Đã tích hợp /cart, chỉnh số lượng, áp/bỏ mã và biên nhận. Thêm Coupons, SHOP15 và test hết hạn. Lần đầu 9/10, đã sửa test đọc tồn cũ sau checkout. Edge qua.
- Build Release thành công không lỗi/cảnh báo. 10/10 kiểm thử trên DB riêng gồm Edge, 2 yêu cầu đồng thời (200/409), đổi giá, thiếu hàng, cô lập tài khoản và mã hết hạn. Đã cập nhật schema.sql, verify.sql và tài liệu.
- Đã triển khai Shopping và Coupons trên QLBH_DB theo xác nhận. Trước và sau đều 20 sản phẩm, 338 tồn, 0 biến động. CartItems rỗng, SHOP15 có hiệu lực. Khởi động Release cổng 5180, health OK, /cart 200, Swagger có checkout, GET giỏ ẩn danh 401. Không mua thử trên DB chính.
- Cập nhật dự án gốc theo yêu cầu mới > 500.000 ₫. Ghi chú tại bộ sưu tập, chi tiết và giỏ. Dùng chung ngưỡng với server, hiển thị thiếu bao nhiêu đồng hoặc ưu đãi tốt hơn.
- Debug 0 lỗi/cảnh báo, ShoppingCart và Browser 2/2 PASS trên DB riêng, gồm giỏ 400.000, 500.000, 600.000 và chuyển trạng thái ưu đãi trên Edge. Đã chạy lại cổng 5180, health OK, /cart 200.
- Kiểm tra Shopping.Calculate. SHOP15 không có ngưỡng tối thiểu, giảm 15% tối đa 100.000 ₫. Thiết kế lại để khách chủ động chọn ưu đãi.
- Đã đổi báo giá mặc định thành không giảm, thêm tùy chọn 10%, thẻ SHOP15 theo dữ liệu server và ô mã khác. Xác nhận mua kiểm tra lại ưu đãi.
- Release 0 lỗi/cảnh báo. ShoppingCart và Browser 2/2 PASS trên DB riêng, gồm nguyên giá, 10%, SHOP15, đổi lựa chọn, mã hết hạn. Đọc QLBH_DB xác nhận SHOP15 đang bật, không hạn. Đã chạy Release cổng 5180, health OK, /cart 200.
- Tập trung các liên kết quay lại của giỏ, chi tiết, kho, form quản trị và tài khoản vào BackLink ngay dưới logo.
- Đã thay SectionOutlet bằng BackLink theo đường dẫn sau khi Edge phát hiện mất liên kết. Build Debug sạch, Flows.Browser PASS trên DB riêng, xác nhận liên kết đầu trang giỏ thẳng logo ở 390px và 1600px. Đã chạy lại ứng dụng 5180, health OK.
- Giỏ dự án gốc chỉ giữ SHOP15, bật/tắt trên một thẻ. Server giới hạn trên 500.000 ₫, bỏ nhánh giảm 10% và mã khác.
- SHOP15 duy nhất. Release 0 lỗi/cảnh báo. ShoppingCart và Browser 2/2 PASS trên DB riêng, gồm bấm bật/tắt, hạ số lượng, đúng ngưỡng, giới hạn 100.000 ₫ và mua nguyên giá. Cập nhật README, API.md. Đã chạy lại 5180, health OK.
- Gỡ thông báo SHOP15 khỏi bộ sưu tập và chi tiết sản phẩm, giữ voucher trong giỏ.
- Build Debug sạch, chạy lại 5180. Edge PASS trên DB riêng, xác nhận không có SHOP15 ở danh sách và chi tiết, bật/tắt được trong giỏ.
- Khảo sát #445. Thay .offers trong Cart.razor, Blazor WASM dùng app.css không có token theme. Giữ SHOP15 và checkout hiện tại.
- Đã đưa coupon #445 vào Cart với CSS .u445, module JS riêng, giữ dữ liệu và xử lý SHOP15 trên server. Bổ sung kiểm thử hai theme, bàn phím và reduced motion.
- Debug bị khóa bởi API đang chạy. Release 0 lỗi/cảnh báo. ShoppingCart và Browser PASS trên SQL Server riêng. Edge sáng 1280px, tối 360px giảm chuyển động, nhập sai, Enter, Space, dấu áp dụng, số tiền cuối, bật/tắt và mua. Chạy lại Release cổng 5180, health OK.
- Khảo sát menu #408. Thay liên kết tên trong header App.razor, giữ hồ sơ, phiên và đăng xuất của cả hai vai trò.
- Đã lắp AccountMenu #408, Cài đặt gửi yêu cầu đặt lại mật khẩu, Trợ giúp theo vai trò. Thêm kiểm tra mở/đóng, điều hướng và theme.
- #408 Debug 0 lỗi/cảnh báo. Browser PASS trên DB riêng, Edge sáng 1280px, tối 360px giảm chuyển động, Esc, mũi tên, Home/End, click ngoài, hồ sơ, cài đặt, trợ giúp và đăng xuất. Chưa gửi yêu cầu đặt lại từ trang Cài đặt mới. Đã chạy lại 5180, health OK, CSS/JS 200.
- Khảo sát #447. Blazor WASM chưa có công tắc chung. Menu và voucher đã nhận html[data-theme]. Chọn vị trí cạnh logo trong header.
- #447 tích hợp cạnh logo, giữ SVG và chuyển động. Menu, voucher và vùng ứng dụng dùng chung lựa chọn. Theo hệ thống đến khi người dùng tự chọn, lưu trong localStorage.
- #447 Release 0 lỗi/cảnh báo. Flows.Browser PASS trên Edge và SQL Server riêng. Đã kiểm tra sáng/tối, Space, Enter, chuột, 360/1280px, giảm chuyển động và tải lại giữ lựa chọn. Đã khởi động lại cổng 5180, health OK, CSS/JS 200.
- Khảo sát #221. Form mua tại Inventory.razor dùng API cart/{id}. Ghép cỡ theo tên, danh mục, màu và giữ ID thật.
- Đã lắp BuyBar #221, kích cỡ từ kho, xác nhận thêm hàng trước hiệu ứng, giữ trang sản phẩm. Bổ sung test cuộn, phím và theme.
- #221 đã sửa ngoặc thừa sau lần test đầu. Build Debug 0 lỗi/cảnh báo, Edge Browser PASS DB riêng, sáng 1280, tối 360 giảm chuyển động, cuộn, focus, Enter, Esc, Space, thêm giỏ và mua. Chưa thử nhiều cỡ trong cùng mẫu. 5180 health OK và CSS/JS 200.
- Tách liên kết quay lại thành khối riêng, đổi phiên bản app.css và kiểm tra khoảng cách với nhãn giỏ tại 390/1600px.
- Release sạch. Edge PASS trên DB riêng, liên kết dưới logo và nhãn giỏ cách ít nhất 12px ở 390/1600px. Cổng 5180 đã trả bản CSS mới.
- Thu nhỏ công tắc sáng/tối còn 40% (khoảng 70 × 30 px), khoảng cách logo 12px.
- Hồ sơ cá nhân. Tách /profile khỏi form đăng nhập, PUT /api/v1/me chỉ cho phép sửa tên và điện thoại của phiên hiện tại, đồng bộ menu. Không thay mốc thu hồi phiên.
- Đã tạo MyProfile với xem/sửa/lưu/hủy, phản hồi lỗi, lối vào cài đặt mật khẩu và trợ giúp, bố cục mobile và tối. Thêm test API và Edge.
- Hồ sơ Debug 0 lỗi/cảnh báo, ProfileUpdate và Browser 2/2 PASS trên DB riêng. Đã sửa selector kiểm tra email admin. Cổng 5180 đã cập nhật, health OK, /profile và profile.css 200, Swagger GET/PUT me.
- Hồ sơ mua hàng. Lịch sử kho cũ thiếu người mua và giá, không hồi tố. Thêm Purchases, PurchaseLines lưu thông tin tại thời điểm mua.
- Đã lưu đơn cùng giao dịch checkout, tạo GET me/orders và phần lịch sử mở rộng từng đơn, 5 đơn mỗi lần. Cập nhật kiểm thử.
- 10/11 lần đầu. Edge phát hiện dấu phân tách tiền sai do môi trường trình duyệt. Dùng chung PriceFormat để khớp giá giỏ, voucher và lịch sử.
- Release 0 lỗi/cảnh báo. 11/11 PASS trên DB riêng, gồm API, Edge, đơn mua đồng thời, lịch sử riêng từng tài khoản và giá gốc. Đã cập nhật schema và triển khai PurchaseHistory vào QLBH_DB. 20 sản phẩm, tồn 338 không đổi, 0 đơn, 0 dòng hàng. 5180 health OK, me/orders ẩn danh trả 401.
- Khảo sát cài đặt mật khẩu. Tách xác nhận mật khẩu hiện tại khỏi quên mật khẩu qua email, giữ thu hồi phiên khi đổi.
- Backend kiểm tra mật khẩu cũ ở cả bước xác nhận và lưu, thu hồi phiên. Quên mật khẩu dùng mã email 8 số, 15 phút, ràng buộc theo tài khoản và giới hạn yêu cầu.
- Cài đặt có hai bước xác nhận và nhập lại mật khẩu mới. Quên mật khẩu dùng mã qua Mailpit. Đã sửa test Edge và khôi phục.
- Đã sửa lỗi thuộc tính Compare, chuyển kiểm thử sang Debug do tiến trình Release khóa tệp. Build sạch, 12/12 PASS DB riêng gồm Edge và Mailpit. Cập nhật Postman, README, API. Cổng 5180 đã chạy Debug, health OK, settings 200, Swagger có 4 API mật khẩu.
- Rà soát đổi mật khẩu. Bước 2 bỏ liên kết quên và nút nhập lại, Hủy xóa bản nháp và về hồ sơ. Kiểm thử mở lại xác nhận từ đầu.
- Build Release 0 lỗi/cảnh báo. Browser, ChangePassword và Recovery 3/3 PASS trên DB riêng. Khởi động lại 5180, health OK và /settings 200.
- Đã gộp nội dung README.md và AGENTS.md ở gốc vào docs/GHI_CHU_DU_AN.md, đối chiếu nội dung và kiểm tra các liên kết nội bộ.
- Đã xóa đúng hai file gốc theo yêu cầu, giữ các README trong thư mục con.
- Đã tạo repo GitHub riêng tư thanhnd1912005-design/QLBH-Store cho nhánh main. Đã kiểm tra tệp đưa vào Git, không có giá trị DemoPassword và JwtKey cục bộ. Giữ nguyên origin của QLBH.
