namespace TRIOT.GUI;

public class UCKhachHang : BaseModule
{
    static readonly string[] Hang = { "Thường", "Bạc", "Vàng", "Kim cương" };
    readonly Button btnToggle = Theme.Btn("⏸ Ngừng HĐ", Theme.Navy);

    public UCKhachHang(bool canDelete) : base("👤  Quản lý khách hàng")
    {
        TxtSearch.PlaceholderText = "Tìm kiếm theo tên, SĐT...";
        BtnDel.Visible = canDelete;        // nhân viên không được xóa / ngừng hoạt động khách hàng
        btnToggle.Visible = canDelete;
        btnToggle.Click += (s, e) => Safe(Toggle);
        Actions.Controls.Add(btnToggle);
        Actions.Controls.SetChildIndex(btnToggle, 2);   // Thêm, Sửa, Ngừng HĐ, Xóa, Làm mới

        Theme.Col(Grid, "MaKH", "Mã khách hàng", 1); Theme.Col(Grid, "HoTen", "Họ tên", 1.4f);
        Theme.Col(Grid, "SDT", "Số điện thoại", 1.1f); Theme.Col(Grid, "Email", "Email", 1.7f);
        Theme.Col(Grid, "HangThanhVien", "Hạng thành viên", 1.1f);
        Theme.Col(Grid, "TrangThai", "Trạng thái", 1.1f);
        Theme.ColorActive(Grid);
        Grid.SelectionChanged += (s, e) =>
        {
            var r = Selected(false);
            btnToggle.Text = r != null && Util.S(r, "TrangThai") == TrangThaiHD.Ngung ? "▶ Kích hoạt" : "⏸ Ngừng HĐ";
        };
    }

    protected override void LoadData(string kw) => Grid.DataSource = KhachHangBLL.Search(kw);
    protected override void OnAdd() => Edit(null);
    protected override void OnEdit() { var r = Selected(); if (r != null) Edit(r); }

    protected override void OnDelete()
    {
        var r = Selected(); if (r == null) return;
        string ten = Util.S(r, "HoTen");
        if (Theme.Confirm($"Xóa khách hàng {ten}?")) { KhachHangBLL.Delete(Util.S(r, "MaKH"), ten); Reload(); }
    }

    void Toggle()
    {
        var r = Selected(); if (r == null) return;
        bool active = Util.S(r, "TrangThai") != TrangThaiHD.Ngung;
        string ten = Util.S(r, "HoTen");
        string q = active
            ? $"Ngừng hoạt động khách hàng \"{ten}\"?\nKhách sẽ không còn xuất hiện khi tạo đơn mới, lịch sử đơn cũ vẫn được giữ."
            : $"Kích hoạt lại khách hàng \"{ten}\"?";
        if (!Theme.Confirm(q)) return;
        KhachHangBLL.SetHoatDong(Util.S(r, "MaKH"), !active);
        Reload();
    }

    void Edit(DataRow r)
    {
        bool isNew = r == null;
        var fields = new[]
        {
            new Field("MaKH", "Mã khách hàng", isNew ? KhachHangBLL.NextId() : Util.S(r, "MaKH")) { ReadOnly = true },
            new Field("HoTen", "Họ tên", isNew ? "" : Util.S(r, "HoTen")),
            new Field("SDT", "Số điện thoại", isNew ? "" : Util.S(r, "SDT")),
            new Field("Email", "Email", isNew ? "" : Util.S(r, "Email")),
            new Field("Hang", "Hạng thành viên", isNew ? Hang[0] : Util.S(r, "HangThanhVien"), Hang),
        };
        using var f = new FormInput(isNew ? "Thêm khách hàng" : "Sửa khách hàng", fields, v =>
            KhachHangBLL.Save(new KhachHangDTO
            {
                MaKH = v["MaKH"], HoTen = v["HoTen"], SDT = v["SDT"], Email = v["Email"], HangThanhVien = v["Hang"]
            }, isNew));
        if (f.ShowDialog(this) == DialogResult.OK) Reload();
    }
}
