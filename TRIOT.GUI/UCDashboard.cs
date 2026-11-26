namespace TRIOT.GUI;

public class UCDashboard : UserControl
{
    readonly StatCard cKH = new("👥", "Khách hàng", Theme.Blue);
    readonly StatCard cHH = new("📦", "Sản phẩm", Theme.Green);
    readonly StatCard cDH = new("🛒", "Đơn hàng", Theme.Orange);
    readonly StatCard cDT = new("💰", "Doanh thu", Theme.Purple);
    readonly BarChart chart = new() { Dock = DockStyle.Fill };
    readonly DataGridView grid = new();
    readonly bool admin;

    public UCDashboard(bool admin, Action goOrders)
    {
        this.admin = admin;
        Dock = DockStyle.Fill; BackColor = Color.White; Padding = new Padding(16, 8, 16, 12);

        var title = new Label { Text = "🏠  Tổng quan", Font = Theme.F(16, FontStyle.Bold), ForeColor = Theme.Navy, Dock = DockStyle.Top, Height = 46, TextAlign = ContentAlignment.MiddleLeft };

        var cards = new TableLayoutPanel { Dock = DockStyle.Top, Height = 100, ColumnCount = 4, RowCount = 1 };
        for (int i = 0; i < 4; i++) cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
        var list = admin ? new[] { cKH, cHH, cDH, cDT } : new[] { cKH, cHH, cDH };
        for (int i = 0; i < list.Length; i++) { list[i].Dock = DockStyle.Fill; list[i].Margin = new Padding(0, 6, 12, 6); cards.Controls.Add(list[i], i, 0); }

        var body = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Padding = new Padding(0, 6, 0, 0) };
        body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));

        // Đơn hàng gần nhất
        Theme.StyleGrid(grid); grid.Dock = DockStyle.Fill;
        Theme.Col(grid, "MaDon", "Mã đơn", 0.9f); Theme.Col(grid, "TenKH", "Khách hàng", 1.3f);
        Theme.Col(grid, "NgayLap", "Ngày lập", 1, "dd/MM/yyyy"); Theme.Col(grid, "TrangThai", "Trạng thái", 1);
        Theme.ColorStatus(grid, "TrangThai");
        var recent = new Panel { Dock = DockStyle.Fill, Margin = new Padding(0, 0, 0, 0), BorderStyle = BorderStyle.FixedSingle, Padding = new Padding(8) };
        var head = new Panel { Dock = DockStyle.Top, Height = 32 };
        var more = new LinkLabel { Text = "Xem thêm ›", Dock = DockStyle.Right, Width = 90, TextAlign = ContentAlignment.MiddleRight };
        more.Click += (s, e) => goOrders();
        head.Controls.Add(more);
        head.Controls.Add(new Label { Text = "Đơn hàng gần nhất", Dock = DockStyle.Fill, Font = Theme.F(10.5f, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft });
        recent.Controls.Add(grid); recent.Controls.Add(head);

        if (admin)
        {
            var cp = new Panel { Dock = DockStyle.Fill, Margin = new Padding(0, 0, 12, 0), BorderStyle = BorderStyle.FixedSingle, Padding = new Padding(8) };
            cp.Controls.Add(chart);
            cp.Controls.Add(new Label { Text = "📊 Doanh thu 6 tháng gần đây", Dock = DockStyle.Top, Height = 32, Font = Theme.F(10.5f, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft });
            body.Controls.Add(cp, 0, 0);
            body.Controls.Add(recent, 1, 0);
        }
        else
        {
            body.Controls.Add(recent, 0, 0);
            body.SetColumnSpan(recent, 2);
        }
        Controls.Add(body); Controls.Add(cards); Controls.Add(title);
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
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
