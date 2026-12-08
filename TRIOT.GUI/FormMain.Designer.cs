namespace TRIOT.GUI;

partial class FormMain
{
    private System.ComponentModel.IContainer components = null;
    private Panel content;
    private Panel sidebar;
    private Panel logo;
    private Label lblLogoText;
    private Label lblLogoIcon;
    private Button btnTongQuan;
    private Button btnNhanVien;
    private Button btnKhachHang;
    private Button btnHangHoa;
    private Button btnDonHang;
    private Button btnKho;
    private Button btnDoanhThu;
    private Button btnTaiKhoan;
    private Panel top;
    private Label lblUser;
    private ContextMenuStrip userMenu;
    private ToolStripMenuItem mnuLogout;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        content = new Panel();
        sidebar = new Panel();
        logo = new Panel();
        lblLogoIcon = new Label();
        lblLogoText = new Label();
        btnTongQuan = new Button();
        btnNhanVien = new Button();
        btnKhachHang = new Button();
        btnHangHoa = new Button();
        btnDonHang = new Button();
        btnKho = new Button();
        btnDoanhThu = new Button();
        btnTaiKhoan = new Button();
        top = new Panel();
        lblUser = new Label();
        userMenu = new ContextMenuStrip(components);
        mnuLogout = new ToolStripMenuItem();
        sidebar.SuspendLayout();
        logo.SuspendLayout();
        top.SuspendLayout();
        userMenu.SuspendLayout();
        SuspendLayout();

        // content
        content.BackColor = Color.White;
        content.Dock = DockStyle.Fill;

        // sidebar (thêm các nút Dock.Top theo thứ tự ngược để hiển thị đúng từ trên xuống)
        sidebar.BackColor = Color.FromArgb(15, 40, 66);
        sidebar.Controls.Add(btnTaiKhoan);
        sidebar.Controls.Add(btnDoanhThu);
        sidebar.Controls.Add(btnKho);
        sidebar.Controls.Add(btnDonHang);
        sidebar.Controls.Add(btnHangHoa);
        sidebar.Controls.Add(btnKhachHang);
        sidebar.Controls.Add(btnNhanVien);
        sidebar.Controls.Add(btnTongQuan);
        sidebar.Controls.Add(logo);
        sidebar.Dock = DockStyle.Left;
        sidebar.Width = 210;

        // logo (dùng Location & Size để icon và chữ TRIOT tách biệt, kéo thả tự do trên Designer)
        logo.Controls.Add(lblLogoIcon);
        logo.Controls.Add(lblLogoText);
        logo.Dock = DockStyle.Top;
        logo.Height = 175;

        lblLogoIcon.Font = new Font("Segoe UI Emoji", 34F);
        lblLogoIcon.ForeColor = Color.White;
        lblLogoIcon.Location = new Point(10, 18);
        lblLogoIcon.Size = new Size(190, 82);
        lblLogoIcon.Text = "🏠";
        lblLogoIcon.TextAlign = ContentAlignment.MiddleCenter;

        lblLogoText.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        lblLogoText.ForeColor = Color.White;
        lblLogoText.Location = new Point(10, 108);
        lblLogoText.Size = new Size(190, 48);
        lblLogoText.Text = "TRIOT";
        lblLogoText.TextAlign = ContentAlignment.MiddleCenter;

        // btnTongQuan
        btnTongQuan.BackColor = Color.FromArgb(26, 156, 168);
        btnTongQuan.Cursor = Cursors.Hand;
        btnTongQuan.Dock = DockStyle.Top;
        btnTongQuan.FlatAppearance.BorderSize = 0;
        btnTongQuan.FlatStyle = FlatStyle.Flat;
        btnTongQuan.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        btnTongQuan.ForeColor = Color.White;
        btnTongQuan.Height = 48;
        btnTongQuan.Padding = new Padding(10, 0, 0, 0);
        btnTongQuan.Text = "   🏠   Tổng quan";
        btnTongQuan.TextAlign = ContentAlignment.MiddleLeft;
        btnTongQuan.UseVisualStyleBackColor = false;
        btnTongQuan.Click += btnTongQuan_Click;

        // btnNhanVien
        btnNhanVien.BackColor = Color.FromArgb(15, 40, 66);
        btnNhanVien.Cursor = Cursors.Hand;
        btnNhanVien.Dock = DockStyle.Top;
        btnNhanVien.FlatAppearance.BorderSize = 0;
        btnNhanVien.FlatStyle = FlatStyle.Flat;
        btnNhanVien.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        btnNhanVien.ForeColor = Color.White;
        btnNhanVien.Height = 48;
        btnNhanVien.Padding = new Padding(10, 0, 0, 0);
        btnNhanVien.Text = "   👥   Nhân viên";
        btnNhanVien.TextAlign = ContentAlignment.MiddleLeft;
        btnNhanVien.UseVisualStyleBackColor = false;
        btnNhanVien.Click += btnNhanVien_Click;

        // btnKhachHang
        btnKhachHang.BackColor = Color.FromArgb(15, 40, 66);
        btnKhachHang.Cursor = Cursors.Hand;
        btnKhachHang.Dock = DockStyle.Top;
        btnKhachHang.FlatAppearance.BorderSize = 0;
        btnKhachHang.FlatStyle = FlatStyle.Flat;
        btnKhachHang.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        btnKhachHang.ForeColor = Color.White;
        btnKhachHang.Height = 48;
        btnKhachHang.Padding = new Padding(10, 0, 0, 0);
        btnKhachHang.Text = "   👤   Khách hàng";
        btnKhachHang.TextAlign = ContentAlignment.MiddleLeft;
        btnKhachHang.UseVisualStyleBackColor = false;
        btnKhachHang.Click += btnKhachHang_Click;

