namespace TRIOT.GUI;

/// <summary>Khung chung cho các màn hình quản lý: tiêu đề, tìm kiếm, nút Thêm/Sửa/Xóa/Làm mới và lưới dữ liệu.</summary>
public abstract class BaseModule : UserControl
{
    protected readonly DataGridView Grid = new();
    protected readonly Panel Bar = new() { Dock = DockStyle.Top, Height = 50 };
    protected readonly Panel SearchArea = new() { Dock = DockStyle.Fill };
    protected readonly FlowLayoutPanel Actions = new()
    {
        Dock = DockStyle.Right, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
        WrapContents = false, FlowDirection = FlowDirection.LeftToRight, Padding = new Padding(0, 6, 0, 0)
    };
    protected readonly TextBox TxtSearch = new();
    protected readonly Button BtnSearch = Theme.Btn("Tìm kiếm", Theme.Teal);
    protected readonly Button BtnAdd = Theme.Btn("＋ Thêm", Theme.Green);
    protected readonly Button BtnEdit = Theme.Btn("✎ Sửa", Theme.Blue);
    protected readonly Button BtnDel = Theme.Btn("✖ Xóa", Theme.Red);
    protected readonly Button BtnRefresh = Theme.BtnOutline("⟳ Làm mới");
    protected bool EditOnDoubleClick = true;
    readonly List<Control> extras = new();

    protected BaseModule(string title)
    {
        Dock = DockStyle.Fill; BackColor = Color.White; Padding = new Padding(16, 8, 16, 12);
        Theme.StyleGrid(Grid); Grid.Dock = DockStyle.Fill;

        var lbl = new Label { Text = title, Font = Theme.F(16, FontStyle.Bold), ForeColor = Theme.Navy, Dock = DockStyle.Top, Height = 46, TextAlign = ContentAlignment.MiddleLeft };

        Actions.Controls.AddRange(new Control[] { BtnAdd, BtnEdit, BtnDel, BtnRefresh });
        TxtSearch.Font = Theme.F(10.5f); TxtSearch.PlaceholderText = "Tìm kiếm...";
        SearchArea.Controls.Add(TxtSearch); SearchArea.Controls.Add(BtnSearch);
        // Vùng tìm kiếm (Fill) thêm trước, các nút thao tác (Right) thêm sau => nút luôn nằm bên phải, ô tìm kiếm tự co lại
        Bar.Controls.Add(SearchArea); Bar.Controls.Add(Actions);
        SearchArea.Resize += (s, e) => LayoutBar();
        Controls.Add(Grid); Controls.Add(Bar); Controls.Add(lbl);

        BtnSearch.Click += (s, e) => Reload();
        TxtSearch.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; Reload(); } };
        BtnRefresh.Click += (s, e) => { TxtSearch.Clear(); Reload(); };
        BtnAdd.Click += (s, e) => Safe(OnAdd);
        BtnEdit.Click += (s, e) => Safe(OnEdit);
        BtnDel.Click += (s, e) => Safe(OnDelete);
        Grid.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0 && BtnEdit.Visible && EditOnDoubleClick) Safe(OnEdit); };
    }

    /// <summary>Thêm điều khiển (ví dụ ô lọc) vào bên phải nút Tìm kiếm.</summary>
    protected void AddBarExtra(Control c) { extras.Add(c); SearchArea.Controls.Add(c); LayoutBar(); }

    // Co giãn ô tìm kiếm theo bề rộng còn lại, không để đè lên các nút thao tác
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

    protected abstract void LoadData(string keyword);
    protected virtual void OnAdd() { }
    protected virtual void OnEdit() { }
    protected virtual void OnDelete() { }

    protected void Safe(Action a)
    {
        try { a(); } catch (Exception ex) { Theme.Error(ex.Message); }
    }

    public void Reload() => Safe(() => LoadData(TxtSearch.Text.Trim()));

    protected override void OnLoad(EventArgs e) { base.OnLoad(e); LayoutBar(); Reload(); }

    protected DataRow Selected(bool warn = true)
    {
        if (Grid.CurrentRow?.DataBoundItem is DataRowView v) return v.Row;
        if (warn) Theme.Info("Vui lòng chọn một dòng trong danh sách.");
        return null;
    }
}
