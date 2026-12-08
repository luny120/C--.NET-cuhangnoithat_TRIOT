namespace TRIOT.GUI;

public class Field
{
    public string Key, Label, Value;
    public string[] Options;
    public bool ReadOnly, IsFile;
    public Field(string key, string label, string value = "", string[] options = null)
    { Key = key; Label = label; Value = value ?? ""; Options = options; }
}

/// <summary>Hộp thoại nhập liệu dùng chung cho Thêm / Sửa.</summary>
public partial class FormInput : Form
{
    readonly Dictionary<string, Control> ctrls = new();
    readonly Action<Dictionary<string, string>> onSave;

    public FormInput()
    {
        InitializeComponent();
    }

    public FormInput(string title, Field[] fields, Action<Dictionary<string, string>> onSave) : this()
    {
        this.onSave = onSave;
        Text = lblTitle.Text = title;

        int y = 60;
        foreach (var f in fields)
        {
            Controls.Add(new Label { Text = f.Label, Left = 20, Top = y + 6, Width = 130 });
            Control c;
            if (f.Options != null)
            {
                var cb = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Left = 155, Top = y, Width = 290 };
                cb.Items.AddRange(f.Options);
                int idx = Array.IndexOf(f.Options, f.Value);
                cb.SelectedIndex = idx >= 0 ? idx : 0;
                c = cb;
            }
            else
            {
                var tb = new TextBox { Left = 155, Top = y, Width = f.IsFile ? 205 : 290, Text = f.Value, ReadOnly = f.ReadOnly };
                if (f.ReadOnly) tb.BackColor = Theme.Light;
                c = tb;
                if (f.IsFile)
                {
                    var br = new Button { Text = "Chọn...", Left = 368, Top = y - 1, Width = 77, Height = tb.Height + 2 };
                    br.Click += (s, e) =>
                    {
                        using var ofd = new OpenFileDialog { Filter = "Ảnh|*.jpg;*.jpeg;*.png;*.bmp;*.gif" };
                        if (ofd.ShowDialog() == DialogResult.OK) tb.Text = ofd.FileName;
                    };
                    Controls.Add(br);
                }
            }
            Controls.Add(c);
            ctrls[f.Key] = c;
            y += 42;
        }
        btnOk.Location = new Point(250, y + 10);
        btnCancel.Location = new Point(350, y + 10);
        ClientSize = new Size(470, y + 64);
    }

    private void btnOk_Click(object sender, EventArgs e)
    {
        var v = new Dictionary<string, string>();
        foreach (var kv in ctrls) v[kv.Key] = kv.Value.Text;
        try { onSave?.Invoke(v); DialogResult = DialogResult.OK; }
        catch (Exception ex) { Theme.Error(ex.Message); }
    }

    private void btnCancel_Click(object sender, EventArgs e) => DialogResult = DialogResult.Cancel;
}
