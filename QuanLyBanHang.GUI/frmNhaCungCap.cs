using QuanLyBanHang.BLL;
using QuanLyBanHang.DTO;
using System.Data;

namespace QuanLyBanHang.GUI
{
    public class frmNhaCungCap : Form
    {
        private DataGridView dgv = null!;
        private TextBox txtSearch = null!;
        private NhaCungCapBLL bll = new NhaCungCapBLL();

        public frmNhaCungCap() { InitializeComponent(); LoadData(); }

        private void InitializeComponent()
        {
            this.ApplyModernStyle();
            this.Text = "🏢 QUẢN LÝ NHÀ CUNG CẤP";

            txtSearch = new TextBox { Width = 300, Font = new Font("Segoe UI", 11), PlaceholderText = "🔍 Tìm tên hoặc mã..." };
            txtSearch.TextChanged += (s, e) => { dgv.DataSource = string.IsNullOrWhiteSpace(txtSearch.Text) ? bll.GetAll() : bll.Search(txtSearch.Text.Trim()); };
            var pnlHeader = UIHelper.CreateHeader("Nhà Cung Cấp", txtSearch);

            var pnlActions = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 50, Padding = new Padding(20, 5, 20, 5), BackColor = Color.White };
            pnlActions.Controls.Add(UIHelper.CreateActionButton("➕ Thêm mới", UIHelper.clrPrimary, BtnThem_Click));
            pnlActions.Controls.Add(UIHelper.CreateActionButton("✏️ Sửa", UIHelper.clrAccent, BtnSua_Click));
            pnlActions.Controls.Add(UIHelper.CreateActionButton("🗑️ Xóa", UIHelper.clrDanger, BtnXoa_Click));
            pnlActions.Controls.Add(UIHelper.CreateActionButton("🔄 Làm mới", Color.Gray, (s, e) => LoadData()));

            dgv = UIHelper.CreateModernDGV();
            dgv.Dock = DockStyle.Fill;

            this.Controls.Add(dgv);
            this.Controls.Add(pnlActions);
            this.Controls.Add(pnlHeader);
        }

        private void LoadData()
        {
            try {
                dgv.DataSource = bll.GetAll();
                if (dgv.Columns.Count > 0) {
                    dgv.Columns["MaNhaCungCap"].HeaderText = "Mã NCC";
                    dgv.Columns["TenNhaCungCap"].HeaderText = "Tên nhà cung cấp";
                    dgv.Columns["DiaChi"].HeaderText = "Địa chỉ";
                    dgv.Columns["SoDienThoai"].HeaderText = "SĐT";
                }
            } catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        private void BtnThem_Click(object? sender, EventArgs e) { using var frm = new frmNhaCungCapDialog(); if (frm.ShowDialog() == DialogResult.OK) LoadData(); }
        private void BtnSua_Click(object? sender, EventArgs e)
        {
            if (dgv.CurrentRow == null) { MessageBox.Show("Vui lòng chọn một dòng."); return; }
            var r = dgv.CurrentRow;
            var ncc = new NhaCungCapDTO { MaNhaCungCap = r.Cells["MaNhaCungCap"].Value?.ToString() ?? "", TenNhaCungCap = r.Cells["TenNhaCungCap"].Value?.ToString() ?? "", DiaChi = r.Cells["DiaChi"].Value?.ToString(), SoDienThoai = r.Cells["SoDienThoai"].Value?.ToString() };
            using var frm = new frmNhaCungCapDialog(ncc); if (frm.ShowDialog() == DialogResult.OK) LoadData();
        }
        private void BtnXoa_Click(object? sender, EventArgs e)
        {
            if (dgv.CurrentRow == null) return;
            string ma = dgv.CurrentRow.Cells["MaNhaCungCap"].Value?.ToString() ?? "";
            if (MessageBox.Show($"Xóa NCC '{ma}'?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            { try { bll.Delete(ma); LoadData(); } catch (Exception ex) { MessageBox.Show(ex.Message); } }
        }
    }

    public class frmNhaCungCapDialog : Form
    {
        private TextBox txtMa = null!, txtTen = null!, txtDiaChi = null!, txtSDT = null!;
        private bool _isEdit; private NhaCungCapDTO? _existing; private NhaCungCapBLL bll = new NhaCungCapBLL();

        public frmNhaCungCapDialog(NhaCungCapDTO? existing = null) { _existing = existing; _isEdit = existing != null; InitializeComponent(); if (_isEdit) FillData(); }

        private void InitializeComponent()
        {
            this.ApplyModernStyle();
            this.Text = _isEdit ? "SỬA NCC" : "THÊM NCC MỚI";
            this.Size = new Size(450, 320); this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog; this.MaximizeBox = false; this.MinimizeBox = false;

            var pnlMain = new Panel { Dock = DockStyle.Fill, Padding = new Padding(30) };
            int y = 0;
            AddF(pnlMain, "Mã NCC:", ref y, out txtMa); if (_isEdit) txtMa.ReadOnly = true;
            AddF(pnlMain, "Tên NCC:", ref y, out txtTen);
            AddF(pnlMain, "Địa chỉ:", ref y, out txtDiaChi);
            AddF(pnlMain, "SĐT:", ref y, out txtSDT);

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

        private void FillData() { if (_existing != null) { txtMa.Text = _existing.MaNhaCungCap; txtTen.Text = _existing.TenNhaCungCap; txtDiaChi.Text = _existing.DiaChi; txtSDT.Text = _existing.SoDienThoai; } }

        private void BtnOK_Click(object? sender, EventArgs e)
        {
            try {
                var ncc = new NhaCungCapDTO { MaNhaCungCap = txtMa.Text.Trim(), TenNhaCungCap = txtTen.Text.Trim(), DiaChi = txtDiaChi.Text.Trim(), SoDienThoai = txtSDT.Text.Trim() };
                if (_isEdit) bll.Update(ncc); else bll.Insert(ncc);
                this.DialogResult = DialogResult.OK; this.Close();
            } catch (Exception ex) { MessageBox.Show(ex.Message); }
        }
    }
}
