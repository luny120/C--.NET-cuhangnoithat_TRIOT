using System.Data;
using TRIOT.DTO;
using static TRIOT.DAL.DbHelper;

namespace TRIOT.DAL;

public static class NhanVienDAL
{
    public static DataTable Search(string kw) =>
        Query("SELECT * FROM NhanVien WHERE MaNV LIKE @k OR HoTen LIKE @k OR SDT LIKE @k ORDER BY MaNV", P("@k", "%" + kw + "%"));

    public static int Insert(NhanVienDTO n) =>
        Execute("INSERT INTO NhanVien(MaNV,HoTen,SDT,ChucVu,Luong) VALUES(@a,@b,@c,@d,@e)",
            P("@a", n.MaNV), P("@b", n.HoTen), P("@c", n.SDT), P("@d", n.ChucVu), P("@e", n.Luong));

    public static int Update(NhanVienDTO n) =>
        Execute("UPDATE NhanVien SET HoTen=@b,SDT=@c,ChucVu=@d,Luong=@e WHERE MaNV=@a",
            P("@a", n.MaNV), P("@b", n.HoTen), P("@c", n.SDT), P("@d", n.ChucVu), P("@e", n.Luong));

    public static int Delete(string ma) => Execute("DELETE FROM NhanVien WHERE MaNV=@a", P("@a", ma));
}
