using System.Text;

namespace TRIOT.GUI;

public partial class UCDoanhThu : UserControl
{
    DataTable current;

    static readonly (string text, int months)[] Ranges =
        { ("Tháng này", 1), ("3 tháng gần đây", 3), ("6 tháng gần đây", 6), ("12 tháng gần đây", 12) };

    public UCDoanhThu()
    {
        InitializeComponent();
        cbTime.Items.Clear();
        foreach (var r in Ranges) cbTime.Items.Add(r.text);
        cbTime.SelectedIndex = 2;

        Theme.StyleGrid(grid);
        Theme.Col(grid, "Nhan", "Tháng", 1);
        Theme.Col(grid, "SoDon", "Số đơn", 0.8f, "N0", true);
        Theme.Col(grid, "DoanhThu", "Doanh thu", 1.3f, "N0", true);
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || DesignMode) return;
        LoadData();
    }

    private void btnView_Click(object sender, EventArgs e) => LoadData();
    private void btnCsv_Click(object sender, EventArgs e) => Export();

    void LoadData()
    {
        try
        {
            current = ThongKeBLL.Monthly(Ranges[cbTime.SelectedIndex].months);
            var rows = current.Rows.Cast<DataRow>().ToList();
            decimal total = rows.Sum(r => Convert.ToDecimal(r["DoanhThu"]));
            int orders = rows.Sum(r => Convert.ToInt32(r["SoDon"]));
            cDT.Value = total.ToString("N0") + "đ";
            cDon.Value = orders.ToString("N0");
            cTB.Value = (orders == 0 ? 0 : total / orders).ToString("N0") + "đ";
            chart.SetData(rows.Select(r => (string)r["Nhan"]).ToArray(), rows.Select(r => Convert.ToDecimal(r["DoanhThu"])).ToArray());
            grid.DataSource = current;
        }
        catch (Exception ex) { Theme.Error(ex.Message); }
    }

    void Export()
    {
        if (current == null) return;
        using var sfd = new SaveFileDialog { Filter = "CSV (*.csv)|*.csv", FileName = $"BaoCaoDoanhThu_{DateTime.Now:yyyyMMdd}.csv" };
        if (sfd.ShowDialog() != DialogResult.OK) return;
        var sb = new StringBuilder("Tháng,Số đơn,Doanh thu\r\n");
        foreach (DataRow r in current.Rows) sb.AppendLine($"{r["Thang"]},{r["SoDon"]},{Convert.ToDecimal(r["DoanhThu"]):0}");
        File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(true));
        Theme.Info("Đã xuất báo cáo: " + sfd.FileName);
    }
}
