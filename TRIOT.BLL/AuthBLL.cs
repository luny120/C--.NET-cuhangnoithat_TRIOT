using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using TRIOT.DAL;
using TRIOT.DTO;

namespace TRIOT.BLL;

public static class DatabaseBLL
{
    public static void Init() => DbInitializer.Init();
}

public static class AuthBLL
{
    /// <summary>true: chỉ chấp nhận email @gmail.com. Đặt false để cho phép mọi email.</summary>
    public const bool OnlyGmail = true;

    public static string Hash(string s)
    {
        using var sha = SHA256.Create();
        return Convert.ToHexString(sha.ComputeHash(Encoding.UTF8.GetBytes(s)));
    }

    public static TaiKhoanDTO Login(string user, string pass, string role)
    {
        if (string.IsNullOrWhiteSpace(user)) throw new Exception("Vui lòng nhập tên đăng nhập.");
        if (string.IsNullOrEmpty(pass)) throw new Exception("Vui lòng nhập mật khẩu.");
        if (role != Roles.Admin && role != Roles.NhanVien) throw new Exception("Vui lòng chọn vai trò.");
        var tk = TaiKhoanDAL.Login(user.Trim(), Hash(pass));
        if (tk == null) throw new Exception("Tên đăng nhập hoặc mật khẩu không đúng.");
        if (tk.VaiTro != role) throw new Exception($"Tài khoản này không thuộc vai trò \"{role}\".");
        switch (tk.TrangThai)
        {
            case TrangThaiTK.ChoDuyet:
                throw new Exception("Tài khoản của bạn đang chờ quản lý duyệt.\nVui lòng quay lại sau hoặc liên hệ quản lý.");
            case TrangThaiTK.TuChoi:
                throw new Exception("Yêu cầu đăng ký của bạn đã bị từ chối.\nVui lòng liên hệ quản lý.");
            case TrangThaiTK.Khoa:
                throw new Exception("Tài khoản của bạn đã bị khóa.\nVui lòng liên hệ quản lý.");
        }
        return tk;
    }

    /// <summary>Đăng ký tài khoản nhân viên. Tài khoản ở trạng thái "Chờ duyệt" cho đến khi quản lý duyệt.</summary>
    public static void Register(string hoTen, string user, string email, string pass, string confirm)
    {
        hoTen = (hoTen ?? "").Trim();
        user = (user ?? "").Trim();
        email = (email ?? "").Trim().ToLowerInvariant();
        if (hoTen.Length == 0) throw new Exception("Họ và tên không được để trống.");
        if (!Regex.IsMatch(user, @"^[a-zA-Z0-9_]{4,30}$"))
            throw new Exception("Tên đăng nhập gồm 4–30 ký tự chữ, số hoặc dấu gạch dưới.");
        if (!Regex.IsMatch(email, @"^[a-z0-9._%+\-]+@[a-z0-9.\-]+\.[a-z]{2,}$"))
            throw new Exception("Email không hợp lệ.");
        if (OnlyGmail && !email.EndsWith("@gmail.com"))
            throw new Exception("Vui lòng dùng địa chỉ Gmail (đuôi @gmail.com).");
        if (string.IsNullOrEmpty(pass) || pass.Length < 6) throw new Exception("Mật khẩu phải có ít nhất 6 ký tự.");
        if (pass != confirm) throw new Exception("Mật khẩu xác nhận không khớp.");
        if (TaiKhoanDAL.Exists(user)) throw new Exception("Tên đăng nhập đã tồn tại.");
        if (TaiKhoanDAL.EmailExists(email)) throw new Exception("Email này đã được dùng để đăng ký.");
        TaiKhoanDAL.Insert(new TaiKhoanDTO
        {
            TenDangNhap = user, MatKhau = Hash(pass), HoTen = hoTen, Email = email,
            VaiTro = Roles.NhanVien, TrangThai = TrangThaiTK.ChoDuyet
        });
    }
}
