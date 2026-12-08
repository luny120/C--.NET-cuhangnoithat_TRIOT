namespace TRIOT.GUI;

public static class Theme
{
    public static readonly Color Navy = Color.FromArgb(15, 40, 66);
    public static readonly Color Teal = Color.FromArgb(18, 130, 143);
    public static readonly Color TealLight = Color.FromArgb(26, 156, 168);
    public static readonly Color Green = Color.FromArgb(46, 160, 80);
    public static readonly Color Blue = Color.FromArgb(37, 128, 210);
    public static readonly Color Red = Color.FromArgb(226, 74, 56);
    public static readonly Color Orange = Color.FromArgb(243, 156, 54);
    public static readonly Color Purple = Color.FromArgb(142, 92, 208);
    public static readonly Color Light = Color.FromArgb(240, 242, 245);
    public static readonly Color Border = Color.FromArgb(210, 214, 220);

    public static Font F(float size, FontStyle st = FontStyle.Regular) => new Font("Segoe UI", size, st);
    public static Font Emoji(float size) => new Font("Segoe UI Emoji", size);

    public static Button Btn(string text, Color back, Color? fore = null)
    {
        var b = new Button
        {
            Text = text, BackColor = back, ForeColor = fore ?? Color.White,
            FlatStyle = FlatStyle.Flat, Font = F(9.5f, FontStyle.Bold),
            AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
            MinimumSize = new Size(84, 34), Cursor = Cursors.Hand, Margin = new Padding(4, 0, 0, 0),
            UseVisualStyleBackColor = false
        };
        b.FlatAppearance.BorderSize = 0;
        return b;
    }

    public static Button BtnOutline(string text)
    {
        var b = Btn(text, Color.White, Navy);
        b.FlatAppearance.BorderSize = 1;
        b.FlatAppearance.BorderColor = Border;
        return b;
    }

    public static void StyleGrid(DataGridView g)
    {
        g.AutoGenerateColumns = false;
        g.AllowUserToAddRows = false;
        g.AllowUserToDeleteRows = false;
        g.AllowUserToResizeRows = false;
        g.ReadOnly = true;
        g.MultiSelect = false;
        g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        g.RowHeadersVisible = false;
        g.BackgroundColor = Color.White;
        g.BorderStyle = BorderStyle.None;
        g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        g.GridColor = Border;
        g.EnableHeadersVisualStyles = false;
        g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
        g.ColumnHeadersDefaultCellStyle.BackColor = Light;
        g.ColumnHeadersDefaultCellStyle.ForeColor = Navy;
        g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Light;
        g.ColumnHeadersDefaultCellStyle.SelectionForeColor = Navy;
        g.ColumnHeadersDefaultCellStyle.Font = F(9.5f, FontStyle.Bold);
        g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        g.ColumnHeadersHeight = 38;
        g.DefaultCellStyle.Font = F(9.5f);
        g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(190, 220, 245);
        g.DefaultCellStyle.SelectionForeColor = Color.Black;
        g.RowTemplate.Height = 34;
        g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
    }

    public static void Col(DataGridView g, string field, string header, float weight = 1, string fmt = null, bool right = false)
    {
        if (g.Columns.Contains(field)) g.Columns.Remove(field);
        var c = new DataGridViewTextBoxColumn { Name = field, DataPropertyName = field, HeaderText = header, FillWeight = weight };
        if (fmt != null) c.DefaultCellStyle.Format = fmt;
        if (right) c.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        g.Columns.Add(c);
    }

    public static DataGridViewTextBoxColumn MakeCol(string field, string header, float weight = 1, string fmt = null, bool right = false)
    {
        var c = new DataGridViewTextBoxColumn { Name = field, DataPropertyName = field, HeaderText = header, FillWeight = weight };
        if (fmt != null) c.DefaultCellStyle.Format = fmt;
        if (right) c.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        return c;
    }

    public static Color StatusColor(string s) => s switch
    {
        "Đã giao" => Green,
        "Đang xử lý" => Orange,
        "Chờ xử lý" => Red,
        "Đã hủy" => Color.Gray,
        _ => Color.Black
    };

    public static void ColorStatus(DataGridView g, string colName)
    {
        g.CellFormatting += (s, e) =>
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.Value == null) return;
            if (g.Columns[e.ColumnIndex].Name != colName) return;
            e.CellStyle.ForeColor = StatusColor(e.Value.ToString());
            e.CellStyle.Font = F(9.5f, FontStyle.Bold);
        };
    }

    /// <summary>Làm xám cả dòng "Ngừng hoạt động", tô xanh chữ "Hoạt động".</summary>
    public static void ColorActive(DataGridView g, string col = "TrangThai")
    {
        g.CellFormatting += (s, e) =>
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || !g.Columns.Contains(col)) return;
            var v = g.Rows[e.RowIndex].Cells[col].Value as string;
            bool inactive = v == TrangThaiHD.Ngung;
            if (inactive) e.CellStyle.ForeColor = Color.Gray;
            if (g.Columns[e.ColumnIndex].Name == col)
            {
                e.CellStyle.Font = F(9.5f, FontStyle.Bold);
                if (!inactive) e.CellStyle.ForeColor = Green;
            }
        };
    }

    public static void Info(string msg) => MessageBox.Show(msg, "TRIOT", MessageBoxButtons.OK, MessageBoxIcon.Information);
    public static void Error(string msg) => MessageBox.Show(msg, "TRIOT", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    public static bool Confirm(string msg) =>
        MessageBox.Show(msg, "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
}

public static class Util
{
    public static string S(DataRow r, string c) => Convert.ToString(r[c]) ?? "";

    public static decimal Dec(string s, string name)
    {
        if (!decimal.TryParse(s?.Trim(), NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint, CultureInfo.CurrentCulture, out var d))
            throw new Exception(name + " không hợp lệ.");
        return d;
    }

    public static int Int(string s, string name)
    {
        if (!int.TryParse(s?.Trim(), NumberStyles.AllowThousands, CultureInfo.CurrentCulture, out var n))
            throw new Exception(name + " không hợp lệ.");
        return n;
    }

    public static string Money(object o) => Convert.ToDecimal(o).ToString("N0");
}
