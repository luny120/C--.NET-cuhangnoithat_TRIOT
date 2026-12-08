using System.Data;
using Microsoft.Data.SqlClient;

namespace TRIOT.DAL;

public static class DbHelper
{
    public const string DbName = "TriotDB";

    // >>> ĐỔI CHUỖI KẾT NỐI Ở ĐÂY NẾU CẦN <<<
    // LocalDB (đi kèm Visual Studio): (localdb)\MSSQLLocalDB
    // SQL Server Express           : .\SQLEXPRESS
    // SQL Server mặc định          : .  hoặc  (local)
    public static string ServerConn =
        @"Server=(localdb)\MSSQLLocalDB;Integrated Security=True;TrustServerCertificate=True;";

    public static string ConnStr => ServerConn + "Initial Catalog=" + DbName + ";";

    public static SqlParameter P(string name, object value) => new SqlParameter(name, value ?? DBNull.Value);

    public static DataTable Query(string sql, params SqlParameter[] ps)
    {
        using var cn = new SqlConnection(ConnStr);
        using var cmd = new SqlCommand(sql, cn);
        if (ps != null) cmd.Parameters.AddRange(ps);
        var dt = new DataTable();
        using var da = new SqlDataAdapter(cmd);
        da.Fill(dt);
        return dt;
    }

    public static int Execute(string sql, params SqlParameter[] ps)
    {
        using var cn = new SqlConnection(ConnStr);
        using var cmd = new SqlCommand(sql, cn);
        if (ps != null) cmd.Parameters.AddRange(ps);
        cn.Open();
        return cmd.ExecuteNonQuery();
    }

    public static object Scalar(string sql, params SqlParameter[] ps)
    {
        using var cn = new SqlConnection(ConnStr);
        using var cmd = new SqlCommand(sql, cn);
        if (ps != null) cmd.Parameters.AddRange(ps);
        cn.Open();
        return cmd.ExecuteScalar();
    }

    // Dùng trong giao dịch (transaction)
    public static int Run(SqlConnection cn, SqlTransaction tx, string sql, params SqlParameter[] ps)
    {
        using var cmd = new SqlCommand(sql, cn, tx);
        if (ps != null) cmd.Parameters.AddRange(ps);
        return cmd.ExecuteNonQuery();
    }

    // Sinh mã tiếp theo, ví dụ NV001 -> NV002
    public static string NextCode(string table, string col, string prefix, int width)
    {
        var o = Scalar($"SELECT MAX({col}) FROM {table}");
        int n = 0;
        if (o != null && o != DBNull.Value)
            int.TryParse(o.ToString().Substring(prefix.Length), out n);
        return prefix + (n + 1).ToString().PadLeft(width, '0');
    }
}
