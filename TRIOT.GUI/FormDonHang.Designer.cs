namespace TRIOT.GUI;

partial class FormDonHang
{
    private System.ComponentModel.IContainer components = null;
    private Label lblTitle;
    private Label lblMa;
    private TextBox txtMa;
    private Label lblNgay;
    private DateTimePicker dtp;
    private Label lblKH;
    private ComboBox cbKH;
    private Label lblTT;
    private ComboBox cbTT;
    private Label lblSP;
    private ComboBox cbSP;
    private NumericUpDown nud;
    private Button btnAdd;
    private DataGridView grid;
    private DataGridViewTextBoxColumn colTenHang;
    private DataGridViewTextBoxColumn colSoLuong;
    private DataGridViewTextBoxColumn colDonGia;
    private DataGridViewTextBoxColumn colThanhTien;
    private Button btnDel;
    private Label lblTong;
    private Button btnOk;
    private Button btnClose;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblTitle = new Label();
        lblMa = new Label();
        txtMa = new TextBox();
        lblNgay = new Label();
        dtp = new DateTimePicker();
        lblKH = new Label();
        cbKH = new ComboBox();
        lblTT = new Label();
        cbTT = new ComboBox();
        lblSP = new Label();
        cbSP = new ComboBox();
        nud = new NumericUpDown();
        btnAdd = new Button();
        grid = new DataGridView();
        colTenHang = new DataGridViewTextBoxColumn();
        colSoLuong = new DataGridViewTextBoxColumn();
        colDonGia = new DataGridViewTextBoxColumn();
        colThanhTien = new DataGridViewTextBoxColumn();
        btnDel = new Button();
        lblTong = new Label();
        btnOk = new Button();
        btnClose = new Button();
        ((ISupportInitialize)nud).BeginInit();
        ((ISupportInitialize)grid).BeginInit();
        SuspendLayout();

        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(15, 40, 66);
        lblTitle.Location = new Point(20, 12);
        lblTitle.Text = "Tạo đơn hàng";

        lblMa.AutoSize = true; lblMa.Location = new Point(20, 62); lblMa.Text = "Mã đơn";
        txtMa.BackColor = Color.FromArgb(240, 242, 245);
        txtMa.Location = new Point(110, 56);
        txtMa.ReadOnly = true;
        txtMa.Size = new Size(300, 25);
        txtMa.Text = "DH001";

        lblNgay.AutoSize = true; lblNgay.Location = new Point(430, 62); lblNgay.Text = "Ngày lập";
        dtp.CustomFormat = "dd/MM/yyyy";
        dtp.Format = DateTimePickerFormat.Custom;
        dtp.Location = new Point(520, 56);
        dtp.Size = new Size(200, 25);

        lblKH.AutoSize = true; lblKH.Location = new Point(20, 104); lblKH.Text = "Khách hàng";
        cbKH.DropDownStyle = ComboBoxStyle.DropDownList;
        cbKH.Location = new Point(110, 98);
        cbKH.Size = new Size(300, 25);

        lblTT.AutoSize = true; lblTT.Location = new Point(430, 104); lblTT.Text = "Trạng thái";
        cbTT.DropDownStyle = ComboBoxStyle.DropDownList;
        cbTT.Items.AddRange(new object[] { "Chờ xử lý", "Đang xử lý", "Đã giao" });
        cbTT.Location = new Point(520, 98);
        cbTT.Size = new Size(200, 25);

        lblSP.AutoSize = true; lblSP.Location = new Point(20, 156); lblSP.Text = "Sản phẩm";
        cbSP.DropDownStyle = ComboBoxStyle.DropDownList;
        cbSP.Location = new Point(110, 150);
        cbSP.Size = new Size(400, 25);

        nud.Location = new Point(520, 150);
        nud.Maximum = new decimal(new int[] { 9999, 0, 0, 0 });
        nud.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        nud.Size = new Size(70, 25);
        nud.Value = new decimal(new int[] { 1, 0, 0, 0 });

        btnAdd.AutoSize = true;
        btnAdd.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnAdd.BackColor = Color.FromArgb(46, 160, 80);
        btnAdd.Cursor = Cursors.Hand;
        btnAdd.FlatAppearance.BorderSize = 0;
        btnAdd.FlatStyle = FlatStyle.Flat;
        btnAdd.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnAdd.ForeColor = Color.White;
        btnAdd.Location = new Point(600, 146);
        btnAdd.MinimumSize = new Size(84, 34);
        btnAdd.Text = "＋ Thêm";
        btnAdd.UseVisualStyleBackColor = false;
        btnAdd.Click += btnAdd_Click;

