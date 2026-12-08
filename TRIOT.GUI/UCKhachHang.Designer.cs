namespace TRIOT.GUI;

partial class UCKhachHang
{
    private System.ComponentModel.IContainer components = null;
    private Button btnToggle;
    private DataGridViewTextBoxColumn colMaKH;
    private DataGridViewTextBoxColumn colHoTen;
    private DataGridViewTextBoxColumn colSDT;
    private DataGridViewTextBoxColumn colEmail;
    private DataGridViewTextBoxColumn colHang;
    private DataGridViewTextBoxColumn colTrangThai;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        btnToggle = new Button();
        colMaKH = new DataGridViewTextBoxColumn();
        colHoTen = new DataGridViewTextBoxColumn();
        colSDT = new DataGridViewTextBoxColumn();
        colEmail = new DataGridViewTextBoxColumn();
        colHang = new DataGridViewTextBoxColumn();
        colTrangThai = new DataGridViewTextBoxColumn();
        ((ISupportInitialize)Grid).BeginInit();
        SuspendLayout();

        LblTitle.Text = "👤  Quản lý khách hàng";
        TxtSearch.PlaceholderText = "Tìm kiếm theo tên, SĐT...";

        // btnToggle
        btnToggle.AutoSize = true;
        btnToggle.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnToggle.BackColor = Color.FromArgb(15, 40, 66);
        btnToggle.Cursor = Cursors.Hand;
        btnToggle.FlatAppearance.BorderSize = 0;
        btnToggle.FlatStyle = FlatStyle.Flat;
        btnToggle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnToggle.ForeColor = Color.White;
        btnToggle.Margin = new Padding(4, 0, 0, 0);
        btnToggle.MinimumSize = new Size(84, 34);
        btnToggle.Text = "⏸ Ngừng HĐ";
        btnToggle.UseVisualStyleBackColor = false;
        btnToggle.Click += btnToggle_Click;

        Actions.Controls.Add(btnToggle);
        Actions.Controls.SetChildIndex(btnToggle, 2);

        Grid.AllowUserToAddRows = false;
        Grid.AllowUserToDeleteRows = false;
        Grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        Grid.BackgroundColor = Color.White;
        Grid.BorderStyle = BorderStyle.None;
        Grid.ColumnHeadersHeight = 38;
        Grid.Columns.AddRange(new DataGridViewColumn[] { colMaKH, colHoTen, colSDT, colEmail, colHang, colTrangThai });
        Grid.ReadOnly = true;
        Grid.RowHeadersVisible = false;

        colMaKH.DataPropertyName = "MaKH";
        colMaKH.FillWeight = 100F;
        colMaKH.HeaderText = "Mã khách hàng";
        colMaKH.Name = "MaKH";

        colHoTen.DataPropertyName = "HoTen";
        colHoTen.FillWeight = 140F;
        colHoTen.HeaderText = "Họ tên";
        colHoTen.Name = "HoTen";

        colSDT.DataPropertyName = "SDT";
        colSDT.FillWeight = 110F;
        colSDT.HeaderText = "Số điện thoại";
        colSDT.Name = "SDT";

        colEmail.DataPropertyName = "Email";
        colEmail.FillWeight = 170F;
        colEmail.HeaderText = "Email";
        colEmail.Name = "Email";

        colHang.DataPropertyName = "HangThanhVien";
        colHang.FillWeight = 110F;
        colHang.HeaderText = "Hạng thành viên";
        colHang.Name = "HangThanhVien";

        colTrangThai.DataPropertyName = "TrangThai";
        colTrangThai.FillWeight = 110F;
        colTrangThai.HeaderText = "Trạng thái";
        colTrangThai.Name = "TrangThai";

        ((ISupportInitialize)Grid).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
