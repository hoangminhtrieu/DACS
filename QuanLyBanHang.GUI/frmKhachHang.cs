using QuanLyBanHang.BLL;
using QuanLyBanHang.DTO;
using System.Data;

namespace QuanLyBanHang.GUI
{
    public class frmKhachHang : Form
    {
        private DataGridView dgv = null!;
        private TextBox txtSearch = null!;
        private KhachHangBLL bll = new KhachHangBLL();

        public frmKhachHang() { InitializeComponent(); LoadData(); }

        private void InitializeComponent()
        {
            this.ApplyModernStyle();
            this.Text = "👥 QUẢN LÝ KHÁCH HÀNG";

            // Modern Header
            txtSearch = new TextBox { Width = 300, Font = new Font("Segoe UI", 11), PlaceholderText = "🔍 Tìm tên hoặc mã..." };
            txtSearch.TextChanged += (s, e) => { dgv.DataSource = string.IsNullOrWhiteSpace(txtSearch.Text) ? bll.GetAll() : bll.Search(txtSearch.Text.Trim()); };
            var pnlHeader = UIHelper.CreateHeader("Quản lý Khách hàng", txtSearch);

            // Action Bar
            var pnlActions = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 50, Padding = new Padding(20, 5, 20, 5), BackColor = Color.White };
            pnlActions.Controls.Add(UIHelper.CreateActionButton("➕ Thêm mới", UIHelper.clrPrimary, BtnThem_Click));
            pnlActions.Controls.Add(UIHelper.CreateActionButton("✏️ Sửa", UIHelper.clrAccent, BtnSua_Click));
            pnlActions.Controls.Add(UIHelper.CreateActionButton("🗑️ Xóa", UIHelper.clrDanger, BtnXoa_Click));
            
            var btnRefresh = UIHelper.CreateActionButton("🔄 Làm mới", Color.Gray, (s, e) => LoadData());
            btnRefresh.Width = 100; pnlActions.Controls.Add(btnRefresh);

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
                    dgv.Columns["MaKhachHang"].HeaderText = "Mã KH";
                    dgv.Columns["TenKhachHang"].HeaderText = "Tên khách hàng";
                    dgv.Columns["DiaChi"].HeaderText = "Địa chỉ";
                    dgv.Columns["SoDienThoai"].HeaderText = "SĐT";
                    dgv.Columns["GioiTinh"].HeaderText = "Giới tính";
                    dgv.Columns["MaSoThue"].HeaderText = "Mã số thuế";
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        private void BtnThem_Click(object? sender, EventArgs e) { using var frm = new frmKhachHangDialog(); if (frm.ShowDialog() == DialogResult.OK) LoadData(); }
        private void BtnSua_Click(object? sender, EventArgs e)
        {
            if (dgv.CurrentRow == null) { MessageBox.Show("Vui lòng chọn một dòng."); return; }
            var r = dgv.CurrentRow;
            var kh = new KhachHangDTO
            {
                MaKhachHang = r.Cells["MaKhachHang"].Value?.ToString() ?? "",
                TenKhachHang = r.Cells["TenKhachHang"].Value?.ToString() ?? "",
                DiaChi = r.Cells["DiaChi"].Value?.ToString(),
                SoDienThoai = r.Cells["SoDienThoai"].Value?.ToString(),
                GioiTinh = r.Cells["GioiTinh"].Value?.ToString(),
                MaSoThue = r.Cells["MaSoThue"].Value?.ToString()
            };
            using var frm = new frmKhachHangDialog(kh); if (frm.ShowDialog() == DialogResult.OK) LoadData();
        }

