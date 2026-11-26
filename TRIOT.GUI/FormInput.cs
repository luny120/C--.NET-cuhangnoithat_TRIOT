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
public class FormInput : Form
{
    readonly Dictionary<string, Control> ctrls = new();
    readonly Action<Dictionary<string, string>> onSave;

    public FormInput(string title, Field[] fields, Action<Dictionary<string, string>> onSave)
    {
        this.onSave = onSave;
        Text = title; FormBorderStyle = FormBorderStyle.FixedDialog; MaximizeBox = false; MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent; BackColor = Color.White; Font = Theme.F(10);

        Controls.Add(new Label { Text = title, Font = Theme.F(14, FontStyle.Bold), ForeColor = Theme.Navy, Left = 20, Top = 14, AutoSize = true });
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
        var ok = Theme.Btn("💾 Lưu", Theme.Teal); ok.Location = new Point(250, y + 10);
        var cancel = Theme.BtnOutline("Hủy"); cancel.Location = new Point(350, y + 10);
        ok.Click += (s, e) => Save();
        cancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; };
        Controls.Add(ok); Controls.Add(cancel);
        AcceptButton = ok; CancelButton = cancel;
        ClientSize = new Size(470, y + 64);
    }

    void Save()
    {
        var v = new Dictionary<string, string>();
        foreach (var kv in ctrls) v[kv.Key] = kv.Value.Text;
        try { onSave(v); DialogResult = DialogResult.OK; }
        catch (Exception ex) { Theme.Error(ex.Message); }
    }
}
