using System.Data;
using Microsoft.Data.SqlClient;
using TRIOT.DTO;
using static TRIOT.DAL.DbHelper;

namespace TRIOT.DAL;

public static class DonHangDAL
{
    const string SelectHead =
        "SELECT d.MaDon, d.MaKH, k.HoTen AS TenKH, d.NgayLap, d.TongTien, d.TrangThai FROM DonHang d JOIN KhachHang k ON d.MaKH=k.MaKH ";

    public static DataTable Search(string kw) =>
        Query(SelectHead + "WHERE d.MaDon LIKE @k OR k.HoTen LIKE @k OR d.TrangThai LIKE @k ORDER BY d.NgayLap DESC, d.MaDon DESC",
            P("@k", "%" + kw + "%"));

    public static DataTable Recent(int n) =>
        Query(SelectHead.Replace("SELECT ", "SELECT TOP (" + n + ") ") + "ORDER BY d.NgayLap DESC, d.MaDon DESC");

    public static DataTable GetChiTiet(string maDon) =>
        Query(@"SELECT c.MaHang, h.TenHang, c.SoLuong, c.DonGia, c.SoLuong*c.DonGia AS ThanhTien
                FROM ChiTietDonHang c JOIN HangHoa h ON c.MaHang=h.MaHang WHERE c.MaDon=@m", P("@m", maDon));

    public static DonHangDTO GetById(string ma)
    {
        var h = Query("SELECT * FROM DonHang WHERE MaDon=@m", P("@m", ma));
        if (h.Rows.Count == 0) return null;
        var r = h.Rows[0];
        var d = new DonHangDTO
        {
            MaDon = ma,
            MaKH = (string)r["MaKH"],
            NgayLap = (DateTime)r["NgayLap"],
            TongTien = Convert.ToDecimal(r["TongTien"]),
            TrangThai = (string)r["TrangThai"]
        };
        foreach (DataRow c in GetChiTiet(ma).Rows)
            d.ChiTiet.Add(new ChiTietDTO
            {
                MaHang = (string)c["MaHang"],
                TenHang = (string)c["TenHang"],
                SoLuong = Convert.ToInt32(c["SoLuong"]),
                DonGia = Convert.ToDecimal(c["DonGia"])
            });
        return d;
    }

    /// <summary>Lưu đơn (thêm/sửa) trong một giao dịch, tự trừ/hoàn tồn kho.</summary>
    public static void Save(DonHangDTO d, bool isNew)
    {
        using var cn = new SqlConnection(ConnStr);
        cn.Open();
        using var tx = cn.BeginTransaction();
        try
        {
            if (isNew)
            {
                Run(cn, tx, "INSERT INTO DonHang(MaDon,MaKH,NgayLap,TongTien,TrangThai) VALUES(@d,@k,@n,@t,@s)",
                    P("@d", d.MaDon), P("@k", d.MaKH), P("@n", d.NgayLap), P("@t", d.TongTien), P("@s", d.TrangThai));
            }
            else
            {
                // hoàn kho theo chi tiết cũ, xóa chi tiết cũ
                Run(cn, tx, "UPDATE h SET h.SoLuong = h.SoLuong + c.SoLuong FROM HangHoa h JOIN ChiTietDonHang c ON h.MaHang=c.MaHang WHERE c.MaDon=@d", P("@d", d.MaDon));
                Run(cn, tx, "DELETE FROM ChiTietDonHang WHERE MaDon=@d", P("@d", d.MaDon));
                Run(cn, tx, "UPDATE DonHang SET MaKH=@k, NgayLap=@n, TongTien=@t, TrangThai=@s WHERE MaDon=@d",
                    P("@d", d.MaDon), P("@k", d.MaKH), P("@n", d.NgayLap), P("@t", d.TongTien), P("@s", d.TrangThai));
            }
            foreach (var c in d.ChiTiet)
            {
                int n = Run(cn, tx, "UPDATE HangHoa SET SoLuong=SoLuong-@q WHERE MaHang=@m AND SoLuong>=@q", P("@q", c.SoLuong), P("@m", c.MaHang));
                if (n == 0) throw new Exception("Không đủ tồn kho cho sản phẩm: " + c.TenHang);
                Run(cn, tx, "INSERT INTO ChiTietDonHang(MaDon,MaHang,SoLuong,DonGia) VALUES(@d,@m,@q,@g)",
                    P("@d", d.MaDon), P("@m", c.MaHang), P("@q", c.SoLuong), P("@g", c.DonGia));
            }
            tx.Commit();
        }
        catch { tx.Rollback(); throw; }
    }

    /// <summary>Hủy đơn và hoàn lại tồn kho.</summary>
    public static void Huy(string maDon)
    {
        using var cn = new SqlConnection(ConnStr);
        cn.Open();
        using var tx = cn.BeginTransaction();
        try
        {
            Run(cn, tx, "UPDATE h SET h.SoLuong = h.SoLuong + c.SoLuong FROM HangHoa h JOIN ChiTietDonHang c ON h.MaHang=c.MaHang WHERE c.MaDon=@d", P("@d", maDon));
            Run(cn, tx, "UPDATE DonHang SET TrangThai=N'Đã hủy' WHERE MaDon=@d", P("@d", maDon));
            tx.Commit();
        }
        catch { tx.Rollback(); throw; }
    }
}
