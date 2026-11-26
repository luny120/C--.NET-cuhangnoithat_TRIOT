namespace TRIOT.DTO;

public static class Roles
{
    public const string Admin = "Quản trị viên";
    public const string NhanVien = "Nhân viên";
}

public static class TrangThaiDon
{
    public const string ChoXuLy = "Chờ xử lý";
    public const string DangXuLy = "Đang xử lý";
    public const string DaGiao = "Đã giao";
    public const string DaHuy = "Đã hủy";
}

public static class TrangThaiHD
{
    public const string Hoat = "Hoạt động";
    public const string Ngung = "Ngừng hoạt động";
}

public static class TrangThaiTK
{
    public const string ChoDuyet = "Chờ duyệt";
    public const string DaDuyet = "Đã duyệt";
    public const string TuChoi = "Từ chối";
    public const string Khoa = "Đã khóa";
}

public class TaiKhoanDTO
{
    public string Email { get; set; }
    public string TrangThai { get; set; }
    public string TenDangNhap { get; set; }
    public string MatKhau { get; set; }
    public string HoTen { get; set; }
    public string VaiTro { get; set; }
}

public class NhanVienDTO
{
    public string MaNV { get; set; }
    public string HoTen { get; set; }
    public string SDT { get; set; }
    public string ChucVu { get; set; }
    public decimal Luong { get; set; }
}

public class KhachHangDTO
{
    public string MaKH { get; set; }
    public string HoTen { get; set; }
    public string SDT { get; set; }
    public string Email { get; set; }
    public string HangThanhVien { get; set; }
}

public class HangHoaDTO
{
    public string MaHang { get; set; }
    public string TenHang { get; set; }
    public string DanhMuc { get; set; }
    public decimal DonGia { get; set; }
    public int SoLuong { get; set; }
    public string HinhAnh { get; set; }
}

public class ChiTietDTO
{
    public string MaHang { get; set; }
    public string TenHang { get; set; }
    public int SoLuong { get; set; }
    public decimal DonGia { get; set; }
    public decimal ThanhTien => SoLuong * DonGia;
}

public class DonHangDTO
{
    public string MaDon { get; set; }
    public string MaKH { get; set; }
    public DateTime NgayLap { get; set; }
    public decimal TongTien { get; set; }
    public string TrangThai { get; set; }
    public List<ChiTietDTO> ChiTiet { get; set; } = new List<ChiTietDTO>();
}
