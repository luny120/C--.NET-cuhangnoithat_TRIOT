namespace TRIOT.GUI;

public class FormLogin : Form
{
    public TaiKhoanDTO Account { get; private set; }
    readonly IconInput txtUser = new("👤", "Tên đăng nhập");
    readonly IconInput txtPass = new("🔒", "Mật khẩu", true);
    readonly ComboBox cbRole = new() { DropDownStyle = ComboBoxStyle.DropDownList, Font = Theme.F(11) };

    public FormLogin()
    {
        Text = "TRIOT - Quản lý cửa hàng đồ nội thất";
        ClientSize = new Size(860, 520); FormBorderStyle = FormBorderStyle.FixedSingle; MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen; BackColor = Color.White; Font = Theme.F(10);

        var left = new Panel { Dock = DockStyle.Left, Width = 340, BackColor = Theme.Navy, Padding = new Padding(10, 130, 10, 0) };
        left.Controls.Add(new Label { Text = "Nội thất cho cuộc sống đẹp hơn", Dock = DockStyle.Top, Height = 40, ForeColor = Color.White, Font = Theme.F(11), TextAlign = ContentAlignment.MiddleCenter });
        left.Controls.Add(new Label { Text = "TRIOT", Dock = DockStyle.Top, Height = 64, ForeColor = Color.White, Font = Theme.F(32, FontStyle.Bold), TextAlign = ContentAlignment.MiddleCenter });
        left.Controls.Add(new Label { Text = "🏠", Dock = DockStyle.Top, Height = 90, ForeColor = Color.White, Font = Theme.Emoji(48), TextAlign = ContentAlignment.MiddleCenter });

        var right = new Panel { Dock = DockStyle.Fill };
        const int x = 70, w = 380;
        right.Controls.Add(new Label { Text = "ĐĂNG NHẬP", Left = 0, Top = 56, Width = 520, Height = 46, Font = Theme.F(22, FontStyle.Bold), TextAlign = ContentAlignment.MiddleCenter });
        right.Controls.Add(new Label { Text = "Hệ thống quản lý cửa hàng TRIOT", Left = 0, Top = 106, Width = 520, Height = 28, TextAlign = ContentAlignment.MiddleCenter });
        txtUser.SetBounds(x, 165, w, 40); txtPass.SetBounds(x, 220, w, 40);
        cbRole.SetBounds(x, 276, w, 32);
        cbRole.Items.AddRange(new object[] { "Chọn vai trò", Roles.Admin, Roles.NhanVien });
        cbRole.SelectedIndex = 0;
        var btn = Theme.Btn("➜  Đăng nhập", Theme.Teal);
        btn.AutoSize = false; btn.SetBounds(x, 332, w, 46); btn.Font = Theme.F(12, FontStyle.Bold);
        btn.Click += (s, e) => DoLogin();
        var link = new LinkLabel { Text = "Chưa có tài khoản? Đăng ký", Left = 0, Top = 396, Width = 520, TextAlign = ContentAlignment.MiddleCenter };
        link.Click += (s, e) => { using var f = new FormRegister(); f.ShowDialog(this); };
        var foot = new Label { Text = "© 2026 TRIOT. All rights reserved.", Left = 0, Top = 480, Width = 520, ForeColor = Color.Gray, Font = Theme.F(8.5f), TextAlign = ContentAlignment.MiddleCenter };
        right.Controls.AddRange(new Control[] { txtUser, txtPass, cbRole, btn, link, foot });

        Controls.Add(right); Controls.Add(left);
        AcceptButton = btn;
    }

    void DoLogin()
    {
        try
        {
            Account = AuthBLL.Login(txtUser.Text, txtPass.Text, cbRole.Text);
            DialogResult = DialogResult.OK;
        }
        catch (Exception ex)
        {
            Theme.Error(ex.Message);
            txtPass.Box.Clear(); txtPass.Box.Focus();
        }
    }
}
