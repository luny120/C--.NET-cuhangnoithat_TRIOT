namespace TRIOT.GUI;

public class UCHangHoa : BaseModule
{
    static readonly string[] DanhMuc = { "Sofa", "Bàn", "Ghế", "Tủ", "Giường", "Kệ", "Đèn", "Khác" };
    readonly Button btnToggle = Theme.Btn("⏸ Ngừng HĐ", Theme.Navy);
    readonly PictureBox pic = new() { SizeMode = PictureBoxSizeMode.Zoom, Dock = DockStyle.Fill, BackColor = Theme.Light };

    public UCHangHoa(bool canDelete) : base("📦  Quản lý hàng hóa")
    {
        TxtSearch.PlaceholderText = "Tìm kiếm theo tên hàng...";
        BtnDel.Visible = canDelete;   // nhân viên không được xóa hàng hóa
        Theme.Col(Grid, "MaHang", "Mã hàng", 0.9f); Theme.Col(Grid, "TenHang", "Tên hàng", 1.6f);
        Theme.Col(Grid, "DanhMuc", "Danh mục", 1); Theme.Col(Grid, "DonGia", "Đơn giá", 1.1f, "N0", true);
        Theme.Col(Grid, "SoLuong", "Số lượng", 0.8f, "N0", true);
        Theme.Col(Grid, "TrangThai", "Trạng thái", 1.1f);
        Theme.ColorActive(Grid);
        btnToggle.Visible = canDelete;
        btnToggle.Click += (s, e) => Safe(Toggle);
        Actions.Controls.Add(btnToggle);
        Actions.Controls.SetChildIndex(btnToggle, 2);   // Thêm, Sửa, Ngừng HĐ, Xóa, Làm mới
        Grid.SelectionChanged += (s, e) =>
        {
            var r = Selected(false);
            btnToggle.Text = r != null && Util.S(r, "TrangThai") == TrangThaiHD.Ngung ? "▶ Kích hoạt" : "⏸ Ngừng HĐ";
        };

        var right = new Panel { Dock = DockStyle.Right, Width = 230, Padding = new Padding(14, 54, 0, 0) };
        right.Controls.Add(pic);
        right.Controls.Add(new Label { Text = "Hình ảnh sản phẩm", Dock = DockStyle.Top, Height = 28, Font = Theme.F(10, FontStyle.Bold) });
        Controls.Add(right);
        Grid.SelectionChanged += (s, e) => ShowImage();
    }

    protected override void LoadData(string kw) => Grid.DataSource = HangHoaBLL.Search(kw);
    protected override void OnAdd() => Edit(null);
    protected override void OnEdit() { var r = Selected(); if (r != null) Edit(r); }

    protected override void OnDelete()
    {
        var r = Selected(); if (r == null) return;
        string ten = Util.S(r, "TenHang");
        if (Theme.Confirm($"Xóa hàng hóa {ten}?")) { HangHoaBLL.Delete(Util.S(r, "MaHang"), ten); Reload(); }
    }

    void Toggle()
    {
        var r = Selected(); if (r == null) return;
        bool active = Util.S(r, "TrangThai") != TrangThaiHD.Ngung;
        string ten = Util.S(r, "TenHang");
        string q = active
            ? $"Ngừng hoạt động hàng hóa \"{ten}\"?\nHàng sẽ không còn xuất hiện khi tạo đơn mới, lịch sử đơn cũ vẫn được giữ."
            : $"Kích hoạt lại hàng hóa \"{ten}\"?";
        if (!Theme.Confirm(q)) return;
        HangHoaBLL.SetHoatDong(Util.S(r, "MaHang"), !active);
        Reload();
    }

    void ShowImage()
    {
        pic.Image?.Dispose(); pic.Image = null;
        try
        {
            var r = Selected(false); if (r == null) return;
            var name = Util.S(r, "HinhAnh"); if (name == "") return;
            var p = Path.Combine(AppContext.BaseDirectory, "Images", name);
            if (!File.Exists(p)) return;
            using var ms = new MemoryStream(File.ReadAllBytes(p));
            using var img = Image.FromStream(ms);
            pic.Image = new Bitmap(img);
        }
        catch { }
    }

    // Sao chép ảnh vào thư mục Images cạnh file chạy, chỉ lưu tên file vào CSDL
    static string SaveImage(string path)
    {
        if (string.IsNullOrWhiteSpace(path)) return null;
        if (!Path.IsPathRooted(path)) return path;
        if (!File.Exists(path)) throw new Exception("Không tìm thấy file ảnh đã chọn.");
        var dir = Path.Combine(AppContext.BaseDirectory, "Images");
        Directory.CreateDirectory(dir);
        var name = Guid.NewGuid().ToString("N").Substring(0, 8) + Path.GetExtension(path);
        File.Copy(path, Path.Combine(dir, name));
        return name;
    }

    void Edit(DataRow r)
    {
        bool isNew = r == null;
        var fields = new[]
        {
            new Field("MaHang", "Mã hàng", isNew ? HangHoaBLL.NextId() : Util.S(r, "MaHang")) { ReadOnly = true },
            new Field("TenHang", "Tên hàng", isNew ? "" : Util.S(r, "TenHang")),
            new Field("DanhMuc", "Danh mục", isNew ? DanhMuc[0] : Util.S(r, "DanhMuc"), DanhMuc),
            new Field("DonGia", "Đơn giá", isNew ? "" : Util.Money(r["DonGia"])),
            new Field("SoLuong", "Số lượng", isNew ? "0" : Util.S(r, "SoLuong")),
            new Field("HinhAnh", "Hình ảnh", isNew ? "" : Util.S(r, "HinhAnh")) { IsFile = true },
        };
        using var f = new FormInput(isNew ? "Thêm hàng hóa" : "Sửa hàng hóa", fields, v =>
            HangHoaBLL.Save(new HangHoaDTO
            {
                MaHang = v["MaHang"], TenHang = v["TenHang"], DanhMuc = v["DanhMuc"],
                DonGia = Util.Dec(v["DonGia"], "Đơn giá"), SoLuong = Util.Int(v["SoLuong"], "Số lượng"),
                HinhAnh = SaveImage(v["HinhAnh"])
            }, isNew));
        if (f.ShowDialog(this) == DialogResult.OK) Reload();
    }
}