        // grid
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.BackgroundColor = Color.White;
        grid.BorderStyle = BorderStyle.None;
        grid.ColumnHeadersHeight = 38;
        grid.Columns.AddRange(new DataGridViewColumn[] { colTenHang, colSoLuong, colDonGia, colThanhTien });
        grid.Location = new Point(20, 195);
        grid.ReadOnly = true;
        grid.RowHeadersVisible = false;
        grid.Size = new Size(720, 260);

        colTenHang.DataPropertyName = "TenHang";
        colTenHang.FillWeight = 200F;
        colTenHang.HeaderText = "Tên hàng";
        colTenHang.Name = "TenHang";

        colSoLuong.DataPropertyName = "SoLuong";
        colSoLuong.FillWeight = 80F;
        colSoLuong.HeaderText = "Số lượng";
        colSoLuong.Name = "SoLuong";

        colDonGia.DataPropertyName = "DonGia";
        colDonGia.FillWeight = 100F;
        colDonGia.HeaderText = "Đơn giá";
        colDonGia.Name = "DonGia";

        colThanhTien.DataPropertyName = "ThanhTien";
        colThanhTien.FillWeight = 100F;
        colThanhTien.HeaderText = "Thành tiền";
        colThanhTien.Name = "ThanhTien";

        btnDel.AutoSize = true;
        btnDel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnDel.BackColor = Color.FromArgb(226, 74, 56);
        btnDel.Cursor = Cursors.Hand;
        btnDel.FlatAppearance.BorderSize = 0;
        btnDel.FlatStyle = FlatStyle.Flat;
        btnDel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnDel.ForeColor = Color.White;
        btnDel.Location = new Point(20, 468);
        btnDel.MinimumSize = new Size(84, 34);
        btnDel.Text = "✖ Xóa dòng";
        btnDel.UseVisualStyleBackColor = false;
        btnDel.Click += btnDel_Click;

        lblTong.AutoSize = true;
        lblTong.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        lblTong.ForeColor = Color.FromArgb(226, 74, 56);
        lblTong.Location = new Point(440, 472);
        lblTong.Text = "Tổng tiền: 0đ";

        btnOk.AutoSize = true;
        btnOk.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnOk.BackColor = Color.FromArgb(18, 130, 143);
        btnOk.Cursor = Cursors.Hand;
        btnOk.FlatAppearance.BorderSize = 0;
        btnOk.FlatStyle = FlatStyle.Flat;
        btnOk.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnOk.ForeColor = Color.White;
        btnOk.Location = new Point(520, 540);
        btnOk.MinimumSize = new Size(84, 34);
        btnOk.Text = "💾 Lưu đơn";
        btnOk.UseVisualStyleBackColor = false;
        btnOk.Click += btnOk_Click;

        btnClose.AutoSize = true;
        btnClose.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnClose.BackColor = Color.White;
        btnClose.Cursor = Cursors.Hand;
        btnClose.FlatAppearance.BorderColor = Color.FromArgb(210, 214, 220);
        btnClose.FlatAppearance.BorderSize = 1;
        btnClose.FlatStyle = FlatStyle.Flat;
        btnClose.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnClose.ForeColor = Color.FromArgb(15, 40, 66);
        btnClose.Location = new Point(650, 540);
        btnClose.MinimumSize = new Size(84, 34);
        btnClose.Text = "Đóng";
        btnClose.UseVisualStyleBackColor = false;
        btnClose.Click += btnClose_Click;

        BackColor = Color.White;
        CancelButton = btnClose;
        ClientSize = new Size(760, 600);
        Controls.Add(lblTitle);
        Controls.Add(lblMa);
        Controls.Add(txtMa);
        Controls.Add(lblNgay);
        Controls.Add(dtp);
        Controls.Add(lblKH);
        Controls.Add(cbKH);
        Controls.Add(lblTT);
        Controls.Add(cbTT);
        Controls.Add(lblSP);
        Controls.Add(cbSP);
        Controls.Add(nud);
        Controls.Add(btnAdd);
        Controls.Add(grid);
        Controls.Add(btnDel);
        Controls.Add(lblTong);
        Controls.Add(btnOk);
        Controls.Add(btnClose);
        Font = new Font("Segoe UI", 10F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Tạo đơn hàng";
        ((ISupportInitialize)nud).EndInit();
        ((ISupportInitialize)grid).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
