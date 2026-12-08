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
        Bar.SuspendLayout();
        SearchArea.SuspendLayout();
        SuspendLayout();
        // 
        // Bar
        // 
        Bar.Location = new Point(16, 54);
        Bar.Size = new Size(1238, 50);
        // 
        // SearchArea
        // 
        SearchArea.Size = new Size(836, 50);
        // 
        // TxtSearch
        // 
        TxtSearch.PlaceholderText = "Tìm theo tên, email...";
        TxtSearch.Size = new Size(380, 35);
        // 
        // BtnSearch
        // 
        BtnSearch.FlatAppearance.BorderSize = 0;
        BtnSearch.Location = new Point(388, 8);
        // 
        // LblTitle
        // 
        LblTitle.Location = new Point(16, 8);
        LblTitle.Size = new Size(1238, 46);
        LblTitle.Text = "✅  Duyệt tài khoản nhân viên";
        // 
        // cbFilter
        // 
        cbFilter.DropDownStyle = ComboBoxStyle.DropDownList;
        cbFilter.Font = new Font("Segoe UI", 10F);
        cbFilter.Items.AddRange(new object[] { "Tất cả", "Chờ duyệt", "Đã duyệt", "Từ chối", "Đã khóa" });
        cbFilter.Location = new Point(0, 0);
        cbFilter.Name = "cbFilter";
        cbFilter.Size = new Size(130, 36);
        cbFilter.TabIndex = 0;
        // 
        // btnLock
        // 
        btnLock.AutoSize = true;
        btnLock.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnLock.BackColor = Color.FromArgb(15, 40, 66);
        btnLock.Cursor = Cursors.Hand;
        btnLock.FlatAppearance.BorderSize = 0;
        btnLock.FlatStyle = FlatStyle.Flat;
        btnLock.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnLock.ForeColor = Color.White;
        btnLock.Location = new Point(192, 6);
        btnLock.Margin = new Padding(4, 0, 0, 0);
        btnLock.MinimumSize = new Size(84, 34);
        btnLock.Name = "btnLock";
        btnLock.Size = new Size(132, 35);
        btnLock.TabIndex = 4;
        btnLock.Text = "🔒 Khóa/Mở";
        btnLock.UseVisualStyleBackColor = false;
        btnLock.Click += btnLock_Click;
        // 
        // colTenDangNhap
        // 
        colTenDangNhap.DataPropertyName = "TenDangNhap";
        colTenDangNhap.FillWeight = 110F;
        colTenDangNhap.HeaderText = "Tên đăng nhập";
        colTenDangNhap.MinimumWidth = 8;
        colTenDangNhap.Name = "colTenDangNhap";
        colTenDangNhap.ReadOnly = true;
        colTenDangNhap.Width = 150;
        // 
        // colHoTen
        // 
        colHoTen.DataPropertyName = "HoTen";
        colHoTen.FillWeight = 130F;
        colHoTen.HeaderText = "Họ tên";
        colHoTen.MinimumWidth = 8;
        colHoTen.Name = "colHoTen";
        colHoTen.ReadOnly = true;
        colHoTen.Width = 150;
        // 
        // colEmail
        // 
        colEmail.DataPropertyName = "Email";
        colEmail.FillWeight = 170F;
        colEmail.HeaderText = "Email";
        colEmail.MinimumWidth = 8;
        colEmail.Name = "colEmail";
        colEmail.ReadOnly = true;
        colEmail.Width = 150;
        // 
        // colVaiTro
        // 
        colVaiTro.DataPropertyName = "VaiTro";
        colVaiTro.HeaderText = "Vai trò";
        colVaiTro.MinimumWidth = 8;
        colVaiTro.Name = "colVaiTro";
        colVaiTro.ReadOnly = true;
        colVaiTro.Width = 150;
        // 
        // colNgayTao
        // 
        colNgayTao.DataPropertyName = "NgayTao";
        colNgayTao.FillWeight = 120F;
        colNgayTao.HeaderText = "Ngày đăng ký";
        colNgayTao.MinimumWidth = 8;
        colNgayTao.Name = "colNgayTao";
        colNgayTao.ReadOnly = true;
        colNgayTao.Width = 150;
        // 
        // colTrangThai
        // 
        colTrangThai.DataPropertyName = "TrangThai";
        colTrangThai.HeaderText = "Trạng thái";
        colTrangThai.MinimumWidth = 8;
        colTrangThai.Name = "colTrangThai";
        colTrangThai.ReadOnly = true;
        colTrangThai.Width = 150;
        // 
        // UCTaiKhoan
        // 
        Name = "UCTaiKhoan";
        Size = new Size(1270, 719);
        Bar.ResumeLayout(false);
        Bar.PerformLayout();
        SearchArea.ResumeLayout(false);
        SearchArea.PerformLayout();
        ResumeLayout(false);
    }
}
