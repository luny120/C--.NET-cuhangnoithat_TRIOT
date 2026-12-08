namespace TRIOT.GUI;

public partial class FormLogin : Form
{
    public TaiKhoanDTO Account { get; private set; }

    public FormLogin()
    {
        InitializeComponent();
        cbRole.Items.Clear();
        cbRole.Items.AddRange(new object[] { "Chọn vai trò", Roles.Admin, Roles.NhanVien });
        cbRole.SelectedIndex = 0;
    }

    private void btnLogin_Click(object sender, EventArgs e)
    {
        try
        {
            Account = AuthBLL.Login(txtUser.Text, txtPass.Text, cbRole.Text);
            DialogResult = DialogResult.OK;
        }
        catch (Exception ex)
        {
            Theme.Error(ex.Message);
            txtPass.Box.Clear();
            txtPass.Box.Focus();
        }
    }

    private void linkRegister_Click(object sender, EventArgs e)
    {
        using var f = new FormRegister();
        f.ShowDialog(this);
    }
}
