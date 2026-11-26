using System.Data;
using Microsoft.Data.SqlClient;
using TRIOT.DTO;
using static TRIOT.DAL.DbHelper;

namespace TRIOT.DAL;

public static class HangHoaDAL
{
    public static DataTable Search(string kw) =>
        Query("SELECT *, CASE WHEN HoatDong=1 THEN N'Hoạt động' ELSE N'Ngừng hoạt động' END AS TrangThai FROM HangHoa WHERE MaHang LIKE @k OR TenHang LIKE @k OR DanhMuc LIKE @k ORDER BY MaHang", P("@k", "%" + kw + "%"));

    public static DataTable Combo() =>
        Query("SELECT MaHang, TenHang, DonGia, SoLuong, MaHang + N' - ' + TenHang + N'  (tồn ' + CAST(SoLuong AS NVARCHAR(10)) + N')' AS Hien FROM HangHoa WHERE HoatDong=1 ORDER BY MaHang");

    public static DataTable SearchKho(string kw) =>
        Query(@"SELECT MaHang, TenHang, SoLuong,
                  CASE WHEN SoLuong<=0 THEN N'Hết hàng' WHEN SoLuong<=5 THEN N'Sắp hết hàng' ELSE N'Còn hàng' END AS TrangThai
                FROM HangHoa WHERE MaHang LIKE @k OR TenHang LIKE @k ORDER BY MaHang", P("@k", "%" + kw + "%"));

    public static int Insert(HangHoaDTO h) =>
        Execute("INSERT INTO HangHoa(MaHang,TenHang,DanhMuc,DonGia,SoLuong,HinhAnh) VALUES(@a,@b,@c,@d,@e,@f)",
            P("@a", h.MaHang), P("@b", h.TenHang), P("@c", h.DanhMuc), P("@d", h.DonGia), P("@e", h.SoLuong), P("@f", h.HinhAnh));

    public static int Update(HangHoaDTO h) =>
        Execute("UPDATE HangHoa SET TenHang=@b,DanhMuc=@c,DonGia=@d,SoLuong=@e,HinhAnh=@f WHERE MaHang=@a",
            P("@a", h.MaHang), P("@b", h.TenHang), P("@c", h.DanhMuc), P("@d", h.DonGia), P("@e", h.SoLuong), P("@f", h.HinhAnh));

    public static int CountDon(string ma) =>
        Convert.ToInt32(Scalar("SELECT COUNT(DISTINCT MaDon) FROM ChiTietDonHang WHERE MaHang=@m", P("@m", ma)));

    public static int SetHoatDong(string ma, bool active) =>
        Execute("UPDATE HangHoa SET HoatDong=@h WHERE MaHang=@m", P("@h", active), P("@m", ma));

    public static int Delete(string ma) => Execute("DELETE FROM HangHoa WHERE MaHang=@a", P("@a", ma));

    /// <summary>Nhập (delta &gt; 0) hoặc xuất (delta &lt; 0) kho, có ghi lịch sử.</summary>
    public static void AdjustStock(string ma, int delta, string loai)
    {
        using var cn = new SqlConnection(ConnStr);
        cn.Open();
        using var tx = cn.BeginTransaction();
        try
        {
            int n = Run(cn, tx, "UPDATE HangHoa SET SoLuong=SoLuong+@d WHERE MaHang=@m AND SoLuong+@d>=0", P("@d", delta), P("@m", ma));
            if (n == 0) throw new Exception("Số lượng xuất vượt quá tồn kho.");
            Run(cn, tx, "INSERT INTO LichSuKho(MaHang,Loai,SoLuong) VALUES(@m,@l,@q)", P("@m", ma), P("@l", loai), P("@q", Math.Abs(delta)));
            tx.Commit();
        }
        catch { tx.Rollback(); throw; }
    }
}
