using QuanLyBanHang.BLL;
using QuanLyBanHang.DTO;
using System.Data;
using System.Drawing.Printing;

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

            var btnBarcode = UIHelper.CreateActionButton("🏷️ In mã vạch", Color.FromArgb(59, 130, 246), BtnInMaVach_Click);
            btnBarcode.Width = 130; pnlActions.Controls.Add(btnBarcode);

            // Grid
            dgv = UIHelper.CreateModernDGV();
            dgv.Dock = DockStyle.Fill;

            this.Controls.Add(dgv);
            this.Controls.Add(pnlActions);
            this.Controls.Add(pnlHeader);
        }

        private void BtnInMaVach_Click(object? s, EventArgs e)
        {
            if (dgv.CurrentRow == null) { MessageBox.Show("Chọn một sản phẩm."); return; }
            var r = dgv.CurrentRow;
            string maSP = r.Cells["MaSanPham"].Value?.ToString() ?? "";
            string tenSP = r.Cells["TenSanPham"].Value?.ToString() ?? "";
            decimal donGia = r.Cells["DonGia"].Value != null ? Convert.ToDecimal(r.Cells["DonGia"].Value) : 0;
            string maVach = dgv.Columns.Contains("MaVach") && r.Cells["MaVach"].Value != null
                ? r.Cells["MaVach"].Value.ToString() ?? "" : "";

            // Nếu chưa có mã vạch → tự sinh
            if (string.IsNullOrWhiteSpace(maVach))
            {
                maVach = BarcodeHelper.GenerateBarcode(maSP);
                // Lưu mã vạch vào DB
                try {
                    var sp = new SanPhamDTO { MaSanPham = maSP, TenSanPham = tenSP, MaVach = maVach, DonGia = donGia };
                    // Load full data từ DB trước khi update
                    DataTable dtSP = bll.GetByMa(maSP);
                    if (dtSP.Rows.Count > 0) {
                        var row = dtSP.Rows[0];
                        sp.MaDanhMuc = row["MaDanhMuc"]?.ToString() ?? "DM00";
                        sp.DonViTinh = row["DonViTinh"]?.ToString();
                        sp.TonKhoBanDau = Convert.ToInt32(row["TonKhoBanDau"]);
                        sp.MucTonToiThieu = Convert.ToInt32(row["MucTonToiThieu"]);
                    }
                    bll.Update(sp);
                    LoadData();
                } catch (Exception ex) { MessageBox.Show("Lỗi lưu mã vạch: " + ex.Message); }
            }

            BarcodeHelper.PrintLabel(maVach, tenSP, donGia);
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
                MaDanhMuc = dgv.Columns.Contains("MaDanhMuc") ? r.Cells["MaDanhMuc"].Value?.ToString() ?? "DM00" : "DM00",
                MaVach = dgv.Columns.Contains("MaVach") ? r.Cells["MaVach"].Value?.ToString() : null,
                DonViTinh = dgv.Columns.Contains("DonViTinh") ? r.Cells["DonViTinh"].Value?.ToString() : null,
                DonGia = dgv.Columns.Contains("DonGia") ? Convert.ToDecimal(r.Cells["DonGia"].Value) : 0,
                TonKhoBanDau = dgv.Columns.Contains("TonKhoBanDau") ? Convert.ToInt32(r.Cells["TonKhoBanDau"].Value) : 0,
                MucTonToiThieu = dgv.Columns.Contains("MucTonToiThieu") ? Convert.ToInt32(r.Cells["MucTonToiThieu"].Value) : 10,
                NgayTao = dgv.Columns.Contains("NgayTao") ? Convert.ToDateTime(r.Cells["NgayTao"].Value) : DateTime.Now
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
        private PictureBox? picBarcode;
        private bool _isEdit; private SanPhamDTO? _ex; private SanPhamBLL bll = new();

        public frmSanPhamDialog(SanPhamDTO? ex = null) { _ex = ex; _isEdit = ex != null; InitializeComponent(); if (_isEdit) FillData(); }

        private void InitializeComponent()
        {
            this.ApplyModernStyle();
            this.Text = _isEdit ? "SỬA SẢN PHẨM" : "THÊM SẢN PHẨM"; 
            this.Size = new Size(500, 580);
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
            // Nút tự tạo mã vạch
            var btnGenBarcode = new Button {
                Text = "✨ Tự tạo", Width = 70, Height = 28,
                Location = new Point(395, y - 38),
                BackColor = UIHelper.clrAccent, ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 8, FontStyle.Bold), Cursor = Cursors.Hand
            };
            btnGenBarcode.FlatAppearance.BorderSize = 0;
            btnGenBarcode.Click += (s, e) => {
                string ma = txtMa.Text.Trim();
                if (string.IsNullOrEmpty(ma)) { MessageBox.Show("Nhập Mã SP trước."); return; }
                txtMaVach.Text = BarcodeHelper.GenerateBarcode(ma);
                UpdateBarcodePreview();
            };
            pnlMain.Controls.Add(btnGenBarcode);

            AddF(pnlMain, "ĐVT:", ref y, out txtDVT);

            // Barcode preview
            picBarcode = new PictureBox {
                Location = new Point(130, y), Size = new Size(260, 80),
                BorderStyle = BorderStyle.FixedSingle, SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.White
            };
            pnlMain.Controls.Add(new Label { Text = "Xem trước:", Location = new Point(0, y + 25), AutoSize = true, Font = new Font("Segoe UI", 9), ForeColor = UIHelper.clrTextMuted });
            pnlMain.Controls.Add(picBarcode);
            y += 90;

            txtMaVach.TextChanged += (s, e) => UpdateBarcodePreview();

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

        private void UpdateBarcodePreview()
        {
            if (picBarcode == null) return;
            string code = txtMaVach.Text.Trim();
            if (string.IsNullOrEmpty(code)) { picBarcode.Image = null; return; }
            try { picBarcode.Image = BarcodeHelper.CreateBarcodeImage(code, 260, 70); }
            catch { picBarcode.Image = null; }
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
