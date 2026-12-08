namespace TRIOT.GUI;

partial class BaseModule
{
    private System.ComponentModel.IContainer components = null;
    protected DataGridView Grid;
    protected Panel Bar;
    protected Panel SearchArea;
    protected FlowLayoutPanel Actions;
    protected TextBox TxtSearch;
    protected Button BtnSearch;
    protected Button BtnAdd;
    protected Button BtnEdit;
    protected Button BtnDel;
    protected Button BtnRefresh;
    protected Label LblTitle;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        Grid = new DataGridView();
        Bar = new Panel();
        SearchArea = new Panel();
        Actions = new FlowLayoutPanel();
        TxtSearch = new TextBox();
        BtnSearch = new Button();
        BtnAdd = new Button();
        BtnEdit = new Button();
        BtnDel = new Button();
        BtnRefresh = new Button();
        LblTitle = new Label();
        ((ISupportInitialize)Grid).BeginInit();
        Bar.SuspendLayout();
        SearchArea.SuspendLayout();
        Actions.SuspendLayout();
        SuspendLayout();

        // LblTitle
        LblTitle.Dock = DockStyle.Top;
        LblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        LblTitle.ForeColor = Color.FromArgb(15, 40, 66);
        LblTitle.Height = 46;
        LblTitle.Text = "Tiêu đề";
        LblTitle.TextAlign = ContentAlignment.MiddleLeft;

        // Bar
        Bar.Controls.Add(SearchArea);
        Bar.Controls.Add(Actions);
        Bar.Dock = DockStyle.Top;
        Bar.Height = 50;

        // SearchArea
        SearchArea.Controls.Add(TxtSearch);
        SearchArea.Controls.Add(BtnSearch);
        SearchArea.Dock = DockStyle.Fill;

        // TxtSearch
        TxtSearch.Font = new Font("Segoe UI", 10.5F);
        TxtSearch.Location = new Point(0, 10);
        TxtSearch.PlaceholderText = "Tìm kiếm...";
        TxtSearch.Size = new Size(260, 26);

        // BtnSearch
        BtnSearch.AutoSize = true;
        BtnSearch.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        BtnSearch.BackColor = Color.FromArgb(18, 130, 143);
        BtnSearch.Cursor = Cursors.Hand;
        BtnSearch.FlatAppearance.BorderSize = 0;
        BtnSearch.FlatStyle = FlatStyle.Flat;
        BtnSearch.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        BtnSearch.ForeColor = Color.White;
        BtnSearch.Location = new Point(268, 8);
        BtnSearch.MinimumSize = new Size(84, 34);
        BtnSearch.Text = "Tìm kiếm";
        BtnSearch.UseVisualStyleBackColor = false;

        // Actions
        Actions.AutoSize = true;
        Actions.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        Actions.Controls.Add(BtnAdd);
        Actions.Controls.Add(BtnEdit);
        Actions.Controls.Add(BtnDel);
        Actions.Controls.Add(BtnRefresh);
        Actions.Dock = DockStyle.Right;
        Actions.FlowDirection = FlowDirection.LeftToRight;
        Actions.Padding = new Padding(0, 6, 0, 0);
        Actions.WrapContents = false;

        // BtnAdd
        BtnAdd.AutoSize = true;
        BtnAdd.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        BtnAdd.BackColor = Color.FromArgb(46, 160, 80);
        BtnAdd.Cursor = Cursors.Hand;
        BtnAdd.FlatAppearance.BorderSize = 0;
        BtnAdd.FlatStyle = FlatStyle.Flat;
        BtnAdd.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        BtnAdd.ForeColor = Color.White;
        BtnAdd.Margin = new Padding(4, 0, 0, 0);
        BtnAdd.MinimumSize = new Size(84, 34);
        BtnAdd.Text = "＋ Thêm";
        BtnAdd.UseVisualStyleBackColor = false;

        // BtnEdit
        BtnEdit.AutoSize = true;
        BtnEdit.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        BtnEdit.BackColor = Color.FromArgb(37, 128, 210);
        BtnEdit.Cursor = Cursors.Hand;
        BtnEdit.FlatAppearance.BorderSize = 0;
        BtnEdit.FlatStyle = FlatStyle.Flat;
        BtnEdit.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        BtnEdit.ForeColor = Color.White;
        BtnEdit.Margin = new Padding(4, 0, 0, 0);
        BtnEdit.MinimumSize = new Size(84, 34);
        BtnEdit.Text = "✎ Sửa";
        BtnEdit.UseVisualStyleBackColor = false;

        // BtnDel
        BtnDel.AutoSize = true;
        BtnDel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        BtnDel.BackColor = Color.FromArgb(226, 74, 56);
        BtnDel.Cursor = Cursors.Hand;
        BtnDel.FlatAppearance.BorderSize = 0;
        BtnDel.FlatStyle = FlatStyle.Flat;
        BtnDel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        BtnDel.ForeColor = Color.White;
        BtnDel.Margin = new Padding(4, 0, 0, 0);
        BtnDel.MinimumSize = new Size(84, 34);
        BtnDel.Text = "✖ Xóa";
        BtnDel.UseVisualStyleBackColor = false;

        // BtnRefresh
        BtnRefresh.AutoSize = true;
        BtnRefresh.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        BtnRefresh.BackColor = Color.White;
        BtnRefresh.Cursor = Cursors.Hand;
        BtnRefresh.FlatAppearance.BorderColor = Color.FromArgb(210, 214, 220);
        BtnRefresh.FlatAppearance.BorderSize = 1;
        BtnRefresh.FlatStyle = FlatStyle.Flat;
        BtnRefresh.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        BtnRefresh.ForeColor = Color.FromArgb(15, 40, 66);
        BtnRefresh.Margin = new Padding(4, 0, 0, 0);
        BtnRefresh.MinimumSize = new Size(84, 34);
        BtnRefresh.Text = "⟳ Làm mới";
        BtnRefresh.UseVisualStyleBackColor = false;

        // Grid
        Grid.Dock = DockStyle.Fill;

        // BaseModule
        BackColor = Color.White;
        Controls.Add(Grid);
        Controls.Add(Bar);
        Controls.Add(LblTitle);
        Dock = DockStyle.Fill;
        Padding = new Padding(16, 8, 16, 12);
        Size = new Size(980, 620);

        ((ISupportInitialize)Grid).EndInit();
        Bar.ResumeLayout(false);
        Bar.PerformLayout();
        SearchArea.ResumeLayout(false);
        SearchArea.PerformLayout();
        Actions.ResumeLayout(false);
        Actions.PerformLayout();
        ResumeLayout(false);
    }
}
