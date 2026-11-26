using System.Data;
using static TRIOT.DAL.DbHelper;

namespace TRIOT.DAL;

public static class ThongKeDAL
{
    public static DataRow Tong() =>
        Query(@"SELECT (SELECT COUNT(*) FROM KhachHang) AS KH,
                       (SELECT COUNT(*) FROM HangHoa) AS HH,
                       (SELECT COUNT(*) FROM DonHang) AS DH,
                       (SELECT ISNULL(SUM(TongTien),0) FROM DonHang WHERE TrangThai=N'Đã giao') AS DT").Rows[0];

    /// <summary>Doanh thu (đơn đã giao) theo từng tháng trong N tháng gần nhất.</summary>
    public static DataTable Monthly(int months)
    {
        var from = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddMonths(-(months - 1));
        var raw = Query(@"SELECT YEAR(NgayLap) AS Y, MONTH(NgayLap) AS M, SUM(TongTien) AS T, COUNT(*) AS N
                          FROM DonHang WHERE TrangThai=N'Đã giao' AND NgayLap>=@f
                          GROUP BY YEAR(NgayLap), MONTH(NgayLap)", P("@f", from));
        var dt = new DataTable();
        dt.Columns.Add("Thang", typeof(string));
        dt.Columns.Add("Nhan", typeof(string));
        dt.Columns.Add("DoanhThu", typeof(decimal));
        dt.Columns.Add("SoDon", typeof(int));
        for (int i = 0; i < months; i++)
        {
            var m = from.AddMonths(i);
            decimal t = 0; int n = 0;
            foreach (DataRow r in raw.Rows)
                if (Convert.ToInt32(r["Y"]) == m.Year && Convert.ToInt32(r["M"]) == m.Month)
                { t = Convert.ToDecimal(r["T"]); n = Convert.ToInt32(r["N"]); }
            dt.Rows.Add(m.ToString("MM/yyyy"), "T" + m.Month, t, n);
        }
        return dt;
    }
}
