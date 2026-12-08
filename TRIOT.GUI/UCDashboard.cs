namespace TRIOT.GUI;

public partial class UCDashboard : UserControl
{
    readonly bool admin;
    readonly Action goOrders;

    public UCDashboard() : this(true, null) { }

    public UCDashboard(bool admin, Action goOrders)
    {
        InitializeComponent();
        this.admin = admin;
        this.goOrders = goOrders;

        Theme.StyleGrid(grid);
        Theme.Col(grid, "MaDon", "Mã đơn", 0.9f);
        Theme.Col(grid, "TenKH", "Khách hàng", 1.3f);
        Theme.Col(grid, "NgayLap", "Ngày lập", 1, "dd/MM/yyyy");
        Theme.Col(grid, "TrangThai", "Trạng thái", 1);
        Theme.ColorStatus(grid, "TrangThai");

        if (!admin)
        {
            cDT.Visible = false;
            cp.Visible = false;
            body.Controls.Remove(cp);
            body.Controls.Add(recent, 0, 0);
            body.SetColumnSpan(recent, 2);
        }
    }

    private void linkMore_Click(object sender, EventArgs e) => goOrders?.Invoke();

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || DesignMode) return;
        try
        {
            var t = ThongKeBLL.Tong();
            cKH.Value = Convert.ToInt32(t["KH"]).ToString("N0");
            cHH.Value = Convert.ToInt32(t["HH"]).ToString("N0");
            cDH.Value = Convert.ToInt32(t["DH"]).ToString("N0");
            cDT.Value = Convert.ToDecimal(t["DT"]).ToString("N0") + "đ";
            if (admin)
            {
                var m = ThongKeBLL.Monthly(6);
                chart.SetData(m.Rows.Cast<DataRow>().Select(r => (string)r["Nhan"]).ToArray(),
                              m.Rows.Cast<DataRow>().Select(r => Convert.ToDecimal(r["DoanhThu"])).ToArray());
            }
            grid.DataSource = DonHangBLL.Recent(6);
        }
        catch (Exception ex) { Theme.Error(ex.Message); }
    }
}
