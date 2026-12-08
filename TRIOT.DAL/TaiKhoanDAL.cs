using System.Data;
using TRIOT.DTO;
using static TRIOT.DAL.DbHelper;

namespace TRIOT.DAL;

public static class TaiKhoanDAL
{
    static TaiKhoanDTO Map(DataRow r) => new TaiKhoanDTO
    {
        TenDangNhap = (string)r["TenDangNhap"],
        HoTen = (string)r["HoTen"],
        VaiTro = (string)r["VaiTro"],
        Email = r["Email"] == DBNull.Value ? null : (string)r["Email"],
        TrangThai = (string)r["TrangThai"]
    };

    public static TaiKhoanDTO Login(string user, string passHash)
    {
        var dt = Query("SELECT * FROM TaiKhoan WHERE TenDangNhap=@u AND MatKhau=@p", P("@u", user), P("@p", passHash));
        return dt.Rows.Count == 0 ? null : Map(dt.Rows[0]);
    }

    public static TaiKhoanDTO GetByUser(string user)
    {
        var dt = Query("SELECT * FROM TaiKhoan WHERE TenDangNhap=@u", P("@u", user));
        return dt.Rows.Count == 0 ? null : Map(dt.Rows[0]);
    }

    public static bool Exists(string user) =>
        Convert.ToInt32(Scalar("SELECT COUNT(*) FROM TaiKhoan WHERE TenDangNhap=@u", P("@u", user))) > 0;

    public static bool EmailExists(string email) =>
        Convert.ToInt32(Scalar("SELECT COUNT(*) FROM TaiKhoan WHERE Email=@e", P("@e", email))) > 0;

    public static int Insert(TaiKhoanDTO t) =>
        Execute("INSERT INTO TaiKhoan(TenDangNhap,MatKhau,HoTen,VaiTro,Email,TrangThai) VALUES(@u,@p,@h,@v,@e,@t)",
            P("@u", t.TenDangNhap), P("@p", t.MatKhau), P("@h", t.HoTen), P("@v", t.VaiTro),
            P("@e", t.Email), P("@t", t.TrangThai));

    public static DataTable Search(string kw, string trangThai) =>
        Query(@"SELECT TenDangNhap, HoTen, Email, VaiTro, TrangThai, NgayTao FROM TaiKhoan
                WHERE (TenDangNhap LIKE @k OR HoTen LIKE @k OR Email LIKE @k) AND (@t = N'' OR TrangThai = @t)
                ORDER BY CASE WHEN TrangThai = N'Chờ duyệt' THEN 0 ELSE 1 END, NgayTao DESC",
            P("@k", "%" + kw + "%"), P("@t", trangThai ?? ""));

    public static int CountByStatus(string trangThai) =>
        Convert.ToInt32(Scalar("SELECT COUNT(*) FROM TaiKhoan WHERE TrangThai=@t", P("@t", trangThai)));

    public static int Delete(string user) =>
        Execute("DELETE FROM TaiKhoan WHERE TenDangNhap=@u", P("@u", user));

    public static int SetTrangThai(string user, string trangThai) =>
        Execute("UPDATE TaiKhoan SET TrangThai=@t WHERE TenDangNhap=@u", P("@t", trangThai), P("@u", user));
}
