namespace TRIOT.GUI;

partial class FormInput
{
    private System.ComponentModel.IContainer components = null;
    private Label lblTitle;
    private Button btnOk;
    private Button btnCancel;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblTitle = new Label();
        btnOk = new Button();
        btnCancel = new Button();
        SuspendLayout();

        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(15, 40, 66);
        lblTitle.Location = new Point(20, 14);
        lblTitle.Text = "Nhập thông tin";

        btnOk.AutoSize = true;
        btnOk.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnOk.BackColor = Color.FromArgb(18, 130, 143);
        btnOk.Cursor = Cursors.Hand;
        btnOk.FlatAppearance.BorderSize = 0;
        btnOk.FlatStyle = FlatStyle.Flat;
        btnOk.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnOk.ForeColor = Color.White;
        btnOk.Location = new Point(250, 70);
        btnOk.MinimumSize = new Size(84, 34);
        btnOk.Text = "💾 Lưu";
        btnOk.UseVisualStyleBackColor = false;
        btnOk.Click += btnOk_Click;

        btnCancel.AutoSize = true;
        btnCancel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnCancel.BackColor = Color.White;
        btnCancel.Cursor = Cursors.Hand;
        btnCancel.FlatAppearance.BorderColor = Color.FromArgb(210, 214, 220);
        btnCancel.FlatAppearance.BorderSize = 1;
        btnCancel.FlatStyle = FlatStyle.Flat;
        btnCancel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnCancel.ForeColor = Color.FromArgb(15, 40, 66);
        btnCancel.Location = new Point(350, 70);
        btnCancel.MinimumSize = new Size(84, 34);
        btnCancel.Text = "Hủy";
        btnCancel.UseVisualStyleBackColor = false;
        btnCancel.Click += btnCancel_Click;

        AcceptButton = btnOk;
        BackColor = Color.White;
        CancelButton = btnCancel;
        ClientSize = new Size(470, 124);
        Controls.Add(lblTitle);
        Controls.Add(btnOk);
        Controls.Add(btnCancel);
        Font = new Font("Segoe UI", 10F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Nhập thông tin";
        ResumeLayout(false);
        PerformLayout();
    }
}
