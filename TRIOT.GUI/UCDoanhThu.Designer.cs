namespace TRIOT.GUI;

partial class UCDoanhThu
{
    private System.ComponentModel.IContainer components = null;
    private Label lblTitle;
    private Panel bar;
    private Label lblTime;
    private ComboBox cbTime;
    private Button btnView;
    private Button btnCsv;
    private TableLayoutPanel cards;
    private StatCard cDT;
    private StatCard cDon;
    private StatCard cTB;
    private TableLayoutPanel body;
    private Panel cp;
    private Label lblChartTitle;
    private BarChart chart;
    private Panel gp;
    private Label lblGridTitle;
    private DataGridView grid;
    private DataGridViewTextBoxColumn colNhan;
    private DataGridViewTextBoxColumn colSoDon;
    private DataGridViewTextBoxColumn colDoanhThu;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblTitle = new Label();
        bar = new Panel();
        lblTime = new Label();
        cbTime = new ComboBox();
        btnView = new Button();
        btnCsv = new Button();
        cards = new TableLayoutPanel();
        cDT = new StatCard();
        cDon = new StatCard();
        cTB = new StatCard();
        body = new TableLayoutPanel();
        cp = new Panel();
        chart = new BarChart();
        lblChartTitle = new Label();
        gp = new Panel();
        grid = new DataGridView();
        colNhan = new DataGridViewTextBoxColumn();
        colSoDon = new DataGridViewTextBoxColumn();
        colDoanhThu = new DataGridViewTextBoxColumn();
        lblGridTitle = new Label();
        bar.SuspendLayout();
        cards.SuspendLayout();
        body.SuspendLayout();
        cp.SuspendLayout();
        gp.SuspendLayout();
        ((ISupportInitialize)grid).BeginInit();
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
        lblTitle.TabIndex = 3;
        lblTitle.Text = "📊  Quản lý doanh thu";
        lblTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // bar
        // 
        bar.Controls.Add(lblTime);
        bar.Controls.Add(cbTime);
        bar.Controls.Add(btnView);
        bar.Controls.Add(btnCsv);
        bar.Dock = DockStyle.Top;
        bar.Location = new Point(16, 54);
        bar.Name = "bar";
        bar.Size = new Size(1394, 46);
        bar.TabIndex = 2;
        // 
        // lblTime
        // 
        lblTime.AutoSize = true;
        lblTime.Location = new Point(0, 10);
        lblTime.Name = "lblTime";
        lblTime.Size = new Size(74, 20);
        lblTime.TabIndex = 0;
        lblTime.Text = "Thời gian:";
        // 
        // cbTime
        // 
        cbTime.DropDownStyle = ComboBoxStyle.DropDownList;
        cbTime.Items.AddRange(new object[] { "Tháng này", "3 tháng gần đây", "6 tháng gần đây", "12 tháng gần đây" });
        cbTime.Location = new Point(80, 7);
        cbTime.Name = "cbTime";
        cbTime.Size = new Size(190, 28);
        cbTime.TabIndex = 1;
        // 
        // btnView
        // 
        btnView.AutoSize = true;
        btnView.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnView.BackColor = Color.FromArgb(18, 130, 143);
        btnView.Cursor = Cursors.Hand;
        btnView.FlatAppearance.BorderSize = 0;
        btnView.FlatStyle = FlatStyle.Flat;
        btnView.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnView.ForeColor = Color.White;
        btnView.Location = new Point(285, 5);
        btnView.MinimumSize = new Size(84, 34);
        btnView.Name = "btnView";
        btnView.Size = new Size(118, 34);
        btnView.TabIndex = 2;
        btnView.Text = "Xem báo cáo";
        btnView.UseVisualStyleBackColor = false;
        btnView.Click += btnView_Click;
        // 
        // btnCsv
        // 
        btnCsv.AutoSize = true;
        btnCsv.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnCsv.BackColor = Color.FromArgb(243, 156, 54);
        btnCsv.Cursor = Cursors.Hand;
        btnCsv.FlatAppearance.BorderSize = 0;
        btnCsv.FlatStyle = FlatStyle.Flat;
        btnCsv.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnCsv.ForeColor = Color.White;
        btnCsv.Location = new Point(410, 5);
        btnCsv.MinimumSize = new Size(84, 34);
        btnCsv.Name = "btnCsv";
        btnCsv.Size = new Size(103, 34);
        btnCsv.TabIndex = 3;
        btnCsv.Text = "⬇ Xuất CSV";
        btnCsv.UseVisualStyleBackColor = false;
        btnCsv.Click += btnCsv_Click;
        // 
        // cards
        // 
        cards.ColumnCount = 3;
        cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
        cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
        cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
        cards.Controls.Add(cDT, 0, 0);
        cards.Controls.Add(cDon, 1, 0);
        cards.Controls.Add(cTB, 2, 0);
        cards.Dock = DockStyle.Top;
        cards.Location = new Point(16, 100);
        cards.Name = "cards";
        cards.RowCount = 1;
        cards.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        cards.Size = new Size(1394, 100);
        cards.TabIndex = 1;
        // 
        // cDT
        // 
        cDT.BackColor = Color.FromArgb(205, 228, 248);
        cDT.Caption = "Doanh thu";
        cDT.CardForeColor = Color.FromArgb(15, 40, 66);
        cDT.Dock = DockStyle.Fill;
        cDT.IconText = "📊";
        cDT.Location = new Point(0, 6);
        cDT.Margin = new Padding(0, 6, 12, 6);
        cDT.Name = "cDT";
        cDT.Padding = new Padding(10);
        cDT.Size = new Size(452, 88);
        cDT.TabIndex = 0;
        cDT.Value = "121.000.000đ";
        // 
        // cDon
        // 
        cDon.BackColor = Color.FromArgb(208, 236, 214);
        cDon.Caption = "Tổng đơn hàng";
        cDon.CardForeColor = Color.FromArgb(15, 40, 66);
        cDon.Dock = DockStyle.Fill;
        cDon.IconText = "\U0001f6d2";
        cDon.Location = new Point(464, 6);
        cDon.Margin = new Padding(0, 6, 12, 6);
        cDon.Name = "cDon";
        cDon.Padding = new Padding(10);
        cDon.Size = new Size(452, 88);
        cDon.TabIndex = 1;
        cDon.Value = "15";
        // 
        // cTB
        // 
        cTB.BackColor = Color.FromArgb(252, 226, 190);
        cTB.Caption = "Doanh thu TB / đơn";
        cTB.CardForeColor = Color.FromArgb(15, 40, 66);
        cTB.Dock = DockStyle.Fill;
        cTB.IconText = "💵";
        cTB.Location = new Point(928, 6);
        cTB.Margin = new Padding(0, 6, 12, 6);
        cTB.Name = "cTB";
        cTB.Padding = new Padding(10);
        cTB.Size = new Size(454, 88);
        cTB.TabIndex = 2;
        cTB.Value = "8.066.667đ";
        // 
        // body
        // 
        body.ColumnCount = 2;
        body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F));
        body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
        body.Controls.Add(cp, 0, 0);
        body.Controls.Add(gp, 1, 0);
        body.Dock = DockStyle.Fill;
        body.Location = new Point(16, 200);
        body.Name = "body";
        body.Padding = new Padding(0, 6, 0, 0);
        body.RowCount = 1;
        body.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        body.Size = new Size(1394, 674);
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
        cp.Size = new Size(796, 668);
        cp.TabIndex = 0;
        // 
        // chart
        // 
        chart.BackColor = Color.White;
        chart.BarColor = Color.FromArgb(70, 190, 205);
        chart.Dock = DockStyle.Fill;
        chart.Location = new Point(8, 40);
        chart.Name = "chart";
        chart.Size = new Size(778, 618);
        chart.TabIndex = 0;
        // 
        // lblChartTitle
        // 
        lblChartTitle.Dock = DockStyle.Top;
        lblChartTitle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        lblChartTitle.Location = new Point(8, 8);
        lblChartTitle.Name = "lblChartTitle";
        lblChartTitle.Size = new Size(778, 32);
        lblChartTitle.TabIndex = 1;
        lblChartTitle.Text = "Biểu đồ doanh thu";
        // 
        // gp
        // 
        gp.BorderStyle = BorderStyle.FixedSingle;
        gp.Controls.Add(grid);
        gp.Controls.Add(lblGridTitle);
        gp.Dock = DockStyle.Fill;
        gp.Location = new Point(811, 9);
        gp.Name = "gp";
        gp.Padding = new Padding(8);
        gp.Size = new Size(580, 662);
        gp.TabIndex = 1;
        // 
        // grid
        // 
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.BackgroundColor = Color.White;
        grid.BorderStyle = BorderStyle.None;
        grid.ColumnHeadersHeight = 38;
        grid.Columns.AddRange(new DataGridViewColumn[] { colNhan, colSoDon, colDoanhThu });
        grid.Dock = DockStyle.Fill;
        grid.Location = new Point(8, 40);
        grid.Name = "grid";
        grid.ReadOnly = true;
        grid.RowHeadersVisible = false;
        grid.RowHeadersWidth = 51;
        grid.Size = new Size(562, 612);
        grid.TabIndex = 0;
        // 
        // colNhan
        // 
        colNhan.DataPropertyName = "Nhan";
        colNhan.HeaderText = "Tháng";
        colNhan.MinimumWidth = 6;
        colNhan.Name = "colNhan";
        colNhan.ReadOnly = true;
        // 
        // colSoDon
        // 
        colSoDon.DataPropertyName = "SoDon";
        colSoDon.FillWeight = 80F;
        colSoDon.HeaderText = "Số đơn";
        colSoDon.MinimumWidth = 6;
        colSoDon.Name = "colSoDon";
        colSoDon.ReadOnly = true;
        // 
        // colDoanhThu
        // 
        colDoanhThu.DataPropertyName = "DoanhThu";
        colDoanhThu.FillWeight = 130F;
        colDoanhThu.HeaderText = "Doanh thu";
        colDoanhThu.MinimumWidth = 6;
        colDoanhThu.Name = "colDoanhThu";
        colDoanhThu.ReadOnly = true;
        // 
        // lblGridTitle
        // 
        lblGridTitle.Dock = DockStyle.Top;
        lblGridTitle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        lblGridTitle.Location = new Point(8, 8);
        lblGridTitle.Name = "lblGridTitle";
        lblGridTitle.Size = new Size(562, 32);
        lblGridTitle.TabIndex = 1;
        lblGridTitle.Text = "Bảng thống kê";
        // 
        // UCDoanhThu
        // 
        BackColor = Color.White;
        Controls.Add(body);
        Controls.Add(cards);
        Controls.Add(bar);
        Controls.Add(lblTitle);
        Name = "UCDoanhThu";
        Padding = new Padding(16, 8, 16, 12);
        Size = new Size(1426, 886);
        bar.ResumeLayout(false);
        bar.PerformLayout();
        cards.ResumeLayout(false);
        body.ResumeLayout(false);
        cp.ResumeLayout(false);
        gp.ResumeLayout(false);
        ((ISupportInitialize)grid).EndInit();
        ResumeLayout(false);
    }
}
