using System.Drawing.Drawing2D;

namespace TRIOT.GUI;

/// <summary>Ô nhập có biểu tượng bên trái (dùng ở màn hình đăng nhập).</summary>
public class IconInput : Panel
{
    public TextBox Box = new TextBox();
    readonly Label icon = new Label();

    public IconInput() : this("👤", "") { }

    public IconInput(string iconText, string placeholder, bool password = false)
    {
        Height = 40; BackColor = Color.White; BorderStyle = BorderStyle.FixedSingle;
        icon.Text = iconText; icon.Font = Theme.Emoji(12); icon.Dock = DockStyle.Left; icon.Width = 40;
        icon.TextAlign = ContentAlignment.MiddleCenter; icon.BackColor = Theme.Light;
        Box.BorderStyle = BorderStyle.None; Box.Font = Theme.F(11);
        Box.PlaceholderText = placeholder; Box.UseSystemPasswordChar = password;
        Controls.Add(Box); Controls.Add(icon);
        Resize += (s, e) => Place();
        Place();
    }

    [Browsable(true)]
    public string IconText { get => icon.Text; set => icon.Text = value; }

    [Browsable(true)]
    public string Placeholder { get => Box.PlaceholderText; set => Box.PlaceholderText = value; }

    [Browsable(true)]
    public bool IsPassword { get => Box.UseSystemPasswordChar; set => Box.UseSystemPasswordChar = value; }

    void Place()
    {
        Box.Left = 48;
        Box.Width = Math.Max(10, Width - 56);
        Box.Top = Math.Max(0, (ClientSize.Height - Box.Height) / 2);
    }

    public override string Text { get => Box.Text; set => Box.Text = value; }
}

/// <summary>Thẻ thống kê màu (Tổng quan / Doanh thu).</summary>
public class StatCard : Panel
{
    readonly Label lblIcon;
    readonly Label lblValue;
    readonly Label lblCap;

    public StatCard() : this("📊", "Tiêu đề", Color.FromArgb(37, 128, 210)) { }

    public StatCard(string icon, string caption, Color back, Color? fore = null)
    {
        BackColor = back; Padding = new Padding(10);
        var fg = fore ?? Color.White;
        lblIcon = new Label { Text = icon, Font = Theme.Emoji(26), ForeColor = fg, Dock = DockStyle.Left, Width = 64, TextAlign = ContentAlignment.MiddleCenter };
        lblValue = new Label { Text = "0", Font = Theme.F(19, FontStyle.Bold), ForeColor = fg, Dock = DockStyle.Fill, TextAlign = ContentAlignment.BottomLeft };
        lblCap = new Label { Text = caption, Font = Theme.F(10), ForeColor = fg, Dock = DockStyle.Bottom, Height = 28, TextAlign = ContentAlignment.TopLeft };
        Controls.Add(lblValue); Controls.Add(lblCap); Controls.Add(lblIcon);
    }

    [Browsable(true)]
    public string IconText { get => lblIcon.Text; set => lblIcon.Text = value; }

    [Browsable(true)]
    public string Caption { get => lblCap.Text; set => lblCap.Text = value; }

    [Browsable(true)]
    public Color CardForeColor
    {
        get => lblValue.ForeColor;
        set { lblIcon.ForeColor = value; lblValue.ForeColor = value; lblCap.ForeColor = value; }
    }

    [Browsable(true)]
    public string Value { get => lblValue.Text; set => lblValue.Text = value; }
}

/// <summary>Biểu đồ cột vẽ bằng GDI+.</summary>
public class BarChart : Control
{
    string[] labels = new[] { "T7", "T8", "T9", "T10", "T11", "T12" };
    decimal[] values = new decimal[] { 12_000_000, 19_000_000, 15_000_000, 24_000_000, 21_000_000, 30_000_000 };
    public Color BarColor { get; set; } = Color.FromArgb(70, 190, 205);

    public BarChart() { DoubleBuffered = true; ResizeRedraw = true; BackColor = Color.White; }

    public void SetData(string[] l, decimal[] v) { labels = l; values = v; Invalidate(); }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;
        const int left = 54, bottom = 26, top = 10, right = 10;
        var plot = new Rectangle(left, top, Width - left - right, Height - top - bottom);
        if (plot.Width < 20 || plot.Height < 20) return;

        decimal max = values.Length > 0 ? values.Max() : 0;
        if (max <= 0) max = 1;
        double mag = Math.Pow(10, Math.Floor(Math.Log10((double)max)));
        double n = (double)max / mag;
        double nice = n <= 1 ? 1 : n <= 2 ? 2 : n <= 5 ? 5 : 10;
        decimal ymax = (decimal)(nice * mag);

        using var font = Theme.F(8.5f);
        using var gridPen = new Pen(Color.FromArgb(225, 228, 232));
        using var txt = new SolidBrush(Color.FromArgb(90, 90, 90));
        const int steps = 4;
        for (int i = 0; i <= steps; i++)
        {
            int y = plot.Bottom - plot.Height * i / steps;
            g.DrawLine(gridPen, plot.Left, y, plot.Right, y);
            string t = Short(ymax * i / steps);
            var sz = g.MeasureString(t, font);
            g.DrawString(t, font, txt, plot.Left - sz.Width - 2, y - sz.Height / 2);
        }
        int cnt = values.Length;
        if (cnt == 0) return;
        float slot = (float)plot.Width / cnt, bw = slot * 0.55f;
        using var bar = new SolidBrush(BarColor);
        for (int i = 0; i < cnt; i++)
        {
            float h = (float)(values[i] / ymax) * plot.Height;
            g.FillRectangle(bar, plot.Left + slot * i + (slot - bw) / 2, plot.Bottom - h, bw, h);
            var sz = g.MeasureString(labels[i], font);
            g.DrawString(labels[i], font, txt, plot.Left + slot * i + (slot - sz.Width) / 2, plot.Bottom + 4);
        }
    }

    static string Short(decimal v) =>
        v >= 1_000_000 ? (v / 1_000_000).ToString("0.##") + "M" :
        v >= 1_000 ? (v / 1_000).ToString("0.##") + "K" : v.ToString("0");
}
