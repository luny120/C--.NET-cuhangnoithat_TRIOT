namespace TRIOT.GUI;

/// <summary>Màn hình quản lý duyệt tài khoản nhân viên (chỉ Quản trị viên).</summary>
public class UCTaiKhoan : BaseModule
{
    public event Action Changed;

    readonly ComboBox cbFilter = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 130, Font = Theme.F(10) };
    static readonly string[] Filters = { "Tất cả", TrangThaiTK.ChoDuyet, TrangThaiTK.DaDuyet, TrangThaiTK.TuChoi, TrangThaiTK.Khoa };

    public UCTaiKhoan() : base("✅  Duyệt tài khoản nhân viên")
    {
        EditOnDoubleClick = false;
        TxtSearch.PlaceholderText = "Tìm theo tên, email...";
        cbFilter.Items.AddRange(Filters); cbFilter.SelectedIndex = 0;
        cbFilter.SelectedIndexChanged += (s, e) => Reload();
        AddBarExtra(cbFilter);

        BtnAdd.Text = "✔ Duyệt";
        BtnEdit.Text = "✖ Từ chối"; BtnEdit.BackColor = Theme.Orange;
        BtnDel.Text = "🗑 Xóa";
        var btnLock = Theme.Btn("🔒 Khóa/Mở", Theme.Navy);
        btnLock.Click += (s, e) => Safe(ToggleLock);
        Actions.Controls.Add(btnLock);
        Actions.Controls.SetChildIndex(btnLock, 2);   // Duyệt, Từ chối, Khóa/Mở, Xóa, Làm mới

        Theme.Col(Grid, "TenDangNhap", "Tên đăng nhập", 1.1f); Theme.Col(Grid, "HoTen", "Họ tên", 1.3f);
        Theme.Col(Grid, "Email", "Email", 1.7f); Theme.Col(Grid, "VaiTro", "Vai trò", 1f);
        Theme.Col(Grid, "NgayTao", "Ngày đăng ký", 1.2f, "dd/MM/yyyy HH:mm"); Theme.Col(Grid, "TrangThai", "Trạng thái", 1f);
        Grid.CellFormatting += (s, e) =>
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.Value == null || Grid.Columns[e.ColumnIndex].Name != "TrangThai") return;
            e.CellStyle.Font = Theme.F(9.5f, FontStyle.Bold);
            e.CellStyle.ForeColor = e.Value.ToString() switch
            {
                TrangThaiTK.ChoDuyet => Theme.Orange,
                TrangThaiTK.DaDuyet => Theme.Green,
                TrangThaiTK.TuChoi => Theme.Red,
                _ => Color.Gray
            };
        };
    }

    protected override void LoadData(string kw) =>
        Grid.DataSource = TaiKhoanBLL.Search(kw, cbFilter.SelectedIndex <= 0 ? "" : cbFilter.Text);

    void Act(string confirm, Func<string, string> action)
    {
        var r = Selected(); if (r == null) return;
        string user = Util.S(r, "TenDangNhap");
        if (!Theme.Confirm(confirm.Replace("{u}", user))) return;
        string msg = action(user);
        Reload();
        Changed?.Invoke();
        if (!string.IsNullOrEmpty(msg)) Theme.Info(msg);
    }

    protected override void OnAdd() => Act("Duyệt tài khoản \"{u}\"?", TaiKhoanBLL.Duyet);
    protected override void OnEdit() => Act("Từ chối tài khoản \"{u}\"?", TaiKhoanBLL.TuChoi);
    protected override void OnDelete() =>
        Act("Xóa vĩnh viễn tài khoản \"{u}\"?\nHành động này không thể hoàn tác.", TaiKhoanBLL.Xoa);

    void ToggleLock()
    {
        var r = Selected(); if (r == null) return;
        if (Util.S(r, "TrangThai") == TrangThaiTK.Khoa) Act("Mở khóa tài khoản \"{u}\"?", TaiKhoanBLL.MoKhoa);
        else Act("Khóa tài khoản \"{u}\"?", TaiKhoanBLL.Khoa);
    }
}
