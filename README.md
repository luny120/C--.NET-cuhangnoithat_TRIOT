# TRIOT - Quản lý cửa hàng đồ nội thất (WinForms, C#, .NET 8)

## Yêu cầu
- Visual Studio 2022 (workload ".NET desktop development") + SQL Server LocalDB (đi kèm VS)
- Mở `TRIOT.sln` -> đặt `TRIOT.GUI` làm Startup Project -> F5 (VS tự restore NuGet Microsoft.Data.SqlClient)
- Nếu dùng SQL Server khác: sửa `ServerConn` trong `TRIOT.DAL/DbHelper.cs`
- Lần chạy đầu app tự tạo database `TriotDB`, bảng và dữ liệu mẫu.

## Tài khoản mẫu
| Tài khoản | Mật khẩu | Vai trò |
|---|---|---|
| admin | admin123 | Quản trị viên |
| nhanvien | 123456 | Nhân viên |

## Cấu trúc
TRIOT.DTO (thực thể) -> TRIOT.DAL (truy cập SQL) -> TRIOT.BLL (nghiệp vụ, kiểm tra dữ liệu) -> TRIOT.GUI (giao diện)

## Phân quyền
- Quản trị viên: toàn bộ chức năng.
- Nhân viên: Tổng quan (không có doanh thu), Khách hàng và Hàng hóa (không xóa), Đơn hàng, Kho hàng.
  Không thấy menu Nhân viên và Doanh thu.

## Duyệt tài khoản nhân viên
- Nhân viên đăng ký bằng Gmail -> trạng thái "Chờ duyệt", chưa đăng nhập được.
- Quản trị viên vào menu "Tài khoản" để Duyệt / Từ chối / Khóa / Mở khóa. Số tài khoản chờ duyệt hiện cạnh menu.
- Email thông báo (tùy chọn): điền Account + AppPassword trong `TRIOT.BLL/MailService.cs` (MailConfig).
