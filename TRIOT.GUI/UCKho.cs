namespace TRIOT.GUI;

public class UCKho : BaseModule
{
    public UCKho() : base("🏬  Quản lý kho")
    {
        TxtSearch.PlaceholderText = "Tìm kiếm theo tên hàng...";
        BtnAdd.Visible = BtnEdit.Visible = BtnDel.Visible = false;
        Theme.Col(Grid, "MaHang", "Mã hàng", 1); Theme.Col(Grid, "TenHang", "Tên hàng", 2);
        Theme.Col(Grid, "SoLuong", "Số lượng tồn", 1, "N0", true); Theme.Col(Grid, "TrangThai", "Trạng thái", 1);
        Grid.CellFormatting += (s, e) =>
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.Value == null || Grid.Columns[e.ColumnIndex].Name != "TrangThai") return;
            switch (e.Value.ToString())
            {
                case "Sắp hết hàng": e.CellStyle.BackColor = Theme.Orange; e.CellStyle.ForeColor = Color.White; break;
                case "Hết hàng": e.CellStyle.BackColor = Theme.Red; e.CellStyle.ForeColor = Color.White; break;
                default: e.CellStyle.ForeColor = Theme.Green; break;
            }
        };

        var bottom = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 64, Padding = new Padding(0, 12, 0, 0), FlowDirection = FlowDirection.RightToLeft };
        var xuat = Theme.Btn("⬆  Xuất kho", Theme.Blue); xuat.MinimumSize = new Size(160, 46); xuat.Font = Theme.F(11, FontStyle.Bold);
        var nhap = Theme.Btn("⬇  Nhập kho", Theme.Green); nhap.MinimumSize = new Size(160, 46); nhap.Font = Theme.F(11, FontStyle.Bold);
        xuat.Margin = new Padding(8, 0, 0, 0);
        xuat.Click += (s, e) => Safe(() => Move(false));
        nhap.Click += (s, e) => Safe(() => Move(true));
        bottom.Controls.Add(xuat); bottom.Controls.Add(nhap);
        Controls.Add(bottom);
    }

    protected override void LoadData(string kw) => Grid.DataSource = KhoBLL.Search(kw);

    void Move(bool nhap)
    {
        var r = Selected(); if (r == null) return;
        string ma = Util.S(r, "MaHang");
        var fields = new[]
        {
            new Field("MaHang", "Mã hàng", ma) { ReadOnly = true },
            new Field("TenHang", "Tên hàng", Util.S(r, "TenHang")) { ReadOnly = true },
            new Field("Ton", "Tồn hiện tại", Util.S(r, "SoLuong")) { ReadOnly = true },
            new Field("SoLuong", nhap ? "Số lượng nhập" : "Số lượng xuất", "1"),
        };
        using var f = new FormInput(nhap ? "Nhập kho" : "Xuất kho", fields, v =>
        {
            int q = Util.Int(v["SoLuong"], "Số lượng");
            if (nhap) KhoBLL.Nhap(ma, q); else KhoBLL.Xuat(ma, q);
        });
        if (f.ShowDialog(this) == DialogResult.OK) Reload();
    }
}
