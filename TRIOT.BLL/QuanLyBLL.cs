using System.Data;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;
using TRIOT.DAL;
using TRIOT.DTO;

namespace TRIOT.BLL;

static class Check
{
    public static void Phone(string s)
    {
        if (!Regex.IsMatch(s ?? "", @"^0\d{9,10}$"))
            throw new Exception("Số điện thoại phải gồm 10–11 chữ số và bắt đầu bằng 0.");
    }

    public static void Required(string s, string name)
    {
        if (string.IsNullOrWhiteSpace(s)) throw new Exception(name + " không được để trống.");
    }

    public static void Delete(Action a)
    {
        try { a(); }
        catch (SqlException ex) when (ex.Number == 547)
        { throw new Exception("Không thể xóa vì dữ liệu đang được sử dụng ở nơi khác."); }
    }
}

public static class NhanVienBLL
{
    public static DataTable Search(string kw) => NhanVienDAL.Search(kw ?? "");
    public static string NextId() => DbHelper.NextCode("NhanVien", "MaNV", "NV", 3);

    public static void Save(NhanVienDTO n, bool isNew)
    {
        n.HoTen = (n.HoTen ?? "").Trim();
        n.SDT = (n.SDT ?? "").Trim();
        Check.Required(n.HoTen, "Họ tên");
        Check.Phone(n.SDT);
        Check.Required(n.ChucVu, "Chức vụ");
        if (n.Luong < 0) throw new Exception("Lương không được âm.");
        if (isNew) NhanVienDAL.Insert(n); else NhanVienDAL.Update(n);
    }

    public static void Delete(string ma) => Check.Delete(() => NhanVienDAL.Delete(ma));
}

public static class KhachHangBLL
{
    public static DataTable Search(string kw) => KhachHangDAL.Search(kw ?? "");
    public static DataTable Combo(string current = null) => KhachHangDAL.Combo(current);
    public static string NextId() => DbHelper.NextCode("KhachHang", "MaKH", "KH", 3);

