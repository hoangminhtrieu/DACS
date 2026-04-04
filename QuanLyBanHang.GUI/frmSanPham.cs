using QuanLyBanHang.BLL;
using QuanLyBanHang.DTO;
using System.Data;

namespace QuanLyBanHang.GUI
{
    public class frmSanPham : Form
    {
        private DataGridView dgv = null!;
        private TextBox txtSearch = null!;
        private SanPhamBLL bll = new();

        public frmSanPham() { InitializeComponent(); LoadData(); }

        private void InitializeComponent()
        {
            this.ApplyModernStyle();
            this.Text = "📦 QUẢN LÝ SẢN PHẨM";

            // Modern Header
            txtSearch = new TextBox { Width = 300, Font = new Font("Segoe UI", 11), PlaceholderText = "🔍 Tìm tên, mã hoặc mã vạch..." };
            txtSearch.TextChanged += (s, e) => { dgv.DataSource = string.IsNullOrWhiteSpace(txtSearch.Text) ? bll.GetAll() : bll.Search(txtSearch.Text.Trim()); };
            var pnlHeader = UIHelper.CreateHeader("Quản lý Sản phẩm", txtSearch);

            // Action Bar
            var pnlActions = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 50, Padding = new Padding(20, 5, 20, 5), BackColor = Color.White };
            pnlActions.Controls.Add(UIHelper.CreateActionButton("➕ Thêm mới", UIHelper.clrPrimary, BtnThem_Click));
            pnlActions.Controls.Add(UIHelper.CreateActionButton("✏️ Sửa", UIHelper.clrAccent, BtnSua_Click));
            pnlActions.Controls.Add(UIHelper.CreateActionButton("🗑️ Xóa", UIHelper.clrDanger, BtnXoa_Click));
            
            var btnRefresh = UIHelper.CreateActionButton("🔄 Làm mới", Color.Gray, (s, e) => LoadData());
            btnRefresh.Width = 100; pnlActions.Controls.Add(btnRefresh);

            var btnCanhBao = UIHelper.CreateActionButton("⚠️ Hết hàng", UIHelper.clrWarning, (s, e) => { try { dgv.DataSource = bll.GetCanhBaoHetHang(); } catch (Exception ex) { MessageBox.Show(ex.Message); } });
            btnCanhBao.Width = 120; pnlActions.Controls.Add(btnCanhBao);

            // Grid
            dgv = UIHelper.CreateModernDGV();
            dgv.Dock = DockStyle.Fill;

            this.Controls.Add(dgv);
            this.Controls.Add(pnlActions);
            this.Controls.Add(pnlHeader);
        }

