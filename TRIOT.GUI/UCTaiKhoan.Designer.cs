namespace TRIOT.GUI;

partial class UCTaiKhoan
{
    private System.ComponentModel.IContainer components = null;
    private ComboBox cbFilter;
    private Button btnLock;
    private DataGridViewTextBoxColumn colTenDangNhap;
    private DataGridViewTextBoxColumn colHoTen;
    private DataGridViewTextBoxColumn colEmail;
    private DataGridViewTextBoxColumn colVaiTro;
    private DataGridViewTextBoxColumn colNgayTao;
    private DataGridViewTextBoxColumn colTrangThai;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        cbFilter = new ComboBox();
        btnLock = new Button();
        colTenDangNhap = new DataGridViewTextBoxColumn();
        colHoTen = new DataGridViewTextBoxColumn();
        colEmail = new DataGridViewTextBoxColumn();
        colVaiTro = new DataGridViewTextBoxColumn();
        colNgayTao = new DataGridViewTextBoxColumn();
        colTrangThai = new DataGridViewTextBoxColumn();
        ((ISupportInitialize)Grid).BeginInit();
        SuspendLayout();

        LblTitle.Text = "✅  Duyệt tài khoản nhân viên";
        TxtSearch.PlaceholderText = "Tìm theo tên, email...";

        BtnAdd.Text = "✔ Duyệt";
        BtnEdit.Text = "✖ Từ chối";
        BtnEdit.BackColor = Color.FromArgb(243, 156, 54);
        BtnDel.Text = "🗑 Xóa";

        // cbFilter
        cbFilter.DropDownStyle = ComboBoxStyle.DropDownList;
        cbFilter.Font = new Font("Segoe UI", 10F);
        cbFilter.Items.AddRange(new object[] { "Tất cả", "Chờ duyệt", "Đã duyệt", "Từ chối", "Đã khóa" });
        cbFilter.Width = 130;

        // btnLock
        btnLock.AutoSize = true;
        btnLock.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnLock.BackColor = Color.FromArgb(15, 40, 66);
        btnLock.Cursor = Cursors.Hand;
        btnLock.FlatAppearance.BorderSize = 0;
        btnLock.FlatStyle = FlatStyle.Flat;
        btnLock.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnLock.ForeColor = Color.White;
        btnLock.Margin = new Padding(4, 0, 0, 0);
        btnLock.MinimumSize = new Size(84, 34);
        btnLock.Text = "🔒 Khóa/Mở";
        btnLock.UseVisualStyleBackColor = false;
        btnLock.Click += btnLock_Click;

        Actions.Controls.Add(btnLock);
        Actions.Controls.SetChildIndex(btnLock, 2);

        Grid.AllowUserToAddRows = false;
        Grid.AllowUserToDeleteRows = false;
        Grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        Grid.BackgroundColor = Color.White;
        Grid.BorderStyle = BorderStyle.None;
        Grid.ColumnHeadersHeight = 38;
        Grid.Columns.AddRange(new DataGridViewColumn[] { colTenDangNhap, colHoTen, colEmail, colVaiTro, colNgayTao, colTrangThai });
        Grid.ReadOnly = true;
        Grid.RowHeadersVisible = false;

        colTenDangNhap.DataPropertyName = "TenDangNhap";
        colTenDangNhap.FillWeight = 110F;
        colTenDangNhap.HeaderText = "Tên đăng nhập";
        colTenDangNhap.Name = "TenDangNhap";

        colHoTen.DataPropertyName = "HoTen";
        colHoTen.FillWeight = 130F;
        colHoTen.HeaderText = "Họ tên";
        colHoTen.Name = "HoTen";

        colEmail.DataPropertyName = "Email";
        colEmail.FillWeight = 170F;
        colEmail.HeaderText = "Email";
        colEmail.Name = "Email";

        colVaiTro.DataPropertyName = "VaiTro";
        colVaiTro.FillWeight = 100F;
        colVaiTro.HeaderText = "Vai trò";
        colVaiTro.Name = "VaiTro";

        colNgayTao.DataPropertyName = "NgayTao";
        colNgayTao.FillWeight = 120F;
        colNgayTao.HeaderText = "Ngày đăng ký";
        colNgayTao.Name = "NgayTao";

        colTrangThai.DataPropertyName = "TrangThai";
        colTrangThai.FillWeight = 100F;
        colTrangThai.HeaderText = "Trạng thái";
        colTrangThai.Name = "TrangThai";

        ((ISupportInitialize)Grid).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
