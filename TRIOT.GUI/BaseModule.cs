namespace TRIOT.GUI;

/// <summary>Khung chung cho các màn hình quản lý: tiêu đề, tìm kiếm, nút Thêm/Sửa/Xóa/Làm mới và lưới dữ liệu.</summary>
public partial class BaseModule : UserControl
{
    protected bool EditOnDoubleClick = true;
    readonly List<Control> extras = new();

    public BaseModule() : this("Tiêu đề") { }

    protected BaseModule(string title)
    {
        InitializeComponent();
        LblTitle.Text = title;
        Theme.StyleGrid(Grid);

        SearchArea.Resize += (s, e) => LayoutBar();
        BtnSearch.Click += (s, e) => Reload();
        TxtSearch.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; Reload(); } };
        BtnRefresh.Click += (s, e) => { TxtSearch.Clear(); Reload(); };
        BtnAdd.Click += (s, e) => Safe(OnAdd);
        BtnEdit.Click += (s, e) => Safe(OnEdit);
        BtnDel.Click += (s, e) => Safe(OnDelete);
        Grid.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0 && BtnEdit.Visible && EditOnDoubleClick) Safe(OnEdit); };
    }

    protected bool IsInDesignMode =>
        LicenseManager.UsageMode == LicenseUsageMode.Designtime || DesignMode;

    /// <summary>Thêm điều khiển (ví dụ ô lọc) vào bên phải nút Tìm kiếm.</summary>
    protected void AddBarExtra(Control c) { extras.Add(c); SearchArea.Controls.Add(c); LayoutBar(); }

    void LayoutBar()
    {
        const int gap = 8;
        int extraW = extras.Sum(c => c.Width + gap);
        int avail = SearchArea.ClientSize.Width - BtnSearch.Width - extraW - gap;
        TxtSearch.Width = Math.Max(80, Math.Min(380, avail));
        TxtSearch.Location = new Point(0, 10);
        BtnSearch.Location = new Point(TxtSearch.Right + gap, 8);
        int x = BtnSearch.Right + gap;
        foreach (var c in extras) { c.Location = new Point(x, 11); x += c.Width + gap; }
    }

    protected virtual void LoadData(string keyword) { }
    protected virtual void OnAdd() { }
    protected virtual void OnEdit() { }
    protected virtual void OnDelete() { }

    protected void Safe(Action a)
    {
        try { a(); } catch (Exception ex) { Theme.Error(ex.Message); }
    }

    public void Reload()
    {
        if (IsInDesignMode) return;
        Safe(() => LoadData(TxtSearch.Text.Trim()));
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        LayoutBar();
        if (!IsInDesignMode) Reload();
    }

    protected DataRow Selected(bool warn = true)
    {
        if (Grid.CurrentRow?.DataBoundItem is DataRowView v) return v.Row;
        if (warn) Theme.Info("Vui lòng chọn một dòng trong danh sách.");
        return null;
    }
}
