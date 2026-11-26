namespace TRIOT.GUI;

public class FormMain : Form
{
    public bool LoggedOut { get; private set; }
    readonly TaiKhoanDTO acc;
    readonly Panel content = new() { Dock = DockStyle.Fill, BackColor = Color.White };
    readonly Dictionary<string, Button> menuBtns = new();
    readonly Dictionary<string, Func<Control>> makers = new();
    readonly Dictionary<string, string> menuText = new();

    public FormMain(TaiKhoanDTO acc)
    {
        this.acc = acc;
        bool admin = acc.VaiTro == Roles.Admin;
        Text = "TRIOT - Quản lý cửa hàng đồ nội thất";
        ClientSize = new Size(1240, 740); MinimumSize = new Size(1150, 660);
        StartPosition = FormStartPosition.CenterScreen; Font = Theme.F(10); BackColor = Color.White;

        // Danh sách chức năng + phân quyền (adminOnly = chỉ Quản trị viên)
        var items = new List<(string key, string icon, string text, bool adminOnly, Func<Control> make)>
        {
            ("tongquan", "🏠", "Tổng quan", false, () => new UCDashboard(admin, () => Go("donhang"))),
            ("nhanvien", "👥", "Nhân viên", true, () => new UCNhanVien()),
            ("khachhang", "👤", "Khách hàng", false, () => new UCKhachHang(admin)),
            ("hanghoa", "📦", "Hàng hóa", false, () => new UCHangHoa(admin)),
            ("donhang", "🛒", "Đơn hàng", false, () => new UCDonHang()),
            ("kho", "🏬", "Kho hàng", false, () => new UCKho()),
            ("doanhthu", "📊", "Doanh thu", true, () => new UCDoanhThu()),
            ("taikhoan", "✅", "Tài khoản", true, () => new UCTaiKhoan()),
        };

        var sidebar = new Panel { Dock = DockStyle.Left, Width = 210, BackColor = Theme.Navy };
        var visible = items.Where(i => admin || !i.adminOnly).ToList();
        for (int i = visible.Count - 1; i >= 0; i--)
        {
            var it = visible[i];
            var b = new Button
            {
                Text = "   " + it.icon + "   " + it.text, Dock = DockStyle.Top, Height = 48,
                FlatStyle = FlatStyle.Flat, ForeColor = Color.White, BackColor = Theme.Navy,
                TextAlign = ContentAlignment.MiddleLeft, Font = Theme.F(10.5f, FontStyle.Bold),
                Padding = new Padding(10, 0, 0, 0), Cursor = Cursors.Hand, UseVisualStyleBackColor = false
            };
            b.FlatAppearance.BorderSize = 0;
            var key = it.key;
            b.Click += (s, e) => Go(key);
            menuBtns[key] = b; makers[key] = it.make; menuText[key] = b.Text;
            sidebar.Controls.Add(b);
        }
        var logo = new Panel { Dock = DockStyle.Top, Height = 140 };
        logo.Controls.Add(new Label { Text = "TRIOT", Dock = DockStyle.Bottom, Height = 50, ForeColor = Color.White, Font = Theme.F(20, FontStyle.Bold), TextAlign = ContentAlignment.MiddleCenter });
        logo.Controls.Add(new Label { Text = "🏠", Dock = DockStyle.Fill, ForeColor = Color.White, Font = Theme.Emoji(34), TextAlign = ContentAlignment.BottomCenter });
        sidebar.Controls.Add(logo);

        // Thanh trên: thông tin người dùng + đăng xuất
        var top = new Panel { Dock = DockStyle.Top, Height = 46, BackColor = Theme.Light };
        var menu = new ContextMenuStrip();
        menu.Items.Add("Đăng xuất", null, (s, e) => { LoggedOut = true; Close(); });
        var lblUser = new Label
        {
            Text = $"👤  {acc.HoTen}  ({acc.VaiTro})  ▾", Dock = DockStyle.Right, AutoSize = false, Width = 330,
            TextAlign = ContentAlignment.MiddleRight, Font = Theme.F(10, FontStyle.Bold), Cursor = Cursors.Hand, Padding = new Padding(0, 0, 14, 0)
        };
        lblUser.Click += (s, e) => menu.Show(lblUser, new Point(lblUser.Width - 120, lblUser.Height));
        top.Controls.Add(lblUser);

        Controls.Add(content); Controls.Add(top); Controls.Add(sidebar);
        Go("tongquan");
    }

    void Go(string key)
    {
        foreach (var kv in menuBtns) kv.Value.BackColor = kv.Key == key ? Theme.TealLight : Theme.Navy;
        content.SuspendLayout();
        foreach (var c in content.Controls.Cast<Control>().ToArray()) { content.Controls.Remove(c); c.Dispose(); }
        var uc = makers[key]();
        uc.Dock = DockStyle.Fill;
        if (uc is UCTaiKhoan tk) tk.Changed += RefreshBadge;
        content.Controls.Add(uc);
        content.ResumeLayout();
        RefreshBadge();
    }

    // Hiện số tài khoản đang chờ duyệt cạnh menu "Tài khoản"
    void RefreshBadge()
    {
        if (!menuBtns.TryGetValue("taikhoan", out var b)) return;
        try
        {
            int n = TaiKhoanBLL.PendingCount();
            b.Text = menuText["taikhoan"] + (n > 0 ? $"  ({n})" : "");
        }
        catch { }
    }
}
