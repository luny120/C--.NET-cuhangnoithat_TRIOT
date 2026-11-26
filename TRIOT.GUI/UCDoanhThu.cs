using System.Text;

namespace TRIOT.GUI;

public class UCDoanhThu : UserControl
{
    readonly ComboBox cbTime = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 190 };
    readonly StatCard cDT = new("📊", "Doanh thu", Color.FromArgb(205, 228, 248), Theme.Navy);
    readonly StatCard cDon = new("🛒", "Tổng đơn hàng", Color.FromArgb(208, 236, 214), Theme.Navy);
    readonly StatCard cTB = new("💵", "Doanh thu TB / đơn", Color.FromArgb(252, 226, 190), Theme.Navy);
    readonly BarChart chart = new() { Dock = DockStyle.Fill };
    readonly DataGridView grid = new();
    DataTable current;

    static readonly (string text, int months)[] Ranges =
        { ("Tháng này", 1), ("3 tháng gần đây", 3), ("6 tháng gần đây", 6), ("12 tháng gần đây", 12) };

    public UCDoanhThu()
    {
        Dock = DockStyle.Fill; BackColor = Color.White; Padding = new Padding(16, 8, 16, 12);
        var title = new Label { Text = "📊  Quản lý doanh thu", Font = Theme.F(16, FontStyle.Bold), ForeColor = Theme.Navy, Dock = DockStyle.Top, Height = 46, TextAlign = ContentAlignment.MiddleLeft };

        var bar = new Panel { Dock = DockStyle.Top, Height = 46 };
        bar.Controls.Add(new Label { Text = "Thời gian:", Left = 0, Top = 10, AutoSize = true });
        cbTime.Location = new Point(80, 7);
        foreach (var r in Ranges) cbTime.Items.Add(r.text);
        cbTime.SelectedIndex = 2;
        var btnView = Theme.Btn("Xem báo cáo", Theme.Teal); btnView.Location = new Point(285, 5);
        var btnCsv = Theme.Btn("⬇ Xuất CSV", Theme.Orange); btnCsv.Location = new Point(410, 5);
        btnView.Click += (s, e) => LoadData();
        btnCsv.Click += (s, e) => Export();
        bar.Controls.AddRange(new Control[] { cbTime, btnView, btnCsv });

        var cards = new TableLayoutPanel { Dock = DockStyle.Top, Height = 100, ColumnCount = 3, RowCount = 1 };
        for (int i = 0; i < 3; i++) cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
        var list = new[] { cDT, cDon, cTB };
        for (int i = 0; i < 3; i++) { list[i].Dock = DockStyle.Fill; list[i].Margin = new Padding(0, 6, 12, 6); cards.Controls.Add(list[i], i, 0); }

        Theme.StyleGrid(grid); grid.Dock = DockStyle.Fill;
        Theme.Col(grid, "Nhan", "Tháng", 1); Theme.Col(grid, "SoDon", "Số đơn", 0.8f, "N0", true);
        Theme.Col(grid, "DoanhThu", "Doanh thu", 1.3f, "N0", true);

        var body = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Padding = new Padding(0, 6, 0, 0) };
        body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58));
        body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42));
        var cp = new Panel { Dock = DockStyle.Fill, BorderStyle = BorderStyle.FixedSingle, Padding = new Padding(8), Margin = new Padding(0, 0, 12, 0) };
        cp.Controls.Add(chart);
        cp.Controls.Add(new Label { Text = "Biểu đồ doanh thu", Dock = DockStyle.Top, Height = 32, Font = Theme.F(10.5f, FontStyle.Bold) });
        var gp = new Panel { Dock = DockStyle.Fill, BorderStyle = BorderStyle.FixedSingle, Padding = new Padding(8) };
        gp.Controls.Add(grid);
        gp.Controls.Add(new Label { Text = "Bảng thống kê", Dock = DockStyle.Top, Height = 32, Font = Theme.F(10.5f, FontStyle.Bold) });
        body.Controls.Add(cp, 0, 0); body.Controls.Add(gp, 1, 0);

        Controls.Add(body); Controls.Add(cards); Controls.Add(bar); Controls.Add(title);
    }

    protected override void OnLoad(EventArgs e) { base.OnLoad(e); LoadData(); }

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
