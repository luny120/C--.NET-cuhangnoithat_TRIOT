using System.Drawing.Drawing2D;

namespace TRIOT.GUI;

/// <summary>Ô nhập có biểu tượng bên trái (dùng ở màn hình đăng nhập).</summary>
public class IconInput : Panel
{
    public TextBox Box = new TextBox();
    readonly Label icon = new Label();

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
    readonly Label lblValue;

    public StatCard(string icon, string caption, Color back, Color? fore = null)
    {
        BackColor = back; Padding = new Padding(10);
        var fg = fore ?? Color.White;
        var lblIcon = new Label { Text = icon, Font = Theme.Emoji(26), ForeColor = fg, Dock = DockStyle.Left, Width = 64, TextAlign = ContentAlignment.MiddleCenter };
        lblValue = new Label { Font = Theme.F(19, FontStyle.Bold), ForeColor = fg, Dock = DockStyle.Fill, TextAlign = ContentAlignment.BottomLeft };
        var lblCap = new Label { Text = caption, Font = Theme.F(10), ForeColor = fg, Dock = DockStyle.Bottom, Height = 28, TextAlign = ContentAlignment.TopLeft };
        Controls.Add(lblValue); Controls.Add(lblCap); Controls.Add(lblIcon);
    }

    public string Value { set => lblValue.Text = value; }
}

/// <summary>Biểu đồ cột vẽ bằng GDI+.</summary>
public class BarChart : Control
{
    string[] labels = Array.Empty<string>();
    decimal[] values = Array.Empty<decimal>();
    public Color BarColor = Color.FromArgb(70, 190, 205);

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
