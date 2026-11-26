namespace TRIOT.GUI;

public class FormDonHang : Form
{
    readonly bool isNew;
    readonly TextBox txtMa = new() { ReadOnly = true, BackColor = Theme.Light, Width = 300 };
    readonly ComboBox cbKH = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 300 };
    readonly ComboBox cbTT = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 200 };
    readonly DateTimePicker dtp = new() { Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy", Width = 200 };
    readonly ComboBox cbSP = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 400 };
    readonly NumericUpDown nud = new() { Minimum = 1, Maximum = 9999, Value = 1, Width = 70 };
    readonly DataGridView grid = new();
    readonly BindingList<ChiTietDTO> items = new();
    readonly Label lblTong = new() { AutoSize = true, Font = Theme.F(13, FontStyle.Bold), ForeColor = Theme.Red };

    public FormDonHang(string maDon)
    {
        isNew = maDon == null;
        Text = isNew ? "Tạo đơn hàng" : "Sửa đơn hàng";
        ClientSize = new Size(760, 600); FormBorderStyle = FormBorderStyle.FixedDialog; MaximizeBox = false; MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent; BackColor = Color.White; Font = Theme.F(10);

        void Lbl(string t, int x, int y) => Controls.Add(new Label { Text = t, Left = x, Top = y + 6, AutoSize = true });
        void At(Control c, int x, int y) { c.Location = new Point(x, y); Controls.Add(c); }

        Controls.Add(new Label { Text = Text, Font = Theme.F(14, FontStyle.Bold), ForeColor = Theme.Navy, Left = 20, Top = 12, AutoSize = true });
        Lbl("Mã đơn", 20, 56); At(txtMa, 110, 56);
        Lbl("Ngày lập", 430, 56); At(dtp, 520, 56);
        Lbl("Khách hàng", 20, 98); At(cbKH, 110, 98);
        Lbl("Trạng thái", 430, 98); At(cbTT, 520, 98);
        Lbl("Sản phẩm", 20, 150); At(cbSP, 110, 150); At(nud, 520, 150);
        var btnAdd = Theme.Btn("＋ Thêm", Theme.Green); btnAdd.Location = new Point(600, 146); Controls.Add(btnAdd);

        Theme.StyleGrid(grid);
        Theme.Col(grid, "TenHang", "Tên hàng", 2); Theme.Col(grid, "SoLuong", "Số lượng", 0.8f, "N0", true);
        Theme.Col(grid, "DonGia", "Đơn giá", 1, "N0", true); Theme.Col(grid, "ThanhTien", "Thành tiền", 1, "N0", true);
        grid.DataSource = items;
        grid.SetBounds(20, 195, 720, 260); Controls.Add(grid);

        var btnDel = Theme.Btn("✖ Xóa dòng", Theme.Red); btnDel.Location = new Point(20, 468); Controls.Add(btnDel);
        lblTong.Location = new Point(440, 472); Controls.Add(lblTong);
        var ok = Theme.Btn("💾 Lưu đơn", Theme.Teal); ok.Location = new Point(520, 540);
        var close = Theme.BtnOutline("Đóng"); close.Location = new Point(650, 540);
        Controls.Add(ok); Controls.Add(close);
        CancelButton = close;

        try
        {
            var d = isNew ? null : DonHangBLL.GetById(maDon);
            cbKH.DisplayMember = "Hien"; cbKH.ValueMember = "MaKH"; cbKH.DataSource = KhachHangBLL.Combo(d?.MaKH);
            cbSP.DisplayMember = "Hien"; cbSP.ValueMember = "MaHang"; cbSP.DataSource = HangHoaBLL.Combo();
            cbTT.Items.AddRange(new object[] { TrangThaiDon.ChoXuLy, TrangThaiDon.DangXuLy, TrangThaiDon.DaGiao });
            cbTT.SelectedIndex = 0;
            if (isNew) txtMa.Text = DonHangBLL.NextId();
            else
            {
                txtMa.Text = d.MaDon; cbKH.SelectedValue = d.MaKH; dtp.Value = d.NgayLap;
                cbTT.SelectedItem = d.TrangThai;
                foreach (var c in d.ChiTiet) items.Add(c);
            }
        }
        catch (Exception ex) { Theme.Error(ex.Message); }
        UpdateTotal();

        btnAdd.Click += (s, e) => AddLine();
        btnDel.Click += (s, e) =>
        {
            if (grid.CurrentRow != null && grid.CurrentRow.Index >= 0 && grid.CurrentRow.Index < items.Count)
            { items.RemoveAt(grid.CurrentRow.Index); UpdateTotal(); }
        };
        ok.Click += (s, e) => Save();
        close.Click += (s, e) => DialogResult = DialogResult.Cancel;
    }

    void AddLine()
    {
        if (cbSP.SelectedItem is not DataRowView v) return;
        string ma = (string)v["MaHang"];
        int q = (int)nud.Value;
        var ex = items.FirstOrDefault(i => i.MaHang == ma);
        if (ex != null) ex.SoLuong += q;
        else items.Add(new ChiTietDTO { MaHang = ma, TenHang = (string)v["TenHang"], SoLuong = q, DonGia = Convert.ToDecimal(v["DonGia"]) });
        items.ResetBindings();
        UpdateTotal();
    }

    void UpdateTotal() => lblTong.Text = "Tổng tiền: " + items.Sum(i => i.ThanhTien).ToString("N0") + "đ";

    void Save()
    {
        try
        {
            var d = new DonHangDTO
            {
                MaDon = txtMa.Text, MaKH = cbKH.SelectedValue as string, NgayLap = dtp.Value,
                TrangThai = cbTT.Text, ChiTiet = items.ToList()
            };
            DonHangBLL.Save(d, isNew);
            DialogResult = DialogResult.OK;
        }
        catch (Exception ex) { Theme.Error(ex.Message); }
    }
}
