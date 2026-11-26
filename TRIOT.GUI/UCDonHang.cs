namespace TRIOT.GUI;

public class UCDonHang : BaseModule
{
    readonly DataGridView gridCT = new();

    public UCDonHang() : base("🛒  Quản lý đơn hàng")
    {
        BtnAdd.Text = "＋ Tạo đơn"; BtnDel.Text = "✖ Hủy đơn";
        TxtSearch.PlaceholderText = "Tìm kiếm theo mã đơn, khách hàng...";
        Theme.Col(Grid, "MaDon", "Mã đơn", 0.9f); Theme.Col(Grid, "TenKH", "Khách hàng", 1.5f);
        Theme.Col(Grid, "NgayLap", "Ngày lập", 1, "dd/MM/yyyy"); Theme.Col(Grid, "TongTien", "Tổng tiền", 1.1f, "N0", true);
        Theme.Col(Grid, "TrangThai", "Trạng thái", 1);
        Theme.ColorStatus(Grid, "TrangThai");

        Theme.StyleGrid(gridCT); gridCT.Dock = DockStyle.Fill;
        Theme.Col(gridCT, "TenHang", "Tên hàng", 2); Theme.Col(gridCT, "SoLuong", "Số lượng", 0.8f, "N0", true);
        Theme.Col(gridCT, "DonGia", "Đơn giá", 1, "N0", true); Theme.Col(gridCT, "ThanhTien", "Thành tiền", 1, "N0", true);
        var bottom = new Panel { Dock = DockStyle.Bottom, Height = 190, Padding = new Padding(0, 8, 0, 0) };
        bottom.Controls.Add(gridCT);
        bottom.Controls.Add(new Label { Text = "Chi tiết đơn hàng", Dock = DockStyle.Top, Height = 28, Font = Theme.F(11, FontStyle.Bold) });
        Controls.Add(bottom);
        Grid.SelectionChanged += (s, e) => LoadChiTiet();
    }

    void LoadChiTiet()
    {
        try
        {
            var r = Selected(false);
            gridCT.DataSource = r == null ? null : DonHangBLL.GetChiTiet(Util.S(r, "MaDon"));
        }
        catch { }
    }

    protected override void LoadData(string kw) => Grid.DataSource = DonHangBLL.Search(kw);

    protected override void OnAdd()
    {
        using var f = new FormDonHang(null);
        if (f.ShowDialog(this) == DialogResult.OK) Reload();
    }

    protected override void OnEdit()
    {
        var r = Selected(); if (r == null) return;
        if (Util.S(r, "TrangThai") == TrangThaiDon.DaHuy) { Theme.Info("Đơn hàng đã hủy, không thể sửa."); return; }
        using var f = new FormDonHang(Util.S(r, "MaDon"));
        if (f.ShowDialog(this) == DialogResult.OK) Reload();
    }

    protected override void OnDelete()
    {
        var r = Selected(); if (r == null) return;
        if (Theme.Confirm($"Hủy đơn {Util.S(r, "MaDon")}? Hàng sẽ được hoàn lại kho.")) { DonHangBLL.Huy(Util.S(r, "MaDon")); Reload(); }
    }
}
