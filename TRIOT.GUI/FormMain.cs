namespace TRIOT.GUI;

public partial class FormMain : Form
{
    public bool LoggedOut { get; private set; }
    readonly TaiKhoanDTO acc;
    readonly bool admin;
    readonly string taiKhoanBaseText;
    readonly Dictionary<string, Button> menuBtns = new();
    readonly Dictionary<string, Func<Control>> makers = new();

    public FormMain()
    {
        InitializeComponent();
        taiKhoanBaseText = btnTaiKhoan.Text;
    }

    public FormMain(TaiKhoanDTO acc) : this()
    {
        this.acc = acc;
        admin = acc.VaiTro == Roles.Admin;
        lblUser.Text = $"👤  {acc.HoTen}  ({acc.VaiTro})  ▾";

        // Phân quyền hiển thị menu (Nhân viên chỉ thấy các chức năng được cấp)
        btnNhanVien.Visible = admin;
        btnDoanhThu.Visible = admin;
        btnTaiKhoan.Visible = admin;

        menuBtns["tongquan"] = btnTongQuan;
        menuBtns["nhanvien"] = btnNhanVien;
        menuBtns["khachhang"] = btnKhachHang;
        menuBtns["hanghoa"] = btnHangHoa;
        menuBtns["donhang"] = btnDonHang;
        menuBtns["kho"] = btnKho;
        menuBtns["doanhthu"] = btnDoanhThu;
        menuBtns["taikhoan"] = btnTaiKhoan;

        makers["tongquan"] = () => new UCDashboard(admin, () => Go("donhang"));
        makers["nhanvien"] = () => new UCNhanVien();
        makers["khachhang"] = () => new UCKhachHang(admin);
        makers["hanghoa"] = () => new UCHangHoa(admin);
        makers["donhang"] = () => new UCDonHang();
        makers["kho"] = () => new UCKho();
        makers["doanhthu"] = () => new UCDoanhThu();
        makers["taikhoan"] = () => new UCTaiKhoan();

        Go("tongquan");
    }

    private void btnTongQuan_Click(object sender, EventArgs e) => Go("tongquan");
    private void btnNhanVien_Click(object sender, EventArgs e) => Go("nhanvien");
    private void btnKhachHang_Click(object sender, EventArgs e) => Go("khachhang");
    private void btnHangHoa_Click(object sender, EventArgs e) => Go("hanghoa");
    private void btnDonHang_Click(object sender, EventArgs e) => Go("donhang");
    private void btnKho_Click(object sender, EventArgs e) => Go("kho");
    private void btnDoanhThu_Click(object sender, EventArgs e) => Go("doanhthu");
    private void btnTaiKhoan_Click(object sender, EventArgs e) => Go("taikhoan");

    private void lblUser_Click(object sender, EventArgs e) =>
        userMenu.Show(lblUser, new Point(lblUser.Width - 120, lblUser.Height));

    private void mnuLogout_Click(object sender, EventArgs e)
    {
        LoggedOut = true;
        Close();
    }

    void Go(string key)
    {
        if (!makers.ContainsKey(key)) return;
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

    void RefreshBadge()
    {
        if (!admin) return;
        try
        {
            int n = TaiKhoanBLL.PendingCount();
            btnTaiKhoan.Text = taiKhoanBaseText + (n > 0 ? $"  ({n})" : "");
        }
        catch { }
    }
}
