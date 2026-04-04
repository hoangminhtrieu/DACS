using QuanLyBanHang.BLL;
using QuanLyBanHang.DTO;
using System.Data;

namespace QuanLyBanHang.GUI
{
    public class frmDanhMuc : Form
    {
        private DataGridView dgv = null!;
        private TextBox txtSearch = null!;
        private DanhMucBLL bll = new();

        public frmDanhMuc() { InitializeComponent(); LoadData(); }

        private void InitializeComponent()
        {
            this.ApplyModernStyle();
            this.Text = "📁 QUẢN LÝ DANH MỤC";

            // Modern Header
            txtSearch = new TextBox { Width = 300, Font = new Font("Segoe UI", 11), PlaceholderText = "🔍 Tìm mã hoặc tên danh mục..." };
            txtSearch.TextChanged += (s, e) => { dgv.DataSource = string.IsNullOrWhiteSpace(txtSearch.Text) ? bll.GetAll() : bll.Search(txtSearch.Text.Trim()); };
            var pnlHeader = UIHelper.CreateHeader("Quản lý Danh mục", txtSearch);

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
                    dgv.Columns["MaDanhMuc"].HeaderText = "Mã Danh Mục";
                    dgv.Columns["TenDanhMuc"].HeaderText = "Tên Danh Mục";
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        private void BtnThem_Click(object? s, EventArgs e) { using var f = new frmDanhMucDialog(); if (f.ShowDialog() == DialogResult.OK) LoadData(); }
        private void BtnSua_Click(object? s, EventArgs e)
        {
            if (dgv.CurrentRow == null) { MessageBox.Show("Vui lòng chọn một dòng."); return; }
            var r = dgv.CurrentRow;
            var dm = new DanhMucDTO
            {
                MaDanhMuc = r.Cells["MaDanhMuc"].Value?.ToString() ?? "",
                TenDanhMuc = r.Cells["TenDanhMuc"].Value?.ToString() ?? ""
            };
            // Không cho sửa DM00
            if (dm.MaDanhMuc == "DM00") { MessageBox.Show("Không thể sửa danh mục mặc định."); return; }
            using var f = new frmDanhMucDialog(dm); if (f.ShowDialog() == DialogResult.OK) LoadData();
        }
        private void BtnXoa_Click(object? s, EventArgs e)
        {
            if (dgv.CurrentRow == null) return;
            string ma = dgv.CurrentRow.Cells["MaDanhMuc"].Value?.ToString() ?? "";
            if (ma == "DM00") { MessageBox.Show("Không thể xóa danh mục mặc định."); return; }

            if (MessageBox.Show($"Bạn có chắc chắn muốn xóa danh mục '{ma}'?\nCác sản phẩm thuộc danh mục này sẽ được chuyển về 'Chưa phân loại'.", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            { 
                try { bll.Delete(ma); LoadData(); } 
                catch (Exception ex) { MessageBox.Show(ex.Message); } 
            }
        }
    }

    public class frmDanhMucDialog : Form
    {
        private TextBox txtMa = null!, txtTen = null!;
        private bool _isEdit; private DanhMucDTO? _ex; private DanhMucBLL bll = new();

        public frmDanhMucDialog(DanhMucDTO? ex = null) { _ex = ex; _isEdit = ex != null; InitializeComponent(); if (_isEdit) FillData(); }

        private void InitializeComponent()
        {
            this.ApplyModernStyle();
            this.Text = _isEdit ? "SỬA DANH MỤC" : "THÊM DANH MỤC"; 
            this.Size = new Size(450, 250);
            this.StartPosition = FormStartPosition.CenterParent; 
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false; this.MinimizeBox = false;

            var pnlMain = new Panel { Dock = DockStyle.Fill, Padding = new Padding(30) };
            int y = 0;
            
            pnlMain.Controls.Add(new Label { Text = "Mã DM:", Location = new Point(0, y + 3), AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = UIHelper.clrTextBase });
            txtMa = new TextBox { Location = new Point(100, y), Size = new Size(290, 30), Font = new Font("Segoe UI", 11), BorderStyle = BorderStyle.FixedSingle };
            if (_isEdit) txtMa.ReadOnly = true;
            pnlMain.Controls.Add(txtMa); y += 45;

            pnlMain.Controls.Add(new Label { Text = "Tên DM:", Location = new Point(0, y + 3), AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = UIHelper.clrTextBase });
            txtTen = new TextBox { Location = new Point(100, y), Size = new Size(290, 30), Font = new Font("Segoe UI", 11), BorderStyle = BorderStyle.FixedSingle };
            pnlMain.Controls.Add(txtTen); y += 50;

            var btnOK = UIHelper.CreateActionButton("Xác nhận", UIHelper.clrPrimary, BtnOK_Click);
            btnOK.Location = new Point(100, y);
            var btnC = UIHelper.CreateActionButton("Hủy", Color.Gray, (s, e) => this.Close());
            btnC.Location = new Point(240, y);
            
            pnlMain.Controls.AddRange(new Control[] { btnOK, btnC });
            this.Controls.Add(pnlMain);
        }

        private void FillData()
        {
            if (_ex == null) return;
            txtMa.Text = _ex.MaDanhMuc; txtTen.Text = _ex.TenDanhMuc;
        }

        private void BtnOK_Click(object? s, EventArgs e)
        {
            try
            {
                var dm = new DanhMucDTO { MaDanhMuc = txtMa.Text.Trim(), TenDanhMuc = txtTen.Text.Trim() };
                if (_isEdit) bll.Update(dm); else bll.Insert(dm);
                this.DialogResult = DialogResult.OK; this.Close();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
    }
}
