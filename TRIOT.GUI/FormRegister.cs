namespace TRIOT.GUI;

public partial class FormRegister : Form
{
    public FormRegister()
    {
        InitializeComponent();
    }

    private void btnSave_Click(object sender, EventArgs e)
    {
        try
        {
            AuthBLL.Register(txtName.Text, txtUser.Text, txtEmail.Text, txtPass.Text, txtConfirm.Text);
            Theme.Info("Đăng ký thành công!\nTài khoản đang chờ quản lý duyệt. Bạn sẽ nhận email thông báo khi được duyệt.");
            DialogResult = DialogResult.OK;
        }
        catch (Exception ex) { Theme.Error(ex.Message); }
    }

    private void btnReset_Click(object sender, EventArgs e)
    {
        txtName.Clear();
        txtUser.Clear();
        txtEmail.Clear();
        txtPass.Clear();
        txtConfirm.Clear();
        txtName.Focus();
    }
}
