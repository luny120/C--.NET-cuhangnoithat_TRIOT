namespace TRIOT.GUI;

partial class FormRegister
{
    private System.ComponentModel.IContainer components = null;
    private Panel panelLeft;
    private Label lblLeftSub;
    private Label lblLeftTitle;
    private Label lblLeftIcon;
    private Panel panelRight;
    private Label lblTitle;
    private Label lblNote;
    private Label lblName;
    private Label lblUser;
    private Label lblEmail;
    private Label lblPass;
    private Label lblConfirm;
    private TextBox txtName;
    private TextBox txtUser;
    private TextBox txtEmail;
    private TextBox txtPass;
    private TextBox txtConfirm;
    private Button btnSave;
    private Button btnReset;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        panelLeft = new Panel();
        lblLeftSub = new Label();
        lblLeftTitle = new Label();
        lblLeftIcon = new Label();
        panelRight = new Panel();
        lblTitle = new Label();
        lblNote = new Label();
        lblName = new Label();
        lblUser = new Label();
        lblEmail = new Label();
        lblPass = new Label();
        lblConfirm = new Label();
        txtName = new TextBox();
        txtUser = new TextBox();
        txtEmail = new TextBox();
        txtPass = new TextBox();
        txtConfirm = new TextBox();
        btnSave = new Button();
        btnReset = new Button();
        panelLeft.SuspendLayout();
        panelRight.SuspendLayout();
        SuspendLayout();

        // panelLeft
        panelLeft.BackColor = Color.FromArgb(15, 40, 66);
        panelLeft.Controls.Add(lblLeftIcon);
        panelLeft.Controls.Add(lblLeftTitle);
        panelLeft.Controls.Add(lblLeftSub);
        panelLeft.Dock = DockStyle.Left;
        panelLeft.Size = new Size(260, 520);

        lblLeftIcon.Font = new Font("Segoe UI Emoji", 40F);
        lblLeftIcon.ForeColor = Color.White;
        lblLeftIcon.Location = new Point(10, 120);
        lblLeftIcon.Size = new Size(240, 85);
        lblLeftIcon.Text = "🏠";
        lblLeftIcon.TextAlign = ContentAlignment.MiddleCenter;

        lblLeftTitle.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
        lblLeftTitle.ForeColor = Color.White;
        lblLeftTitle.Location = new Point(10, 210);
        lblLeftTitle.Size = new Size(240, 56);
        lblLeftTitle.Text = "TRIOT";
        lblLeftTitle.TextAlign = ContentAlignment.MiddleCenter;

        lblLeftSub.ForeColor = Color.White;
        lblLeftSub.Location = new Point(10, 272);
        lblLeftSub.Size = new Size(240, 36);
        lblLeftSub.Text = "Tạo tài khoản mới";
        lblLeftSub.TextAlign = ContentAlignment.MiddleCenter;

        // panelRight
        panelRight.Controls.Add(lblTitle);
        panelRight.Controls.Add(lblNote);
        panelRight.Controls.Add(lblName);
        panelRight.Controls.Add(txtName);
        panelRight.Controls.Add(lblUser);
        panelRight.Controls.Add(txtUser);
        panelRight.Controls.Add(lblEmail);
        panelRight.Controls.Add(txtEmail);
        panelRight.Controls.Add(lblPass);
        panelRight.Controls.Add(txtPass);
        panelRight.Controls.Add(lblConfirm);
        panelRight.Controls.Add(txtConfirm);
        panelRight.Controls.Add(btnSave);
        panelRight.Controls.Add(btnReset);
        panelRight.Dock = DockStyle.Fill;

        lblTitle.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(15, 40, 66);
        lblTitle.Location = new Point(40, 24);
        lblTitle.Size = new Size(480, 40);
        lblTitle.Text = "👤  ĐĂNG KÝ TÀI KHOẢN";

        lblNote.Font = new Font("Segoe UI", 9.5F);
        lblNote.ForeColor = Color.DimGray;
        lblNote.Location = new Point(40, 64);
        lblNote.Size = new Size(500, 44);
        lblNote.Text = "Tài khoản nhân viên cần được quản lý duyệt trước khi sử dụng.\nKết quả sẽ được gửi về Gmail bạn đăng ký.";

        lblName.Location = new Point(40, 126); lblName.Size = new Size(170, 24); lblName.Text = "Họ và tên:";
        txtName.Location = new Point(215, 120); txtName.Size = new Size(300, 30);

        lblUser.Location = new Point(40, 178); lblUser.Size = new Size(170, 24); lblUser.Text = "Tên đăng nhập:";
        txtUser.Location = new Point(215, 172); txtUser.Size = new Size(300, 30);

        lblEmail.Location = new Point(40, 230); lblEmail.Size = new Size(170, 24); lblEmail.Text = "Gmail:";
        txtEmail.Location = new Point(215, 224); txtEmail.Size = new Size(300, 30); txtEmail.PlaceholderText = "tenban@gmail.com";

        lblPass.Location = new Point(40, 282); lblPass.Size = new Size(170, 24); lblPass.Text = "Mật khẩu:";
        txtPass.Location = new Point(215, 276); txtPass.Size = new Size(300, 30); txtPass.UseSystemPasswordChar = true;

        lblConfirm.Location = new Point(40, 334); lblConfirm.Size = new Size(170, 24); lblConfirm.Text = "Xác nhận mật khẩu:";
        txtConfirm.Location = new Point(215, 328); txtConfirm.Size = new Size(300, 30); txtConfirm.UseSystemPasswordChar = true;

        // btnSave
        btnSave.AutoSize = true;
        btnSave.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnSave.BackColor = Color.FromArgb(18, 130, 143);
        btnSave.Cursor = Cursors.Hand;
        btnSave.FlatAppearance.BorderSize = 0;
        btnSave.FlatStyle = FlatStyle.Flat;
        btnSave.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnSave.ForeColor = Color.White;
        btnSave.Location = new Point(215, 395);
        btnSave.MinimumSize = new Size(84, 34);
        btnSave.Text = "📨  Gửi đăng ký";
        btnSave.UseVisualStyleBackColor = false;
        btnSave.Click += btnSave_Click;

        // btnReset
        btnReset.AutoSize = true;
        btnReset.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnReset.BackColor = Color.White;
        btnReset.Cursor = Cursors.Hand;
        btnReset.FlatAppearance.BorderColor = Color.FromArgb(210, 214, 220);
        btnReset.FlatAppearance.BorderSize = 1;
        btnReset.FlatStyle = FlatStyle.Flat;
        btnReset.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnReset.ForeColor = Color.FromArgb(15, 40, 66);
        btnReset.Location = new Point(375, 395);
        btnReset.MinimumSize = new Size(84, 34);
        btnReset.Text = "⟳  Làm mới";
        btnReset.UseVisualStyleBackColor = false;
        btnReset.Click += btnReset_Click;

        // FormRegister
        AcceptButton = btnSave;
        BackColor = Color.White;
        ClientSize = new Size(820, 520);
        Controls.Add(panelRight);
        Controls.Add(panelLeft);
        Font = new Font("Segoe UI", 10.5F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "TRIOT - Đăng ký tài khoản nhân viên";
        panelLeft.ResumeLayout(false);
        panelRight.ResumeLayout(false);
        panelRight.PerformLayout();
        ResumeLayout(false);
    }
}
