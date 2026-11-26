using System.Data;
using TRIOT.DTO;
using static TRIOT.DAL.DbHelper;

namespace TRIOT.DAL;

public static class KhachHangDAL
{
    public static DataTable Search(string kw) =>
        Query(@"SELECT *, CASE WHEN HoatDong=1 THEN N'Hoạt động' ELSE N'Ngừng hoạt động' END AS TrangThai
                FROM KhachHang WHERE MaKH LIKE @k OR HoTen LIKE @k OR SDT LIKE @k OR Email LIKE @k ORDER BY MaKH",
            P("@k", "%" + kw + "%"));

    /// <summary>Danh sách khách đang hoạt động (kèm khách hiện tại của đơn đang sửa nếu có).</summary>
    public static DataTable Combo(string current = null) =>
        Query(@"SELECT MaKH, MaKH + N' - ' + HoTen + CASE WHEN HoatDong=1 THEN N'' ELSE N' (ngừng hoạt động)' END AS Hien
                FROM KhachHang WHERE HoatDong=1 OR MaKH=@c ORDER BY MaKH", P("@c", current ?? ""));

    public static int CountDon(string ma) =>
        Convert.ToInt32(Scalar("SELECT COUNT(*) FROM DonHang WHERE MaKH=@m", P("@m", ma)));

    public static int SetHoatDong(string ma, bool active) =>
        Execute("UPDATE KhachHang SET HoatDong=@h WHERE MaKH=@m", P("@h", active), P("@m", ma));

    public static int Insert(KhachHangDTO k) =>
        Execute("INSERT INTO KhachHang(MaKH,HoTen,SDT,Email,HangThanhVien) VALUES(@a,@b,@c,@d,@e)",
            P("@a", k.MaKH), P("@b", k.HoTen), P("@c", k.SDT), P("@d", k.Email), P("@e", k.HangThanhVien));

    public static int Update(KhachHangDTO k) =>
        Execute("UPDATE KhachHang SET HoTen=@b,SDT=@c,Email=@d,HangThanhVien=@e WHERE MaKH=@a",
            P("@a", k.MaKH), P("@b", k.HoTen), P("@c", k.SDT), P("@d", k.Email), P("@e", k.HangThanhVien));

    public static int Delete(string ma) => Execute("DELETE FROM KhachHang WHERE MaKH=@a", P("@a", ma));
}
