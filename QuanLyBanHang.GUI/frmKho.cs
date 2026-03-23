using QuanLyBanHang.BLL;
using QuanLyBanHang.DTO;
using System.Data;

namespace QuanLyBanHang.GUI
{
    public class frmKho : Form
    {
        private DataGridView dgv = null!;
        private KhoBLL bll = new KhoBLL();

        public frmKho() { InitializeComponent(); LoadData(); }

        private void InitializeComponent()
        {
            this.ApplyModernStyle();
            this.Text = "🏢 QUẢN LÝ KHO HÀNG";

            var pnlHeader = UIHelper.CreateHeader("Quản lý Kho hàng");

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
            try { dgv.DataSource = bll.GetAll(); if (dgv.Columns.Count > 0) { dgv.Columns["MaKho"].HeaderText = "Mã kho"; dgv.Columns["TenKho"].HeaderText = "Tên kho"; } }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        private void BtnThem_Click(object? sender, EventArgs e) { using var frm = new frmKhoDialog(); if (frm.ShowDialog() == DialogResult.OK) LoadData(); }
        private void BtnSua_Click(object? sender, EventArgs e)
        {
            if (dgv.CurrentRow == null) { MessageBox.Show("Vui lòng chọn một dòng."); return; }
            var kho = new KhoDTO { MaKho = dgv.CurrentRow.Cells["MaKho"].Value?.ToString() ?? "", TenKho = dgv.CurrentRow.Cells["TenKho"].Value?.ToString() ?? "" };
            using var frm = new frmKhoDialog(kho); if (frm.ShowDialog() == DialogResult.OK) LoadData();
        }
        private void BtnXoa_Click(object? sender, EventArgs e)
        {
            if (dgv.CurrentRow == null) return;
            string ma = dgv.CurrentRow.Cells["MaKho"].Value?.ToString() ?? "";
            if (MessageBox.Show($"Xóa kho '{ma}'?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            { try { bll.Delete(ma); LoadData(); } catch (Exception ex) { MessageBox.Show(ex.Message); } }
        }
    }

    public class frmKhoDialog : Form
    {
        private TextBox txtMa = null!, txtTen = null!;
        private bool _isEdit; private KhoDTO? _existing; private KhoBLL bll = new KhoBLL();

        public frmKhoDialog(KhoDTO? existing = null) { _existing = existing; _isEdit = existing != null; InitializeComponent(); if (_isEdit) FillData(); }

        private void InitializeComponent()
        {
            this.ApplyModernStyle();
            this.Text = _isEdit ? "SỬA KHO" : "THÊM KHO MỚI";
            this.Size = new Size(450, 220); this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog; this.MaximizeBox = false; this.MinimizeBox = false;

            var pnlMain = new Panel { Dock = DockStyle.Fill, Padding = new Padding(30) };
            int y = 0;
            pnlMain.Controls.Add(new Label { Text = "Mã kho:", Location = new Point(0, y + 3), AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = UIHelper.clrTextBase });
            txtMa = new TextBox { Location = new Point(130, y), Size = new Size(260, 30), Font = new Font("Segoe UI", 11), BorderStyle = BorderStyle.FixedSingle };
            if (_isEdit) txtMa.ReadOnly = true;
            pnlMain.Controls.Add(txtMa); y += 45;

            pnlMain.Controls.Add(new Label { Text = "Tên kho:", Location = new Point(0, y + 3), AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = UIHelper.clrTextBase });
            txtTen = new TextBox { Location = new Point(130, y), Size = new Size(260, 30), Font = new Font("Segoe UI", 11), BorderStyle = BorderStyle.FixedSingle };
            pnlMain.Controls.Add(txtTen); y += 50;

            var btnOK = UIHelper.CreateActionButton("Xác nhận", UIHelper.clrPrimary, (s, e) => {
                try {
                    var kho = new KhoDTO { MaKho = txtMa.Text.Trim(), TenKho = txtTen.Text.Trim() };
                    if (_isEdit) bll.Update(kho); else bll.Insert(kho);
                    this.DialogResult = DialogResult.OK; this.Close();
                } catch (Exception ex) { MessageBox.Show(ex.Message); }
            });
            btnOK.Location = new Point(130, y);
            var btnCancel = UIHelper.CreateActionButton("Hủy", Color.Gray, (s, e) => this.Close());
            btnCancel.Location = new Point(270, y);
            
            pnlMain.Controls.AddRange(new Control[] { btnOK, btnCancel });
            this.Controls.Add(pnlMain);
        }

        private void FillData() { if (_existing != null) { txtMa.Text = _existing.MaKho; txtTen.Text = _existing.TenKho; } }
    }
}