    public static void Save(KhachHangDTO k, bool isNew)
    {
        k.HoTen = (k.HoTen ?? "").Trim();
        k.SDT = (k.SDT ?? "").Trim();
        k.Email = string.IsNullOrWhiteSpace(k.Email) ? null : k.Email.Trim();
        Check.Required(k.HoTen, "Họ tên");
        Check.Phone(k.SDT);
        if (k.Email != null && !Regex.IsMatch(k.Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            throw new Exception("Email không hợp lệ.");
        Check.Required(k.HangThanhVien, "Hạng thành viên");
        if (isNew) KhachHangDAL.Insert(k); else KhachHangDAL.Update(k);
    }

    public static void Delete(string ma, string ten = null)
    {
        int n = KhachHangDAL.CountDon(ma);
        if (n > 0)
            throw new Exception($"Không thể xóa khách hàng \"{ten ?? ma}\" vì đã có {n} đơn hàng.\n\n" +
                "Hãy dùng nút \"Ngừng HĐ\" để ẩn khách hàng này khỏi danh sách chọn khi tạo đơn mới (lịch sử đơn hàng vẫn được giữ).");
        Check.Delete(() => KhachHangDAL.Delete(ma));
    }

    public static void SetHoatDong(string ma, bool active) => KhachHangDAL.SetHoatDong(ma, active);
}

public static class HangHoaBLL
{
    public static DataTable Search(string kw) => HangHoaDAL.Search(kw ?? "");
    public static DataTable Combo() => HangHoaDAL.Combo();
    public static string NextId() => DbHelper.NextCode("HangHoa", "MaHang", "HH", 3);

    public static void Save(HangHoaDTO h, bool isNew)
    {
        h.TenHang = (h.TenHang ?? "").Trim();
        Check.Required(h.TenHang, "Tên hàng");
        Check.Required(h.DanhMuc, "Danh mục");
        if (h.DonGia <= 0) throw new Exception("Đơn giá phải lớn hơn 0.");
        if (h.SoLuong < 0) throw new Exception("Số lượng không được âm.");
        if (isNew) HangHoaDAL.Insert(h); else HangHoaDAL.Update(h);
    }

    public static void Delete(string ma, string ten = null)
    {
        int n = HangHoaDAL.CountDon(ma);
        if (n > 0)
            throw new Exception($"Không thể xóa hàng hóa \"{ten ?? ma}\" vì đã nằm trong {n} đơn hàng.\n\n" +
                "Hãy dùng nút \"Ngừng HĐ\" để ẩn hàng hóa này khỏi danh sách chọn khi tạo đơn mới (lịch sử đơn hàng vẫn được giữ).");
        Check.Delete(() => HangHoaDAL.Delete(ma));
    }

    public static void SetHoatDong(string ma, bool active) => HangHoaDAL.SetHoatDong(ma, active);
}

public static class KhoBLL
{
    public static DataTable Search(string kw) => HangHoaDAL.SearchKho(kw ?? "");

    public static void Nhap(string ma, int q)
    {
        if (q <= 0) throw new Exception("Số lượng nhập phải lớn hơn 0.");
        HangHoaDAL.AdjustStock(ma, q, "Nhập");
    }

    public static void Xuat(string ma, int q)
    {
        if (q <= 0) throw new Exception("Số lượng xuất phải lớn hơn 0.");
        HangHoaDAL.AdjustStock(ma, -q, "Xuất");
    }
}

public static class DonHangBLL
{
    public static DataTable Search(string kw) => DonHangDAL.Search(kw ?? "");
    public static DataTable Recent(int n) => DonHangDAL.Recent(n);
    public static DataTable GetChiTiet(string ma) => DonHangDAL.GetChiTiet(ma);
    public static DonHangDTO GetById(string ma) => DonHangDAL.GetById(ma);
    public static string NextId() => DbHelper.NextCode("DonHang", "MaDon", "DH", 5);

    public static void Save(DonHangDTO d, bool isNew)
    {
        Check.Required(d.MaKH, "Khách hàng");
        if (d.ChiTiet == null || d.ChiTiet.Count == 0) throw new Exception("Đơn hàng phải có ít nhất một sản phẩm.");
        if (d.TrangThai == TrangThaiDon.DaHuy) throw new Exception("Dùng chức năng Hủy đơn để hủy.");
        d.TongTien = d.ChiTiet.Sum(c => c.ThanhTien);
        DonHangDAL.Save(d, isNew);
    }

    public static void Huy(string ma)
    {
        var d = DonHangDAL.GetById(ma);
        if (d == null) throw new Exception("Không tìm thấy đơn hàng.");
        if (d.TrangThai == TrangThaiDon.DaHuy) throw new Exception("Đơn hàng đã được hủy trước đó.");
        DonHangDAL.Huy(ma);
    }
}

public static class ThongKeBLL
{
    public static DataRow Tong() => ThongKeDAL.Tong();
    public static DataTable Monthly(int months) => ThongKeDAL.Monthly(months);
}

public static class TaiKhoanBLL
{
    public static DataTable Search(string kw, string trangThai) => TaiKhoanDAL.Search(kw ?? "", trangThai ?? "");
    public static int PendingCount() => TaiKhoanDAL.CountByStatus(TrangThaiTK.ChoDuyet);

    static TaiKhoanDTO Get(string user)
    {
        var t = TaiKhoanDAL.GetByUser(user);
        if (t == null) throw new Exception("Không tìm thấy tài khoản.");
        if (t.VaiTro == Roles.Admin) throw new Exception("Không thể thao tác trên tài khoản quản trị.");
        return t;
    }

    static string Notify(TaiKhoanDTO t, string subject, string body) =>
        MailService.Send(t.Email, subject, body) ?? "Đã gửi email thông báo tới " + t.Email + ".";

    /// <summary>Duyệt tài khoản. Trả về nội dung thông báo kết quả gửi email.</summary>
    public static string Duyet(string user)
    {
        var t = Get(user);
        if (t.TrangThai != TrangThaiTK.ChoDuyet && t.TrangThai != TrangThaiTK.TuChoi)
            throw new Exception("Chỉ duyệt được tài khoản đang chờ duyệt hoặc đã bị từ chối.");
        TaiKhoanDAL.SetTrangThai(user, TrangThaiTK.DaDuyet);
        return Notify(t, "[TRIOT] Tài khoản của bạn đã được duyệt",
            $"Xin chào {t.HoTen},\n\nTài khoản \"{t.TenDangNhap}\" của bạn trên hệ thống TRIOT đã được quản lý duyệt.\n" +
            "Bạn có thể đăng nhập và sử dụng ứng dụng ngay bây giờ.\n\nTrân trọng,\nTRIOT");
    }

    public static string TuChoi(string user)
    {
        var t = Get(user);
        if (t.TrangThai != TrangThaiTK.ChoDuyet) throw new Exception("Chỉ từ chối được tài khoản đang chờ duyệt.");
        TaiKhoanDAL.SetTrangThai(user, TrangThaiTK.TuChoi);
        return Notify(t, "[TRIOT] Yêu cầu đăng ký chưa được chấp nhận",
            $"Xin chào {t.HoTen},\n\nRất tiếc, yêu cầu đăng ký tài khoản \"{t.TenDangNhap}\" trên hệ thống TRIOT chưa được chấp nhận.\n" +
            "Vui lòng liên hệ quản lý cửa hàng để biết thêm chi tiết.\n\nTrân trọng,\nTRIOT");
    }

    /// <summary>Xóa vĩnh viễn tài khoản nhân viên (không xóa được tài khoản quản trị).</summary>
    public static string Xoa(string user)
    {
        Get(user);
        TaiKhoanDAL.Delete(user);
        return $"Đã xóa tài khoản \"{user}\".";
    }

    public static string Khoa(string user)
    {
        var t = Get(user);
        if (t.TrangThai != TrangThaiTK.DaDuyet) throw new Exception("Chỉ khóa được tài khoản đang hoạt động.");
        TaiKhoanDAL.SetTrangThai(user, TrangThaiTK.Khoa);
        return "";
    }

    public static string MoKhoa(string user)
    {
        var t = Get(user);
        if (t.TrangThai != TrangThaiTK.Khoa) throw new Exception("Tài khoản này không bị khóa.");
        TaiKhoanDAL.SetTrangThai(user, TrangThaiTK.DaDuyet);
        return "";
    }
}
