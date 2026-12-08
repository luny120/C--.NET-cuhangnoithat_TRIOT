# TRIOT - Phần mềm quản lý cửa hàng đồ nội thất
 
Ứng dụng desktop (Windows Forms, C#, .NET 8) kết hợp Microsoft SQL Server.
 
## Sinh viên thực hiện
 
| STT | Họ và tên | MSV |
|---|---|---|
| 1 | Trần Thế Hào | 24810320120 |
| 2 | Trần Thị Kim Liên | 24810320108 |
| 3 | Trần Hoài Nam | 24810320642 |
 
## 1. Tổng quan đề tài
 
**TRIOT** là phần mềm quản lý dành cho cửa hàng kinh doanh đồ nội thất vừa và nhỏ. Đề tài ra đời nhằm thay thế cách quản lý thủ công bằng sổ sách và bảng tính Excel, vốn dễ sai sót, khó tra cứu và khó tổng hợp số liệu khi lượng khách hàng, sản phẩm và đơn hàng tăng lên.
 
Phần mềm tập trung dữ liệu về một nơi và hỗ trợ trọn vẹn quy trình bán hàng của cửa hàng: quản lý nhân viên, khách hàng, hàng hóa, lập đơn hàng, theo dõi tồn kho (nhập, xuất) và thống kê doanh thu. Hệ thống có phân quyền theo vai trò **Quản trị viên** (người quản lý cửa hàng) và **Nhân viên**, đồng thời có quy trình **duyệt tài khoản**: nhân viên đăng ký bằng Gmail và chỉ sử dụng được phần mềm sau khi quản lý phê duyệt.
 
**Mục tiêu**
- Quản lý tập trung thông tin nhân viên, khách hàng, sản phẩm, đơn hàng và kho.
- Giữ dữ liệu luôn nhất quán: tạo đơn tự trừ kho, hủy hoặc sửa đơn tự hoàn kho (xử lý bằng giao dịch).
- Bảo toàn lịch sử bán hàng: khách hàng và sản phẩm đã phát sinh đơn không bị xóa mà chuyển sang trạng thái *Ngừng hoạt động*.
- Cung cấp số liệu trực quan (biểu đồ, báo cáo doanh thu) để người quản lý nắm tình hình kinh doanh.
- Kiểm soát truy cập chặt chẽ bằng phân quyền và duyệt tài khoản.
**Đối tượng sử dụng:** chủ cửa hàng / quản lý (Quản trị viên) và nhân viên bán hàng.
 
## 2. Chức năng chính
 
| Phân hệ | Mô tả |
|---|---|
| Đăng nhập | Đăng nhập theo vai trò, mật khẩu mã hóa SHA-256, chặn tài khoản chưa duyệt / bị từ chối / bị khóa |
| Đăng ký | Nhân viên đăng ký bằng Gmail, kiểm tra dữ liệu nhập, tài khoản ở trạng thái "Chờ duyệt" |
| Tổng quan | Thẻ thống kê (khách hàng, sản phẩm, đơn hàng, doanh thu), biểu đồ doanh thu 6 tháng, đơn hàng gần nhất |
| Nhân viên | Xem, thêm, sửa, xóa, tìm kiếm |
| Khách hàng | Thêm, sửa, tìm kiếm, phân hạng thành viên (Thường, Bạc, Vàng, Kim cương), ngừng hoạt động / kích hoạt, xóa (khi chưa có đơn) |
| Hàng hóa | Thông tin sản phẩm (mã, tên, danh mục, đơn giá, số lượng, hình ảnh), ngừng hoạt động / kích hoạt, xóa (khi chưa có đơn) |
| Đơn hàng | Tạo / sửa đơn nhiều sản phẩm, tự tính tổng tiền, trạng thái (Chờ xử lý, Đang xử lý, Đã giao, Đã hủy), xem chi tiết, hủy đơn hoàn kho |
| Kho hàng | Theo dõi tồn kho (Còn hàng / Sắp hết hàng / Hết hàng), nhập kho, xuất kho, ghi lịch sử |
| Doanh thu | Thống kê theo tháng này / 3 / 6 / 12 tháng (tính trên đơn đã giao), biểu đồ cột, bảng thống kê, xuất CSV |
| Tài khoản | Quản trị viên duyệt, từ chối, khóa / mở khóa, xóa tài khoản nhân viên; hiện số tài khoản đang chờ duyệt |
 
## 3. Phân quyền
 
- **Quản trị viên:** toàn bộ chức năng.
- **Nhân viên:** Tổng quan (không thấy doanh thu), Khách hàng và Hàng hóa (xem, thêm, sửa; không xóa hay ngừng hoạt động), Đơn hàng, Kho hàng. Không thấy các menu Nhân viên, Doanh thu và Tài khoản.
## 4. Công nghệ và kiến trúc
 
- Ngôn ngữ / nền tảng: C#, .NET 8, Windows Forms
- Cơ sở dữ liệu: Microsoft SQL Server (LocalDB), truy xuất bằng ADO.NET (Microsoft.Data.SqlClient)
- Mô hình phân lớp:
```
TRIOT.sln
├── TRIOT.DTO   Đối tượng dữ liệu (thực thể)
├── TRIOT.DAL   Truy cập cơ sở dữ liệu (câu lệnh SQL, tự khởi tạo database)
├── TRIOT.BLL   Xử lý nghiệp vụ, kiểm tra dữ liệu, gửi email thông báo
└── TRIOT.GUI   Giao diện người dùng (Windows Forms)
```
 
Luồng gọi: GUI -> BLL -> DAL -> SQL Server.
 
**Các bảng dữ liệu:** `TaiKhoan`, `NhanVien`, `KhachHang`, `HangHoa`, `DonHang`, `ChiTietDonHang`, `LichSuKho`.
 
## 5. Hướng dẫn cài đặt và chạy
 
**Yêu cầu:** Visual Studio 2022 (workload ".NET desktop development") và SQL Server LocalDB (đi kèm Visual Studio).
 
1. Mở `TRIOT.sln` bằng Visual Studio.
2. Chuột phải project **TRIOT.GUI** -> **Set as Startup Project**.
3. Nhấn **F5** (Visual Studio tự tải gói NuGet `Microsoft.Data.SqlClient`).
4. Lần chạy đầu, ứng dụng tự tạo database `TriotDB`, các bảng và dữ liệu mẫu. Không cần chạy file `.sql`.
Nếu dùng SQL Server khác LocalDB, sửa `ServerConn` trong `TRIOT.DAL/DbHelper.cs`, ví dụ `Server=.\SQLEXPRESS;Integrated Security=True;TrustServerCertificate=True;`.
 
File `TRIOT_Database.sql` (nếu kèm theo) chỉ dùng để tham khảo cấu trúc bảng hoặc chạy thủ công khi cần.
 
## 6. Tài khoản mẫu
 
| Tài khoản | Mật khẩu | Vai trò |
|---|---|---|
| admin | admin123 | Quản trị viên |
| nhanvien | 123456 | Nhân viên |
 
## 7. Duyệt tài khoản và email thông báo
 
1. Nhân viên chọn **Đăng ký** ở màn hình đăng nhập, nhập Gmail -> tài khoản ở trạng thái "Chờ duyệt", chưa đăng nhập được.
2. Quản trị viên vào menu **Tài khoản** để **Duyệt / Từ chối / Khóa / Mở khóa / Xóa**.
3. Khi duyệt hoặc từ chối, hệ thống gửi email thông báo tới Gmail đã đăng ký (tùy chọn). Để bật, điền `Account` và `AppPassword` (mật khẩu ứng dụng Gmail 16 ký tự) trong `MailConfig` tại `TRIOT.BLL/MailService.cs`. Nếu để trống, việc duyệt vẫn hoạt động nhưng không gửi email.
## 8. Hạn chế và hướng phát triển
 
- Giao diện chưa thích ứng hoàn toàn với mọi độ phân giải (cửa sổ có kích thước tối thiểu).
- Báo cáo còn cơ bản (chưa có lợi nhuận, sản phẩm bán chạy); chưa in hóa đơn / phiếu kho.
- Chưa có đổi / quên mật khẩu, chưa xác thực Gmail bằng OTP; chưa tích hợp sao lưu - phục hồi dữ liệu trên giao diện.
- Hướng phát triển: in hóa đơn, mã vạch / QR, báo cáo nâng cao, quản lý nhà cung cấp và chấm công, sao lưu tự động, website / ứng dụng di động.
