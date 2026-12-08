namespace TRIOT.GUI;

partial class UCHangHoa
{
    private System.ComponentModel.IContainer components = null;
    private Button btnToggle;
    private Panel right;
    private Label lblImgTitle;
    private PictureBox pic;
    private DataGridViewTextBoxColumn colMaHang;
    private DataGridViewTextBoxColumn colTenHang;
    private DataGridViewTextBoxColumn colDanhMuc;
    private DataGridViewTextBoxColumn colDonGia;
    private DataGridViewTextBoxColumn colSoLuong;
    private DataGridViewTextBoxColumn colTrangThai;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        btnToggle = new Button();
        right = new Panel();
        lblImgTitle = new Label();
        pic = new PictureBox();
        colMaHang = new DataGridViewTextBoxColumn();
        colTenHang = new DataGridViewTextBoxColumn();
        colDanhMuc = new DataGridViewTextBoxColumn();
        colDonGia = new DataGridViewTextBoxColumn();
        colSoLuong = new DataGridViewTextBoxColumn();
        colTrangThai = new DataGridViewTextBoxColumn();
        right.SuspendLayout();
        ((ISupportInitialize)pic).BeginInit();
        ((ISupportInitialize)Grid).BeginInit();
        SuspendLayout();

        LblTitle.Text = "📦  Quản lý hàng hóa";
        TxtSearch.PlaceholderText = "Tìm kiếm theo tên hàng...";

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
        Grid.Columns.AddRange(new DataGridViewColumn[] { colMaHang, colTenHang, colDanhMuc, colDonGia, colSoLuong, colTrangThai });
        Grid.ReadOnly = true;
        Grid.RowHeadersVisible = false;

        colMaHang.DataPropertyName = "MaHang";
        colMaHang.FillWeight = 90F;
        colMaHang.HeaderText = "Mã hàng";
        colMaHang.Name = "MaHang";

        colTenHang.DataPropertyName = "TenHang";
        colTenHang.FillWeight = 160F;
        colTenHang.HeaderText = "Tên hàng";
        colTenHang.Name = "TenHang";

        colDanhMuc.DataPropertyName = "DanhMuc";
        colDanhMuc.FillWeight = 100F;
        colDanhMuc.HeaderText = "Danh mục";
        colDanhMuc.Name = "DanhMuc";

        colDonGia.DataPropertyName = "DonGia";
        colDonGia.FillWeight = 110F;
        colDonGia.HeaderText = "Đơn giá";
        colDonGia.Name = "DonGia";

        colSoLuong.DataPropertyName = "SoLuong";
        colSoLuong.FillWeight = 80F;
        colSoLuong.HeaderText = "Số lượng";
        colSoLuong.Name = "SoLuong";

        colTrangThai.DataPropertyName = "TrangThai";
        colTrangThai.FillWeight = 110F;
        colTrangThai.HeaderText = "Trạng thái";
        colTrangThai.Name = "TrangThai";

        // right
        right.Controls.Add(pic);
        right.Controls.Add(lblImgTitle);
        right.Dock = DockStyle.Right;
        right.Padding = new Padding(14, 54, 0, 0);
        right.Width = 230;

        lblImgTitle.Dock = DockStyle.Top;
        lblImgTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblImgTitle.Height = 28;
        lblImgTitle.Text = "Hình ảnh sản phẩm";

        pic.BackColor = Color.FromArgb(240, 242, 245);
        pic.Dock = DockStyle.Fill;
        pic.SizeMode = PictureBoxSizeMode.Zoom;

        Controls.Add(right);
        Controls.SetChildIndex(right, 0);
        right.ResumeLayout(false);
        ((ISupportInitialize)pic).EndInit();
        ((ISupportInitialize)Grid).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