        // btnHangHoa
        btnHangHoa.BackColor = Color.FromArgb(15, 40, 66);
        btnHangHoa.Cursor = Cursors.Hand;
        btnHangHoa.Dock = DockStyle.Top;
        btnHangHoa.FlatAppearance.BorderSize = 0;
        btnHangHoa.FlatStyle = FlatStyle.Flat;
        btnHangHoa.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        btnHangHoa.ForeColor = Color.White;
        btnHangHoa.Height = 48;
        btnHangHoa.Padding = new Padding(10, 0, 0, 0);
        btnHangHoa.Text = "   📦   Hàng hóa";
        btnHangHoa.TextAlign = ContentAlignment.MiddleLeft;
        btnHangHoa.UseVisualStyleBackColor = false;
        btnHangHoa.Click += btnHangHoa_Click;

        // btnDonHang
        btnDonHang.BackColor = Color.FromArgb(15, 40, 66);
        btnDonHang.Cursor = Cursors.Hand;
        btnDonHang.Dock = DockStyle.Top;
        btnDonHang.FlatAppearance.BorderSize = 0;
        btnDonHang.FlatStyle = FlatStyle.Flat;
        btnDonHang.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        btnDonHang.ForeColor = Color.White;
        btnDonHang.Height = 48;
        btnDonHang.Padding = new Padding(10, 0, 0, 0);
        btnDonHang.Text = "   🛒   Đơn hàng";
        btnDonHang.TextAlign = ContentAlignment.MiddleLeft;
        btnDonHang.UseVisualStyleBackColor = false;
        btnDonHang.Click += btnDonHang_Click;

        // btnKho
        btnKho.BackColor = Color.FromArgb(15, 40, 66);
        btnKho.Cursor = Cursors.Hand;
        btnKho.Dock = DockStyle.Top;
        btnKho.FlatAppearance.BorderSize = 0;
        btnKho.FlatStyle = FlatStyle.Flat;
        btnKho.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        btnKho.ForeColor = Color.White;
        btnKho.Height = 48;
        btnKho.Padding = new Padding(10, 0, 0, 0);
        btnKho.Text = "   🏬   Kho hàng";
        btnKho.TextAlign = ContentAlignment.MiddleLeft;
        btnKho.UseVisualStyleBackColor = false;
        btnKho.Click += btnKho_Click;

        // btnDoanhThu
        btnDoanhThu.BackColor = Color.FromArgb(15, 40, 66);
        btnDoanhThu.Cursor = Cursors.Hand;
        btnDoanhThu.Dock = DockStyle.Top;
        btnDoanhThu.FlatAppearance.BorderSize = 0;
        btnDoanhThu.FlatStyle = FlatStyle.Flat;
        btnDoanhThu.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        btnDoanhThu.ForeColor = Color.White;
        btnDoanhThu.Height = 48;
        btnDoanhThu.Padding = new Padding(10, 0, 0, 0);
        btnDoanhThu.Text = "   📊   Doanh thu";
        btnDoanhThu.TextAlign = ContentAlignment.MiddleLeft;
        btnDoanhThu.UseVisualStyleBackColor = false;
        btnDoanhThu.Click += btnDoanhThu_Click;

        // btnTaiKhoan
        btnTaiKhoan.BackColor = Color.FromArgb(15, 40, 66);
        btnTaiKhoan.Cursor = Cursors.Hand;
        btnTaiKhoan.Dock = DockStyle.Top;
        btnTaiKhoan.FlatAppearance.BorderSize = 0;
        btnTaiKhoan.FlatStyle = FlatStyle.Flat;
        btnTaiKhoan.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        btnTaiKhoan.ForeColor = Color.White;
        btnTaiKhoan.Height = 48;
        btnTaiKhoan.Padding = new Padding(10, 0, 0, 0);
        btnTaiKhoan.Text = "   ✅   Tài khoản";
        btnTaiKhoan.TextAlign = ContentAlignment.MiddleLeft;
        btnTaiKhoan.UseVisualStyleBackColor = false;
        btnTaiKhoan.Click += btnTaiKhoan_Click;

        // top
        top.BackColor = Color.FromArgb(240, 242, 245);
        top.Controls.Add(lblUser);
        top.Dock = DockStyle.Top;
        top.Height = 46;

        // lblUser
        lblUser.Cursor = Cursors.Hand;
        lblUser.Dock = DockStyle.Right;
        lblUser.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblUser.Padding = new Padding(0, 0, 14, 0);
        lblUser.Text = "👤  Người dùng  ▾";
        lblUser.TextAlign = ContentAlignment.MiddleRight;
        lblUser.Width = 330;
        lblUser.Click += lblUser_Click;

        // userMenu
        userMenu.Items.AddRange(new ToolStripItem[] { mnuLogout });
        mnuLogout.Text = "Đăng xuất";
        mnuLogout.Click += mnuLogout_Click;

        // FormMain
        BackColor = Color.White;
        ClientSize = new Size(1240, 740);
        Controls.Add(content);
        Controls.Add(top);
        Controls.Add(sidebar);
        Font = new Font("Segoe UI", 10F);
        MinimumSize = new Size(1150, 660);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "TRIOT - Quản lý cửa hàng đồ nội thất";
        sidebar.ResumeLayout(false);
        logo.ResumeLayout(false);
        top.ResumeLayout(false);
        userMenu.ResumeLayout(false);
        ResumeLayout(false);
    }
}
