namespace TRIOT.GUI;

partial class UCDonHang
{
    private System.ComponentModel.IContainer components = null;
    private Panel bottom;
    private Label lblChiTiet;
    private DataGridView gridCT;
    private DataGridViewTextBoxColumn colMaDon;
    private DataGridViewTextBoxColumn colTenKH;
    private DataGridViewTextBoxColumn colNgayLap;
    private DataGridViewTextBoxColumn colTongTien;
    private DataGridViewTextBoxColumn colTrangThai;
    private DataGridViewTextBoxColumn colTenHang;
    private DataGridViewTextBoxColumn colSoLuong;
    private DataGridViewTextBoxColumn colDonGia;
    private DataGridViewTextBoxColumn colThanhTien;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        bottom = new Panel();
        gridCT = new DataGridView();
        colTenHang = new DataGridViewTextBoxColumn();
        colSoLuong = new DataGridViewTextBoxColumn();
        colDonGia = new DataGridViewTextBoxColumn();
        colThanhTien = new DataGridViewTextBoxColumn();
        lblChiTiet = new Label();
        colMaDon = new DataGridViewTextBoxColumn();
        colTenKH = new DataGridViewTextBoxColumn();
        colNgayLap = new DataGridViewTextBoxColumn();
        colTongTien = new DataGridViewTextBoxColumn();
        colTrangThai = new DataGridViewTextBoxColumn();
        Bar.SuspendLayout();
        SearchArea.SuspendLayout();
        bottom.SuspendLayout();
        ((ISupportInitialize)gridCT).BeginInit();
        SuspendLayout();
        // 
        // Bar
        // 
        Bar.Location = new Point(16, 54);
        Bar.Size = new Size(1394, 50);
        // 
        // SearchArea
        // 
        SearchArea.Size = new Size(1019, 50);
        // 
        // TxtSearch
        // 
        TxtSearch.PlaceholderText = "Tìm kiếm theo mã đơn, khách hàng...";
        TxtSearch.Size = new Size(380, 31);
        // 
        // BtnSearch
        // 
        BtnSearch.FlatAppearance.BorderSize = 0;
        BtnSearch.Location = new Point(388, 8);
        // 
        // LblTitle
        // 
        LblTitle.Location = new Point(16, 8);
        LblTitle.Size = new Size(1394, 46);
        LblTitle.Text = "\U0001f6d2  Quản lý đơn hàng";
        // 
        // bottom
        // 
        bottom.Controls.Add(gridCT);
        bottom.Controls.Add(lblChiTiet);
        bottom.Dock = DockStyle.Bottom;
        bottom.Location = new Point(16, 684);
        bottom.Name = "bottom";
        bottom.Padding = new Padding(0, 8, 0, 0);
        bottom.Size = new Size(1394, 190);
        bottom.TabIndex = 3;
        // 
        // gridCT
        // 
        gridCT.AllowUserToAddRows = false;
        gridCT.AllowUserToDeleteRows = false;
        gridCT.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        gridCT.BackgroundColor = Color.White;
        gridCT.BorderStyle = BorderStyle.None;
        gridCT.ColumnHeadersHeight = 38;
        gridCT.Columns.AddRange(new DataGridViewColumn[] { colTenHang, colSoLuong, colDonGia, colThanhTien });
        gridCT.Dock = DockStyle.Fill;
        gridCT.Location = new Point(0, 36);
        gridCT.Name = "gridCT";
        gridCT.ReadOnly = true;
        gridCT.RowHeadersVisible = false;
        gridCT.RowHeadersWidth = 51;
        gridCT.Size = new Size(1394, 154);
        gridCT.TabIndex = 0;
        // 
        // colTenHang
        // 
        colTenHang.DataPropertyName = "TenHang";
        colTenHang.FillWeight = 200F;
        colTenHang.HeaderText = "Tên hàng";
        colTenHang.MinimumWidth = 6;
        colTenHang.Name = "colTenHang";
        colTenHang.ReadOnly = true;
        // 
        // colSoLuong
        // 
        colSoLuong.DataPropertyName = "SoLuong";
        colSoLuong.FillWeight = 80F;
        colSoLuong.HeaderText = "Số lượng";
        colSoLuong.MinimumWidth = 6;
        colSoLuong.Name = "colSoLuong";
        colSoLuong.ReadOnly = true;
        // 
        // colDonGia
        // 
        colDonGia.DataPropertyName = "DonGia";
        colDonGia.HeaderText = "Đơn giá";
        colDonGia.MinimumWidth = 6;
        colDonGia.Name = "colDonGia";
        colDonGia.ReadOnly = true;
        // 
        // colThanhTien
        // 
        colThanhTien.DataPropertyName = "ThanhTien";
        colThanhTien.HeaderText = "Thành tiền";
        colThanhTien.MinimumWidth = 6;
        colThanhTien.Name = "colThanhTien";
        colThanhTien.ReadOnly = true;
        // 
        // lblChiTiet
        // 
        lblChiTiet.Dock = DockStyle.Top;
        lblChiTiet.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblChiTiet.Location = new Point(0, 8);
        lblChiTiet.Name = "lblChiTiet";
        lblChiTiet.Size = new Size(1394, 28);
        lblChiTiet.TabIndex = 1;
        lblChiTiet.Text = "Chi tiết đơn hàng";
        // 
        // colMaDon
        // 
        colMaDon.DataPropertyName = "MaDon";
        colMaDon.FillWeight = 90F;
        colMaDon.HeaderText = "Mã đơn";
        colMaDon.MinimumWidth = 6;
        colMaDon.Name = "colMaDon";
        colMaDon.ReadOnly = true;
        // 
        // colTenKH
        // 
        colTenKH.DataPropertyName = "TenKH";
        colTenKH.FillWeight = 150F;
        colTenKH.HeaderText = "Khách hàng";
        colTenKH.MinimumWidth = 6;
        colTenKH.Name = "colTenKH";
        colTenKH.ReadOnly = true;
        // 
        // colNgayLap
        // 
        colNgayLap.DataPropertyName = "NgayLap";
        colNgayLap.HeaderText = "Ngày lập";
        colNgayLap.MinimumWidth = 6;
        colNgayLap.Name = "colNgayLap";
        colNgayLap.ReadOnly = true;
        // 
        // colTongTien
        // 
        colTongTien.DataPropertyName = "TongTien";
        colTongTien.FillWeight = 110F;
        colTongTien.HeaderText = "Tổng tiền";
        colTongTien.MinimumWidth = 6;
        colTongTien.Name = "colTongTien";
        colTongTien.ReadOnly = true;
        // 
        // colTrangThai
        // 
        colTrangThai.DataPropertyName = "TrangThai";
        colTrangThai.HeaderText = "Trạng thái";
        colTrangThai.MinimumWidth = 6;
        colTrangThai.Name = "colTrangThai";
        colTrangThai.ReadOnly = true;
        // 
        // UCDonHang
        // 
        Controls.Add(bottom);
        Name = "UCDonHang";
        Size = new Size(1426, 886);
        Controls.SetChildIndex(LblTitle, 0);
        Controls.SetChildIndex(Bar, 0);
        Controls.SetChildIndex(bottom, 0);
        Bar.ResumeLayout(false);
        Bar.PerformLayout();
        SearchArea.ResumeLayout(false);
        SearchArea.PerformLayout();
        bottom.ResumeLayout(false);
        ((ISupportInitialize)gridCT).EndInit();
        ResumeLayout(false);
    }
}