        private void BtnXoa_Click(object? sender, EventArgs e)
        {
            if (dgv.CurrentRow == null) return;
            string ma = dgv.CurrentRow.Cells["MaKhachHang"].Value?.ToString() ?? "";
            if (MessageBox.Show($"Xóa khách hàng '{ma}'?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try { bll.Delete(ma); LoadData(); }
                catch (Exception ex) { MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
        }
    }

    public class frmKhachHangDialog : Form
    {
        private TextBox txtMa = null!, txtTen = null!, txtDiaChi = null!, txtSDT = null!, txtMST = null!;
        private ComboBox cboGioiTinh = null!;
        private bool _isEdit; private KhachHangDTO? _existing; private KhachHangBLL bll = new KhachHangBLL();

        public frmKhachHangDialog(KhachHangDTO? existing = null) { _existing = existing; _isEdit = existing != null; InitializeComponent(); if (_isEdit) FillData(); }

        private void InitializeComponent()
        {
            this.ApplyModernStyle();
            this.Text = _isEdit ? "SỬA KHÁCH HÀNG" : "THÊM KHÁCH HÀNG"; 
            this.Size = new Size(450, 420);
            this.StartPosition = FormStartPosition.CenterParent; 
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false; this.MinimizeBox = false;

            var pnlMain = new Panel { Dock = DockStyle.Fill, Padding = new Padding(30) };
            int y = 0;
            AddF(pnlMain, "Mã KH:", ref y, out txtMa); if (_isEdit) txtMa.ReadOnly = true;
            AddF(pnlMain, "Tên KH:", ref y, out txtTen);
            AddF(pnlMain, "Địa chỉ:", ref y, out txtDiaChi);
            AddF(pnlMain, "SĐT:", ref y, out txtSDT);
            AddF(pnlMain, "Mã số thuế:", ref y, out txtMST);

            pnlMain.Controls.Add(new Label { Text = "Giới tính:", Location = new Point(0, y + 3), AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = UIHelper.clrTextBase });
            cboGioiTinh = new ComboBox { Location = new Point(130, y), Size = new Size(260, 28), Font = new Font("Segoe UI", 11), DropDownStyle = ComboBoxStyle.DropDownList };
            cboGioiTinh.Items.AddRange(new object[] { "Nam", "Nữ" });
            cboGioiTinh.SelectedIndex = 0;
            pnlMain.Controls.Add(cboGioiTinh); y += 50;

            var btnOK = UIHelper.CreateActionButton("Xác nhận", UIHelper.clrPrimary, BtnOK_Click);
            btnOK.Location = new Point(130, y);
            var btnCancel = UIHelper.CreateActionButton("Hủy", Color.Gray, (s, e) => this.Close());
            btnCancel.Location = new Point(270, y);
            
            pnlMain.Controls.AddRange(new Control[] { btnOK, btnCancel });
            this.Controls.Add(pnlMain);
        }

        private void AddF(Panel p, string l, ref int y, out TextBox t)
        {
            p.Controls.Add(new Label { Text = l, Location = new Point(0, y + 3), AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = UIHelper.clrTextBase });
            t = new TextBox { Location = new Point(130, y), Size = new Size(260, 30), Font = new Font("Segoe UI", 11), BorderStyle = BorderStyle.FixedSingle };
            p.Controls.Add(t); y += 40;
        }

        private void FillData()
        {
            if (_existing == null) return;
            txtMa.Text = _existing.MaKhachHang; txtTen.Text = _existing.TenKhachHang;
            txtDiaChi.Text = _existing.DiaChi; txtSDT.Text = _existing.SoDienThoai;
            txtMST.Text = _existing.MaSoThue;
            if (_existing.GioiTinh != null) cboGioiTinh.SelectedItem = _existing.GioiTinh;
        }

        private void BtnOK_Click(object? sender, EventArgs e)
        {
            try {
                var kh = new KhachHangDTO { MaKhachHang = txtMa.Text.Trim(), TenKhachHang = txtTen.Text.Trim(), DiaChi = txtDiaChi.Text.Trim(), SoDienThoai = txtSDT.Text.Trim(), GioiTinh = cboGioiTinh.SelectedItem?.ToString(), MaSoThue = txtMST.Text.Trim() };
                if (_isEdit) bll.Update(kh); else bll.Insert(kh);
                this.DialogResult = DialogResult.OK; this.Close();
            } catch (Exception ex) { MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
    }
}
