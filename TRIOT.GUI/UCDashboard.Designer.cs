namespace TRIOT.GUI;

partial class UCDashboard
{
    private System.ComponentModel.IContainer components = null;
    private Label lblTitle;
    private TableLayoutPanel cards;
    private StatCard cKH;
    private StatCard cHH;
    private StatCard cDH;
    private StatCard cDT;
    private TableLayoutPanel body;
    private Panel cp;
    private Label lblChartTitle;
    private BarChart chart;
    private Panel recent;
    private Panel head;
    private Label lblRecentTitle;
    private LinkLabel linkMore;
    private DataGridView grid;
    private DataGridViewTextBoxColumn colMaDon;
    private DataGridViewTextBoxColumn colTenKH;
    private DataGridViewTextBoxColumn colNgayLap;
    private DataGridViewTextBoxColumn colTrangThai;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblTitle = new Label();
        cards = new TableLayoutPanel();
        cKH = new StatCard();
        cHH = new StatCard();
        cDH = new StatCard();
        cDT = new StatCard();
        body = new TableLayoutPanel();
        cp = new Panel();
        chart = new BarChart();
        lblChartTitle = new Label();
        recent = new Panel();
        grid = new DataGridView();
        colMaDon = new DataGridViewTextBoxColumn();
        colTenKH = new DataGridViewTextBoxColumn();
        colNgayLap = new DataGridViewTextBoxColumn();
        colTrangThai = new DataGridViewTextBoxColumn();
        head = new Panel();
        linkMore = new LinkLabel();
        lblRecentTitle = new Label();
        cards.SuspendLayout();
        body.SuspendLayout();
        cp.SuspendLayout();
        recent.SuspendLayout();
        ((ISupportInitialize)grid).BeginInit();
        head.SuspendLayout();
        SuspendLayout();
        // 
        // lblTitle
        // 
        lblTitle.Dock = DockStyle.Top;
        lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(15, 40, 66);
        lblTitle.Location = new Point(16, 8);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(1394, 46);
        lblTitle.TabIndex = 2;
        lblTitle.Text = "🏠  Tổng quan";
        lblTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // cards
        // 
        cards.ColumnCount = 4;
        cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        cards.Controls.Add(cKH, 0, 0);
        cards.Controls.Add(cHH, 1, 0);
        cards.Controls.Add(cDH, 2, 0);
        cards.Controls.Add(cDT, 3, 0);
        cards.Dock = DockStyle.Top;
        cards.Location = new Point(16, 54);
        cards.Name = "cards";
        cards.RowCount = 1;
        cards.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        cards.Size = new Size(1394, 100);
        cards.TabIndex = 1;
        // 
        // cKH
        // 
        cKH.BackColor = Color.FromArgb(37, 128, 210);
        cKH.Caption = "Khách hàng";
        cKH.CardForeColor = Color.White;
        cKH.Dock = DockStyle.Fill;
        cKH.IconText = "👥";
        cKH.Location = new Point(0, 6);
        cKH.Margin = new Padding(0, 6, 12, 6);
        cKH.Name = "cKH";
        cKH.Padding = new Padding(10);
        cKH.Size = new Size(336, 88);
        cKH.TabIndex = 0;
        cKH.Value = "24";
        // 
        // cHH
        // 
        cHH.BackColor = Color.FromArgb(46, 160, 80);
        cHH.Caption = "Sản phẩm";
        cHH.CardForeColor = Color.White;
        cHH.Dock = DockStyle.Fill;
        cHH.IconText = "📦";
        cHH.Location = new Point(348, 6);
        cHH.Margin = new Padding(0, 6, 12, 6);
        cHH.Name = "cHH";
        cHH.Padding = new Padding(10);
        cHH.Size = new Size(336, 88);
        cHH.TabIndex = 1;
        cHH.Value = "48";
        // 
        // cDH
        // 
        cDH.BackColor = Color.FromArgb(243, 156, 54);
        cDH.Caption = "Đơn hàng";
        cDH.CardForeColor = Color.White;
        cDH.Dock = DockStyle.Fill;
        cDH.IconText = "\U0001f6d2";
        cDH.Location = new Point(696, 6);
        cDH.Margin = new Padding(0, 6, 12, 6);
        cDH.Name = "cDH";
        cDH.Padding = new Padding(10);
        cDH.Size = new Size(336, 88);
        cDH.TabIndex = 2;
        cDH.Value = "15";
        // 
        // cDT
        // 
        cDT.BackColor = Color.FromArgb(142, 92, 208);
        cDT.Caption = "Doanh thu";
        cDT.CardForeColor = Color.White;
        cDT.Dock = DockStyle.Fill;
        cDT.IconText = "💰";
        cDT.Location = new Point(1044, 6);
        cDT.Margin = new Padding(0, 6, 12, 6);
        cDT.Name = "cDT";
        cDT.Padding = new Padding(10);
        cDT.Size = new Size(338, 88);
        cDT.TabIndex = 3;
        cDT.Value = "121.000.000đ";
        // 
        // body
        // 
        body.ColumnCount = 2;
        body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        body.Controls.Add(cp, 0, 0);
        body.Controls.Add(recent, 1, 0);
        body.Dock = DockStyle.Fill;
        body.Location = new Point(16, 154);
        body.Name = "body";
        body.Padding = new Padding(0, 6, 0, 0);
        body.RowCount = 1;
        body.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        body.Size = new Size(1394, 720);
        body.TabIndex = 0;
        // 
        // cp
        // 
        cp.BorderStyle = BorderStyle.FixedSingle;
        cp.Controls.Add(chart);
        cp.Controls.Add(lblChartTitle);
        cp.Dock = DockStyle.Fill;
        cp.Location = new Point(0, 6);
        cp.Margin = new Padding(0, 0, 12, 0);
        cp.Name = "cp";
        cp.Padding = new Padding(8);
        cp.Size = new Size(685, 714);
        cp.TabIndex = 0;
        // 
        // chart
        // 
        chart.BackColor = Color.White;
        chart.BarColor = Color.FromArgb(70, 190, 205);
        chart.Dock = DockStyle.Fill;
        chart.Location = new Point(8, 40);
        chart.Name = "chart";
        chart.Size = new Size(667, 664);
        chart.TabIndex = 0;
        // 
        // lblChartTitle
        // 
        lblChartTitle.Dock = DockStyle.Top;
        lblChartTitle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        lblChartTitle.Location = new Point(8, 8);
        lblChartTitle.Name = "lblChartTitle";
        lblChartTitle.Size = new Size(667, 32);
        lblChartTitle.TabIndex = 1;
        lblChartTitle.Text = "📊 Doanh thu 6 tháng gần đây";
        lblChartTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // recent
        // 
        recent.BorderStyle = BorderStyle.FixedSingle;
        recent.Controls.Add(grid);
        recent.Controls.Add(head);
        recent.Dock = DockStyle.Fill;
        recent.Location = new Point(700, 9);
        recent.Name = "recent";
        recent.Padding = new Padding(8);
        recent.Size = new Size(691, 708);
        recent.TabIndex = 1;
        // 
        // grid
        // 
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.BackgroundColor = Color.White;
        grid.BorderStyle = BorderStyle.None;
        grid.ColumnHeadersHeight = 38;
        grid.Columns.AddRange(new DataGridViewColumn[] { colMaDon, colTenKH, colNgayLap, colTrangThai });
        grid.Dock = DockStyle.Fill;
        grid.Location = new Point(8, 40);
        grid.Name = "grid";
        grid.ReadOnly = true;
        grid.RowHeadersVisible = false;
        grid.RowHeadersWidth = 51;
        grid.Size = new Size(673, 658);
        grid.TabIndex = 0;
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
        colTenKH.FillWeight = 130F;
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
        // colTrangThai
        // 
        colTrangThai.DataPropertyName = "TrangThai";
        colTrangThai.HeaderText = "Trạng thái";
        colTrangThai.MinimumWidth = 6;
        colTrangThai.Name = "colTrangThai";
        colTrangThai.ReadOnly = true;
        // 
        // head
        // 
        head.Controls.Add(linkMore);
        head.Controls.Add(lblRecentTitle);
        head.Dock = DockStyle.Top;
        head.Location = new Point(8, 8);
        head.Name = "head";
        head.Size = new Size(673, 32);
        head.TabIndex = 1;
        // 
        // linkMore
        // 
        linkMore.Dock = DockStyle.Right;
        linkMore.Location = new Point(583, 0);
        linkMore.Name = "linkMore";
        linkMore.Size = new Size(90, 32);
        linkMore.TabIndex = 0;
        linkMore.TabStop = true;
        linkMore.Text = "Xem thêm ›";
        linkMore.TextAlign = ContentAlignment.MiddleRight;
        linkMore.Click += linkMore_Click;
        // 
        // lblRecentTitle
        // 
        lblRecentTitle.Dock = DockStyle.Fill;
        lblRecentTitle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        lblRecentTitle.Location = new Point(0, 0);
        lblRecentTitle.Name = "lblRecentTitle";
        lblRecentTitle.Size = new Size(673, 32);
        lblRecentTitle.TabIndex = 1;
        lblRecentTitle.Text = "Đơn hàng gần nhất";
        lblRecentTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // UCDashboard
        // 
        BackColor = Color.White;
        Controls.Add(body);
        Controls.Add(cards);
        Controls.Add(lblTitle);
        Name = "UCDashboard";
        Padding = new Padding(16, 8, 16, 12);
        Size = new Size(1426, 886);
        cards.ResumeLayout(false);
        body.ResumeLayout(false);
        cp.ResumeLayout(false);
        recent.ResumeLayout(false);
        ((ISupportInitialize)grid).EndInit();
        head.ResumeLayout(false);
        ResumeLayout(false);
    }
}
