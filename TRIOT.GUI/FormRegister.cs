namespace TRIOT.GUI;

public class FormRegister : Form
{
    readonly TextBox txtName = new(), txtUser = new(), txtEmail = new(), txtPass = new(), txtConfirm = new();

    public FormRegister()
    {
        Text = "TRIOT - Đăng ký tài khoản nhân viên";
        ClientSize = new Size(820, 520); FormBorderStyle = FormBorderStyle.FixedDialog; MaximizeBox = false; MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent; BackColor = Color.White; Font = Theme.F(10.5f);

        var left = new Panel { Dock = DockStyle.Left, Width = 260, BackColor = Theme.Navy, Padding = new Padding(10, 130, 10, 0) };
        left.Controls.Add(new Label { Text = "Tạo tài khoản mới", Dock = DockStyle.Top, Height = 36, ForeColor = Color.White, TextAlign = ContentAlignment.MiddleCenter });
        left.Controls.Add(new Label { Text = "TRIOT", Dock = DockStyle.Top, Height = 60, ForeColor = Color.White, Font = Theme.F(28, FontStyle.Bold), TextAlign = ContentAlignment.MiddleCenter });
        left.Controls.Add(new Label { Text = "🏠", Dock = DockStyle.Top, Height = 80, ForeColor = Color.White, Font = Theme.Emoji(40), TextAlign = ContentAlignment.MiddleCenter });

        var right = new Panel { Dock = DockStyle.Fill };
        right.Controls.Add(new Label { Text = "👤  ĐĂNG KÝ TÀI KHOẢN", Left = 40, Top = 24, Width = 480, Height = 40, Font = Theme.F(17, FontStyle.Bold), ForeColor = Theme.Navy });
        right.Controls.Add(new Label
        {
            Text = "Tài khoản nhân viên cần được quản lý duyệt trước khi sử dụng.\nKết quả sẽ được gửi về Gmail bạn đăng ký.",
            Left = 40, Top = 64, Width = 500, Height = 44, ForeColor = Color.DimGray, Font = Theme.F(9.5f)
        });
        txtPass.UseSystemPasswordChar = true; txtConfirm.UseSystemPasswordChar = true;
        txtEmail.PlaceholderText = "tenban@gmail.com";

        var rows = new (string, Control)[]
        {
            ("Họ và tên:", txtName), ("Tên đăng nhập:", txtUser), ("Gmail:", txtEmail),
            ("Mật khẩu:", txtPass), ("Xác nhận mật khẩu:", txtConfirm)
        };
        int y = 120;
        foreach (var (text, c) in rows)
        {
            right.Controls.Add(new Label { Text = text, Left = 40, Top = y + 6, Width = 170 });
            c.SetBounds(215, y, 300, 30);
            right.Controls.Add(c);
            y += 52;
        }
        var save = Theme.Btn("📨  Gửi đăng ký", Theme.Teal); save.Location = new Point(215, y + 15);
        var reset = Theme.BtnOutline("⟳  Làm mới"); reset.Location = new Point(375, y + 15);
        save.Click += (s, e) => DoSave();
        reset.Click += (s, e) => { txtName.Clear(); txtUser.Clear(); txtEmail.Clear(); txtPass.Clear(); txtConfirm.Clear(); txtName.Focus(); };
        right.Controls.Add(save); right.Controls.Add(reset);

        Controls.Add(right); Controls.Add(left);
        AcceptButton = save;
    }

    void DoSave()
    {
        try
        {
            AuthBLL.Register(txtName.Text, txtUser.Text, txtEmail.Text, txtPass.Text, txtConfirm.Text);
            Theme.Info("Đăng ký thành công!\nTài khoản đang chờ quản lý duyệt. Bạn sẽ nhận email thông báo khi được duyệt.");
            DialogResult = DialogResult.OK;
        }
        catch (Exception ex) { Theme.Error(ex.Message); }
    }
}
