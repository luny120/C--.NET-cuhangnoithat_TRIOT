namespace TRIOT.GUI;

static class Program
{
    [STAThread]
    static void Main()
    {
        var vi = new CultureInfo("vi-VN");
        CultureInfo.DefaultThreadCurrentCulture = vi;
        CultureInfo.DefaultThreadCurrentUICulture = vi;
        CultureInfo.CurrentCulture = vi;

        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        try { DatabaseBLL.Init(); }
        catch (Exception ex)
        {
            MessageBox.Show("Không kết nối được SQL Server.\nHãy kiểm tra chuỗi kết nối trong TRIOT.DAL/DbHelper.cs (ServerConn).\n\n" + ex.Message,
                "TRIOT", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        while (true)
        {
            using var login = new FormLogin();
            if (login.ShowDialog() != DialogResult.OK) break;
            var main = new FormMain(login.Account);
            Application.Run(main);
            if (!main.LoggedOut) break;
        }
    }
}
