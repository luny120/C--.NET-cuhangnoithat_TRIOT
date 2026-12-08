namespace TRIOT.GUI;

partial class UCNhanVien
{
    private System.ComponentModel.IContainer components = null;
    private DataGridViewTextBoxColumn colMaNV;
    private DataGridViewTextBoxColumn colHoTen;
    private DataGridViewTextBoxColumn colSDT;
    private DataGridViewTextBoxColumn colChucVu;
    private DataGridViewTextBoxColumn colLuong;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        colMaNV = new DataGridViewTextBoxColumn();
        colHoTen = new DataGridViewTextBoxColumn();
        colSDT = new DataGridViewTextBoxColumn();
        colChucVu = new DataGridViewTextBoxColumn();
        colLuong = new DataGridViewTextBoxColumn();
        ((ISupportInitialize)Grid).BeginInit();
        SuspendLayout();

        LblTitle.Text = "👥  Quản lý nhân viên";
        TxtSearch.PlaceholderText = "Tìm kiếm theo tên, SĐT...";

        Grid.AllowUserToAddRows = false;
        Grid.AllowUserToDeleteRows = false;
        Grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        Grid.BackgroundColor = Color.White;
        Grid.BorderStyle = BorderStyle.None;
        Grid.ColumnHeadersHeight = 38;
        Grid.Columns.AddRange(new DataGridViewColumn[] { colMaNV, colHoTen, colSDT, colChucVu, colLuong });
        Grid.ReadOnly = true;
        Grid.RowHeadersVisible = false;

        colMaNV.DataPropertyName = "MaNV";
        colMaNV.FillWeight = 100F;
        colMaNV.HeaderText = "Mã nhân viên";
        colMaNV.Name = "MaNV";

        colHoTen.DataPropertyName = "HoTen";
        colHoTen.FillWeight = 160F;
        colHoTen.HeaderText = "Họ tên";
        colHoTen.Name = "HoTen";

        colSDT.DataPropertyName = "SDT";
        colSDT.FillWeight = 120F;
        colSDT.HeaderText = "Số điện thoại";
        colSDT.Name = "SDT";

        colChucVu.DataPropertyName = "ChucVu";
        colChucVu.FillWeight = 100F;
        colChucVu.HeaderText = "Chức vụ";
        colChucVu.Name = "ChucVu";

        colLuong.DataPropertyName = "Luong";
        colLuong.FillWeight = 100F;
        colLuong.HeaderText = "Lương";
        colLuong.Name = "Luong";

        ((ISupportInitialize)Grid).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