        private void LoadData()
        {
            try
            {
                dgv.DataSource = bll.GetAll();
                if (dgv.Columns.Count > 0)
                {
                    dgv.Columns["MaSanPham"].HeaderText = "Mã SP";
                    dgv.Columns["TenSanPham"].HeaderText = "Tên SP";
                    if (dgv.Columns.Contains("TenDanhMuc")) dgv.Columns["TenDanhMuc"].HeaderText = "Danh mục";
                    if (dgv.Columns.Contains("MaDanhMuc")) dgv.Columns["MaDanhMuc"].Visible = false;
                    if (dgv.Columns.Contains("MaVach")) dgv.Columns["MaVach"].HeaderText = "Mã vạch";
                    dgv.Columns["DonViTinh"].HeaderText = "ĐVT";
                    dgv.Columns["DonGia"].HeaderText = "Đơn giá";
                    dgv.Columns["DonGia"].DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight };
                    if (dgv.Columns.Contains("TonKhoBanDau")) dgv.Columns["TonKhoBanDau"].HeaderText = "Tồn ban đầu";
                    if (dgv.Columns.Contains("MucTonToiThieu")) dgv.Columns["MucTonToiThieu"].HeaderText = "Mức tồn min";
                    dgv.Columns["NgayTao"].HeaderText = "Ngày tạo";
                    dgv.Columns["NgayTao"].DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" };
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        private void BtnThem_Click(object? s, EventArgs e) { using var f = new frmSanPhamDialog(); if (f.ShowDialog() == DialogResult.OK) LoadData(); }
        private void BtnSua_Click(object? s, EventArgs e)
        {
            if (dgv.CurrentRow == null) { MessageBox.Show("Chọn một dòng."); return; }
            var r = dgv.CurrentRow;
            var sp = new SanPhamDTO
            {
                MaSanPham = r.Cells["MaSanPham"].Value?.ToString() ?? "",
                TenSanPham = r.Cells["TenSanPham"].Value?.ToString() ?? "",
                MaDanhMuc = r.DataGridView.Columns.Contains("MaDanhMuc") ? r.Cells["MaDanhMuc"].Value?.ToString() ?? "DM00" : "DM00",
                MaVach = r.DataGridView.Columns.Contains("MaVach") ? r.Cells["MaVach"].Value?.ToString() : null,
                DonViTinh = r.DataGridView.Columns.Contains("DonViTinh") ? r.Cells["DonViTinh"].Value?.ToString() : null,
                DonGia = r.DataGridView.Columns.Contains("DonGia") ? Convert.ToDecimal(r.Cells["DonGia"].Value) : 0,
                TonKhoBanDau = r.DataGridView.Columns.Contains("TonKhoBanDau") ? Convert.ToInt32(r.Cells["TonKhoBanDau"].Value) : 0,
                MucTonToiThieu = r.DataGridView.Columns.Contains("MucTonToiThieu") ? Convert.ToInt32(r.Cells["MucTonToiThieu"].Value) : 10,
                NgayTao = r.DataGridView.Columns.Contains("NgayTao") ? Convert.ToDateTime(r.Cells["NgayTao"].Value) : DateTime.Now
            };
            using var f = new frmSanPhamDialog(sp); if (f.ShowDialog() == DialogResult.OK) LoadData();
        }
        private void BtnXoa_Click(object? s, EventArgs e)
        {
            if (dgv.CurrentRow == null) return;
            string ma = dgv.CurrentRow.Cells["MaSanPham"].Value?.ToString() ?? "";
            if (MessageBox.Show($"Xóa SP '{ma}'?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            { try { bll.Delete(ma); LoadData(); } catch (Exception ex) { MessageBox.Show(ex.Message); } }
        }
    }

    public class frmSanPhamDialog : Form
    {
        private TextBox txtMa = null!, txtTen = null!, txtDVT = null!, txtMaVach = null!;
        private ComboBox cboDanhMuc = null!;
        private NumericUpDown numDG = null!, numTon = null!, numMin = null!;
        private bool _isEdit; private SanPhamDTO? _ex; private SanPhamBLL bll = new();

        public frmSanPhamDialog(SanPhamDTO? ex = null) { _ex = ex; _isEdit = ex != null; InitializeComponent(); if (_isEdit) FillData(); }

        private void InitializeComponent()
        {
            this.ApplyModernStyle();
            this.Text = _isEdit ? "SỬA SẢN PHẨM" : "THÊM SẢN PHẨM"; 
            this.Size = new Size(450, 450);
            this.StartPosition = FormStartPosition.CenterParent; 
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false; this.MinimizeBox = false;

            var pnlMain = new Panel { Dock = DockStyle.Fill, Padding = new Padding(30) };
            int y = 0;
            AddF(pnlMain, "Mã SP:", ref y, out txtMa); if (_isEdit) txtMa.ReadOnly = true;
            AddF(pnlMain, "Tên SP:", ref y, out txtTen);

            pnlMain.Controls.Add(new Label { Text = "Danh mục:", Location = new Point(0, y + 3), AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = UIHelper.clrTextBase });
            cboDanhMuc = new ComboBox { Location = new Point(130, y), Size = new Size(260, 30), Font = new Font("Segoe UI", 11), DropDownStyle = ComboBoxStyle.DropDownList };
            pnlMain.Controls.Add(cboDanhMuc); y += 40;
            LoadCategories();

            AddF(pnlMain, "Mã vạch:", ref y, out txtMaVach);
            AddF(pnlMain, "ĐVT:", ref y, out txtDVT);

            pnlMain.Controls.Add(new Label { Text = "Đơn giá:", Location = new Point(0, y + 3), AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = UIHelper.clrTextBase });
            numDG = new NumericUpDown { Location = new Point(130, y), Size = new Size(260, 28), Font = new Font("Segoe UI", 11), Maximum = 999999999, ThousandsSeparator = true };
            pnlMain.Controls.Add(numDG); y += 40;

            pnlMain.Controls.Add(new Label { Text = "Tồn ban đầu:", Location = new Point(0, y + 3), AutoSize = true, Font = new Font("Segoe UI", 10) });
            numTon = new NumericUpDown { Location = new Point(130, y), Size = new Size(260, 28), Font = new Font("Segoe UI", 11), Maximum = 999999 };
            pnlMain.Controls.Add(numTon); y += 40;

            pnlMain.Controls.Add(new Label { Text = "Mức tồn min:", Location = new Point(0, y + 3), AutoSize = true, Font = new Font("Segoe UI", 10) });
            numMin = new NumericUpDown { Location = new Point(130, y), Size = new Size(260, 28), Font = new Font("Segoe UI", 11), Maximum = 999999, Value = 10 };
            pnlMain.Controls.Add(numMin); y += 50;

            var btnOK = UIHelper.CreateActionButton("Xác nhận", UIHelper.clrPrimary, BtnOK_Click);
            btnOK.Location = new Point(130, y);
            var btnC = UIHelper.CreateActionButton("Hủy", Color.Gray, (s, e) => this.Close());
            btnC.Location = new Point(270, y);
            
            pnlMain.Controls.AddRange(new Control[] { btnOK, btnC });
            this.Controls.Add(pnlMain);
        }

        private void AddF(Panel p, string l, ref int y, out TextBox t)
        {
            p.Controls.Add(new Label { Text = l, Location = new Point(0, y + 3), AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = UIHelper.clrTextBase });
            t = new TextBox { Location = new Point(130, y), Size = new Size(260, 30), Font = new Font("Segoe UI", 11), BorderStyle = BorderStyle.FixedSingle };
            p.Controls.Add(t); y += 40;
        }

        private void LoadCategories()
        {
            var dmBll = new DanhMucBLL();
            cboDanhMuc.DataSource = dmBll.GetAll();
            cboDanhMuc.DisplayMember = "TenDanhMuc";
            cboDanhMuc.ValueMember = "MaDanhMuc";
        }

        private void FillData()
        {
            if (_ex == null) return;
            txtMa.Text = _ex.MaSanPham; txtTen.Text = _ex.TenSanPham;
            cboDanhMuc.SelectedValue = _ex.MaDanhMuc;
            txtMaVach.Text = _ex.MaVach; txtDVT.Text = _ex.DonViTinh;
            numDG.Value = _ex.DonGia; numTon.Value = _ex.TonKhoBanDau; numMin.Value = _ex.MucTonToiThieu;
        }

        private void BtnOK_Click(object? s, EventArgs e)
        {
            try
            {
                var sp = new SanPhamDTO { 
                    MaSanPham = txtMa.Text.Trim(), 
                    TenSanPham = txtTen.Text.Trim(), 
                    MaDanhMuc = cboDanhMuc.SelectedValue?.ToString() ?? "DM00",
                    MaVach = txtMaVach.Text.Trim(), 
                    DonViTinh = txtDVT.Text.Trim(), 
                    DonGia = numDG.Value, 
                    TonKhoBanDau = (int)numTon.Value, 
                    MucTonToiThieu = (int)numMin.Value, 
                    NgayTao = DateTime.Now 
                };
                if (_isEdit) bll.Update(sp); else bll.Insert(sp);
                this.DialogResult = DialogResult.OK; this.Close();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
    }
}
