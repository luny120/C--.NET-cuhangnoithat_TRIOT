namespace TRIOT.GUI;

partial class FormLogin
{
    private System.ComponentModel.IContainer components = null;
    private Panel panelLeft;
    private Label lblBrandSub;
    private Label lblBrandTitle;
    private Label lblBrandIcon;
    private Panel panelRight;
    private Label lblTitle;
    private Label lblSubTitle;
    private IconInput txtUser;
    private IconInput txtPass;
    private ComboBox cbRole;
    private Button btnLogin;
    private LinkLabel linkRegister;
    private Label lblFooter;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        panelLeft = new Panel();
        lblBrandSub = new Label();
        lblBrandTitle = new Label();
        lblBrandIcon = new Label();
        panelRight = new Panel();
        lblTitle = new Label();
        lblSubTitle = new Label();
        txtUser = new IconInput();
        txtPass = new IconInput();
        cbRole = new ComboBox();
        btnLogin = new Button();
        linkRegister = new LinkLabel();
        lblFooter = new Label();
        panelLeft.SuspendLayout();
        panelRight.SuspendLayout();
        SuspendLayout();

        // panelLeft
        panelLeft.BackColor = Color.FromArgb(15, 40, 66);
        panelLeft.Controls.Add(lblBrandIcon);
        panelLeft.Controls.Add(lblBrandTitle);
        panelLeft.Controls.Add(lblBrandSub);
        panelLeft.Dock = DockStyle.Left;
        panelLeft.Location = new Point(0, 0);
        panelLeft.Size = new Size(340, 520);

        // lblBrandIcon
        lblBrandIcon.Font = new Font("Segoe UI Emoji", 46F);
        lblBrandIcon.ForeColor = Color.White;
        lblBrandIcon.Location = new Point(10, 115);
        lblBrandIcon.Size = new Size(320, 95);
        lblBrandIcon.Text = "🏠";
        lblBrandIcon.TextAlign = ContentAlignment.MiddleCenter;

        // lblBrandTitle
        lblBrandTitle.Font = new Font("Segoe UI", 30F, FontStyle.Bold);
        lblBrandTitle.ForeColor = Color.White;
        lblBrandTitle.Location = new Point(10, 215);
        lblBrandTitle.Size = new Size(320, 64);
        lblBrandTitle.Text = "TRIOT";
        lblBrandTitle.TextAlign = ContentAlignment.MiddleCenter;

        // lblBrandSub
        lblBrandSub.Font = new Font("Segoe UI", 11F);
        lblBrandSub.ForeColor = Color.White;
        lblBrandSub.Location = new Point(10, 285);
        lblBrandSub.Size = new Size(320, 40);
        lblBrandSub.Text = "Nội thất cho cuộc sống đẹp hơn";
        lblBrandSub.TextAlign = ContentAlignment.MiddleCenter;

        // panelRight
        panelRight.Controls.Add(lblTitle);
        panelRight.Controls.Add(lblSubTitle);
        panelRight.Controls.Add(txtUser);
        panelRight.Controls.Add(txtPass);
        panelRight.Controls.Add(cbRole);
        panelRight.Controls.Add(btnLogin);
        panelRight.Controls.Add(linkRegister);
        panelRight.Controls.Add(lblFooter);
        panelRight.Dock = DockStyle.Fill;
        panelRight.Location = new Point(340, 0);
        panelRight.Size = new Size(520, 520);

        // lblTitle
        lblTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
        lblTitle.Location = new Point(0, 56);
        lblTitle.Size = new Size(520, 46);
        lblTitle.Text = "ĐĂNG NHẬP";
        lblTitle.TextAlign = ContentAlignment.MiddleCenter;

        // lblSubTitle
        lblSubTitle.Font = new Font("Segoe UI", 10F);
        lblSubTitle.Location = new Point(0, 106);
        lblSubTitle.Size = new Size(520, 28);
        lblSubTitle.Text = "Hệ thống quản lý cửa hàng TRIOT";
        lblSubTitle.TextAlign = ContentAlignment.MiddleCenter;

        // txtUser
        txtUser.IconText = "👤";
        txtUser.IsPassword = false;
        txtUser.Location = new Point(70, 165);
        txtUser.Placeholder = "Tên đăng nhập";
        txtUser.Size = new Size(380, 40);

        // txtPass
        txtPass.IconText = "🔒";
        txtPass.IsPassword = true;
        txtPass.Location = new Point(70, 220);
        txtPass.Placeholder = "Mật khẩu";
        txtPass.Size = new Size(380, 40);

        // cbRole
        cbRole.DropDownStyle = ComboBoxStyle.DropDownList;
        cbRole.Font = new Font("Segoe UI", 11F);
        cbRole.Items.AddRange(new object[] { "Chọn vai trò", "Quản trị viên", "Nhân viên" });
        cbRole.Location = new Point(70, 276);
        cbRole.Size = new Size(380, 32);

        // btnLogin
        btnLogin.BackColor = Color.FromArgb(18, 130, 143);
        btnLogin.Cursor = Cursors.Hand;
        btnLogin.FlatAppearance.BorderSize = 0;
        btnLogin.FlatStyle = FlatStyle.Flat;
        btnLogin.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        btnLogin.ForeColor = Color.White;
        btnLogin.Location = new Point(70, 332);
        btnLogin.Size = new Size(380, 46);
        btnLogin.Text = "➜  Đăng nhập";
        btnLogin.UseVisualStyleBackColor = false;
        btnLogin.Click += btnLogin_Click;

        // linkRegister
        linkRegister.Location = new Point(0, 396);
        linkRegister.Size = new Size(520, 23);
        linkRegister.Text = "Chưa có tài khoản? Đăng ký";
        linkRegister.TextAlign = ContentAlignment.MiddleCenter;
        linkRegister.Click += linkRegister_Click;

        // lblFooter
        lblFooter.Font = new Font("Segoe UI", 8.5F);
        lblFooter.ForeColor = Color.Gray;
        lblFooter.Location = new Point(0, 480);
        lblFooter.Size = new Size(520, 23);
        lblFooter.Text = "© 2026 TRIOT. All rights reserved.";
        lblFooter.TextAlign = ContentAlignment.MiddleCenter;

        // FormLogin
        AcceptButton = btnLogin;
        BackColor = Color.White;
        ClientSize = new Size(860, 520);
        Controls.Add(panelRight);
        Controls.Add(panelLeft);
        Font = new Font("Segoe UI", 10F);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "TRIOT - Quản lý cửa hàng đồ nội thất";
        panelLeft.ResumeLayout(false);
        panelRight.ResumeLayout(false);
        ResumeLayout(false);
    }
}
