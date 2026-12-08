namespace TRIOT.GUI;

partial class UCKho
{
    private System.ComponentModel.IContainer components = null;
    private FlowLayoutPanel bottom;
    private Button btnXuat;
    private Button btnNhap;
    private DataGridViewTextBoxColumn colMaHang;
    private DataGridViewTextBoxColumn colTenHang;
    private DataGridViewTextBoxColumn colSoLuong;
    private DataGridViewTextBoxColumn colTrangThai;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        bottom = new FlowLayoutPanel();
        btnXuat = new Button();
        btnNhap = new Button();
        colMaHang = new DataGridViewTextBoxColumn();
        colTenHang = new DataGridViewTextBoxColumn();
        colSoLuong = new DataGridViewTextBoxColumn();
        colTrangThai = new DataGridViewTextBoxColumn();
        bottom.SuspendLayout();
        ((ISupportInitialize)Grid).BeginInit();
        SuspendLayout();

        LblTitle.Text = "🏬  Quản lý kho";
        TxtSearch.PlaceholderText = "Tìm kiếm theo tên hàng...";
        BtnAdd.Visible = false;
        BtnEdit.Visible = false;
        BtnDel.Visible = false;

        Grid.AllowUserToAddRows = false;
        Grid.AllowUserToDeleteRows = false;
        Grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        Grid.BackgroundColor = Color.White;
        Grid.BorderStyle = BorderStyle.None;
        Grid.ColumnHeadersHeight = 38;
        Grid.Columns.AddRange(new DataGridViewColumn[] { colMaHang, colTenHang, colSoLuong, colTrangThai });
        Grid.ReadOnly = true;
        Grid.RowHeadersVisible = false;

        colMaHang.DataPropertyName = "MaHang";
        colMaHang.FillWeight = 100F;
        colMaHang.HeaderText = "Mã hàng";
        colMaHang.Name = "MaHang";

        colTenHang.DataPropertyName = "TenHang";
        colTenHang.FillWeight = 200F;
        colTenHang.HeaderText = "Tên hàng";
        colTenHang.Name = "TenHang";

        colSoLuong.DataPropertyName = "SoLuong";
        colSoLuong.FillWeight = 100F;
        colSoLuong.HeaderText = "Số lượng tồn";
        colSoLuong.Name = "SoLuong";

        colTrangThai.DataPropertyName = "TrangThai";
        colTrangThai.FillWeight = 100F;
        colTrangThai.HeaderText = "Trạng thái";
        colTrangThai.Name = "TrangThai";

        // bottom
        bottom.Controls.Add(btnXuat);
        bottom.Controls.Add(btnNhap);
        bottom.Dock = DockStyle.Bottom;
        bottom.FlowDirection = FlowDirection.RightToLeft;
        bottom.Height = 64;
        bottom.Padding = new Padding(0, 12, 0, 0);

        // btnXuat
        btnXuat.AutoSize = true;
        btnXuat.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnXuat.BackColor = Color.FromArgb(37, 128, 210);
        btnXuat.Cursor = Cursors.Hand;
        btnXuat.FlatAppearance.BorderSize = 0;
        btnXuat.FlatStyle = FlatStyle.Flat;
        btnXuat.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnXuat.ForeColor = Color.White;
        btnXuat.Margin = new Padding(8, 0, 0, 0);
        btnXuat.MinimumSize = new Size(160, 46);
        btnXuat.Text = "⬆  Xuất kho";
        btnXuat.UseVisualStyleBackColor = false;
        btnXuat.Click += btnXuat_Click;

        // btnNhap
        btnNhap.AutoSize = true;
        btnNhap.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnNhap.BackColor = Color.FromArgb(46, 160, 80);
        btnNhap.Cursor = Cursors.Hand;
        btnNhap.FlatAppearance.BorderSize = 0;
        btnNhap.FlatStyle = FlatStyle.Flat;
        btnNhap.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnNhap.ForeColor = Color.White;
        btnNhap.Margin = new Padding(4, 0, 0, 0);
        btnNhap.MinimumSize = new Size(160, 46);
        btnNhap.Text = "⬇  Nhập kho";
        btnNhap.UseVisualStyleBackColor = false;
        btnNhap.Click += btnNhap_Click;

        Controls.Add(bottom);
        Controls.SetChildIndex(bottom, 0);
        bottom.ResumeLayout(false);
        bottom.PerformLayout();
        ((ISupportInitialize)Grid).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
