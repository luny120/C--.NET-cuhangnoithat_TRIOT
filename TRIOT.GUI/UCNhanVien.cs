namespace TRIOT.GUI;

public class UCNhanVien : BaseModule
{
    static readonly string[] ChucVu = { "Quản lý", "Nhân viên", "Thu ngân", "Thủ kho" };

    public UCNhanVien() : base("👥  Quản lý nhân viên")
    {
        TxtSearch.PlaceholderText = "Tìm kiếm theo tên, SĐT...";
        Theme.Col(Grid, "MaNV", "Mã nhân viên", 1); Theme.Col(Grid, "HoTen", "Họ tên", 1.6f);
        Theme.Col(Grid, "SDT", "Số điện thoại", 1.2f); Theme.Col(Grid, "ChucVu", "Chức vụ", 1);
        Theme.Col(Grid, "Luong", "Lương", 1, "N0", true);
    }

    protected override void LoadData(string kw) => Grid.DataSource = NhanVienBLL.Search(kw);
    protected override void OnAdd() => Edit(null);
    protected override void OnEdit() { var r = Selected(); if (r != null) Edit(r); }

    protected override void OnDelete()
    {
        var r = Selected(); if (r == null) return;
        if (Theme.Confirm($"Xóa nhân viên {Util.S(r, "HoTen")}?")) { NhanVienBLL.Delete(Util.S(r, "MaNV")); Reload(); }
    }

    void Edit(DataRow r)
    {
        bool isNew = r == null;
        var fields = new[]
        {
            new Field("MaNV", "Mã nhân viên", isNew ? NhanVienBLL.NextId() : Util.S(r, "MaNV")) { ReadOnly = true },
            new Field("HoTen", "Họ tên", isNew ? "" : Util.S(r, "HoTen")),
            new Field("SDT", "Số điện thoại", isNew ? "" : Util.S(r, "SDT")),
            new Field("ChucVu", "Chức vụ", isNew ? ChucVu[1] : Util.S(r, "ChucVu"), ChucVu),
            new Field("Luong", "Lương", isNew ? "" : Util.Money(r["Luong"])),
        };
        using var f = new FormInput(isNew ? "Thêm nhân viên" : "Sửa nhân viên", fields, v =>
            NhanVienBLL.Save(new NhanVienDTO
            {
                MaNV = v["MaNV"], HoTen = v["HoTen"], SDT = v["SDT"], ChucVu = v["ChucVu"],
                Luong = Util.Dec(v["Luong"], "Lương")
            }, isNew));
        if (f.ShowDialog(this) == DialogResult.OK) Reload();
    }
}
