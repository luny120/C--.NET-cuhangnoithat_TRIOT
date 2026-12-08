namespace TRIOT.GUI;

public partial class FormDonHang : Form
{
    readonly bool isNew;
    readonly BindingList<ChiTietDTO> items = new();

    public FormDonHang() : this(null) { }

    public FormDonHang(string maDon)
    {
        InitializeComponent();
        isNew = maDon == null;
        Text = lblTitle.Text = isNew ? "Tạo đơn hàng" : "Sửa đơn hàng";

        Theme.StyleGrid(grid);
        Theme.Col(grid, "TenHang", "Tên hàng", 2);
        Theme.Col(grid, "SoLuong", "Số lượng", 0.8f, "N0", true);
        Theme.Col(grid, "DonGia", "Đơn giá", 1, "N0", true);
        Theme.Col(grid, "ThanhTien", "Thành tiền", 1, "N0", true);
        grid.DataSource = items;

        if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || DesignMode) return;

        try
        {
            var d = isNew ? null : DonHangBLL.GetById(maDon);
            cbKH.DisplayMember = "Hien"; cbKH.ValueMember = "MaKH"; cbKH.DataSource = KhachHangBLL.Combo(d?.MaKH);
            cbSP.DisplayMember = "Hien"; cbSP.ValueMember = "MaHang"; cbSP.DataSource = HangHoaBLL.Combo();
            cbTT.Items.Clear();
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
    }

    private void btnAdd_Click(object sender, EventArgs e)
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

    private void btnDel_Click(object sender, EventArgs e)
    {
        if (grid.CurrentRow != null && grid.CurrentRow.Index >= 0 && grid.CurrentRow.Index < items.Count)
        {
            items.RemoveAt(grid.CurrentRow.Index);
            UpdateTotal();
        }
    }

    private void btnOk_Click(object sender, EventArgs e)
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

    private void btnClose_Click(object sender, EventArgs e) => DialogResult = DialogResult.Cancel;

    void UpdateTotal() => lblTong.Text = "Tổng tiền: " + items.Sum(i => i.ThanhTien).ToString("N0") + "đ";
}
