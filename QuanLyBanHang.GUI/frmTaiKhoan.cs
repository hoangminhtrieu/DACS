using QuanLyBanHang.BLL;
using QuanLyBanHang.DTO;
using System.Data;

namespace QuanLyBanHang.GUI
{
    public class frmTaiKhoan : Form
    {
        private DataGridView dgv = null!;
        private TaiKhoanBLL bll = new();

        public frmTaiKhoan() { InitializeComponent(); LoadData(); }

        private void InitializeComponent()
        {
            this.ApplyModernStyle();
            this.Text = "👤 QUẢN LÝ TÀI KHOẢN";

            var pnlHeader = UIHelper.CreateHeader("Quản lý Tài khoản");

            var pnlActions = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 50, Padding = new Padding(20, 5, 20, 5), BackColor = Color.White };
            pnlActions.Controls.Add(UIHelper.CreateActionButton("➕ Thêm mới", UIHelper.clrPrimary, BtnThem_Click));
            pnlActions.Controls.Add(UIHelper.CreateActionButton("✏️ Sửa", UIHelper.clrAccent, BtnSua_Click));
            pnlActions.Controls.Add(UIHelper.CreateActionButton("🗑️ Xóa", UIHelper.clrDanger, BtnXoa_Click));
            pnlActions.Controls.Add(UIHelper.CreateActionButton("🔒 Khóa/Mở", UIHelper.clrWarning, BtnKhoa_Click));
            pnlActions.Controls.Add(UIHelper.CreateActionButton("🔄 Làm mới", Color.Gray, (s, e) => LoadData()));

            dgv = UIHelper.CreateModernDGV();
            dgv.Dock = DockStyle.Fill;
            dgv.CellFormatting += (s, e) =>
            {
                if (e.ColumnIndex >= 0 && dgv.Columns[e.ColumnIndex].Name == "TrangThai" && e.Value?.ToString() == "Locked")
                {
                    e.CellStyle!.ForeColor = UIHelper.clrDanger;
                    e.CellStyle!.Font = new Font(dgv.Font, FontStyle.Bold);
                }
            };

            this.Controls.Add(dgv);
            this.Controls.Add(pnlActions);
            this.Controls.Add(pnlHeader);
        }

        private void LoadData()
        {
            try {
                dgv.DataSource = bll.GetAll();
                if (dgv.Columns.Count > 0) {
                    dgv.Columns["Username"].HeaderText = "Tên đăng nhập";
                    dgv.Columns["Password"].HeaderText = "Mật khẩu";
                    dgv.Columns["HoTen"].HeaderText = "Họ tên";
                    dgv.Columns["DiaChi"].HeaderText = "Địa chỉ";
                    dgv.Columns["NgaySinh"].HeaderText = "Ngày sinh";
                    dgv.Columns["SoDienThoai"].HeaderText = "SĐT";
                    dgv.Columns["GioiTinh"].HeaderText = "Giới tính";
                    dgv.Columns["VaiTro"].HeaderText = "Vai trò";
                    dgv.Columns["TrangThai"].HeaderText = "Trạng thái";
                }
            } catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        private void BtnThem_Click(object? sender, EventArgs e) { using var f = new frmTaiKhoanDialog(); if (f.ShowDialog() == DialogResult.OK) LoadData(); }
        private void BtnSua_Click(object? sender, EventArgs e)
        {
            if (dgv.CurrentRow == null) { MessageBox.Show("Chọn một dòng."); return; }
            var r = dgv.CurrentRow;
            var tk = new TaiKhoanDTO { Username = r.Cells["Username"].Value?.ToString() ?? "", Password = r.Cells["Password"].Value?.ToString() ?? "", HoTen = r.Cells["HoTen"].Value?.ToString() ?? "", DiaChi = r.Cells["DiaChi"].Value?.ToString(), NgaySinh = r.Cells["NgaySinh"].Value == DBNull.Value ? null : Convert.ToDateTime(r.Cells["NgaySinh"].Value), SoDienThoai = r.Cells["SoDienThoai"].Value?.ToString(), GioiTinh = r.Cells["GioiTinh"].Value?.ToString(), VaiTro = r.Cells["VaiTro"].Value?.ToString() ?? "NhanVien", TrangThai = r.Cells["TrangThai"].Value?.ToString() ?? "Active" };
            using var f = new frmTaiKhoanDialog(tk); if (f.ShowDialog() == DialogResult.OK) LoadData();
        }
        private void BtnXoa_Click(object? sender, EventArgs e)
        {
            if (dgv.CurrentRow == null) return;
            string u = dgv.CurrentRow.Cells["Username"].Value?.ToString() ?? "";
            if (MessageBox.Show($"Xóa tài khoản '{u}'?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            { try { bll.Delete(u); LoadData(); } catch (Exception ex) { MessageBox.Show(ex.Message); } }
        }
        private void BtnKhoa_Click(object? sender, EventArgs e)
        {
            if (dgv.CurrentRow == null) return;
            string u = dgv.CurrentRow.Cells["Username"].Value?.ToString() ?? "";
            string tt = dgv.CurrentRow.Cells["TrangThai"].Value?.ToString() ?? "";
            try {
                if (tt == "Active") { bll.KhoaTaiKhoan(u); MessageBox.Show("Đã khóa tài khoản."); }
                else { bll.MoKhoaTaiKhoan(u); MessageBox.Show("Đã mở khóa."); }
                LoadData();
            } catch (Exception ex) { MessageBox.Show(ex.Message); }
        }
    }

    public class frmTaiKhoanDialog : Form
    {
        private TextBox txtU = null!, txtP = null!, txtHT = null!, txtDC = null!, txtSDT = null!;
        private DateTimePicker dtpNS = null!;
        private ComboBox cboGT = null!, cboVT = null!;
        private bool _isEdit; private TaiKhoanDTO? _ex; private TaiKhoanBLL bll = new();

        public frmTaiKhoanDialog(TaiKhoanDTO? existing = null) { _ex = existing; _isEdit = existing != null; InitializeComponent(); if (_isEdit) FillData(); }

        private void InitializeComponent()
        {
            this.ApplyModernStyle();
            this.Text = _isEdit ? "SỬA TÀI KHOẢN" : "THÊM TÀI KHOẢN"; 
            this.Size = new Size(500, 520);
            this.StartPosition = FormStartPosition.CenterParent; 
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false; this.MinimizeBox = false;

            var pnlMain = new Panel { Dock = DockStyle.Fill, Padding = new Padding(30) };
            int y = 0;
            AddF(pnlMain, "Username:", ref y, out txtU); if (_isEdit) txtU.ReadOnly = true;
            AddF(pnlMain, "Mật khẩu:", ref y, out txtP);
            AddF(pnlMain, "Họ tên:", ref y, out txtHT);
            AddF(pnlMain, "Địa chỉ:", ref y, out txtDC);
            AddF(pnlMain, "SĐT:", ref y, out txtSDT);

            pnlMain.Controls.Add(new Label { Text = "Ngày sinh:", Location = new Point(0, y + 3), AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = UIHelper.clrTextBase });
            dtpNS = new DateTimePicker { Location = new Point(140, y), Size = new Size(260, 28), Font = new Font("Segoe UI", 11), Format = DateTimePickerFormat.Short };
            pnlMain.Controls.Add(dtpNS); y += 40;

            pnlMain.Controls.Add(new Label { Text = "Giới tính:", Location = new Point(0, y + 3), AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold) });
            cboGT = new ComboBox { Location = new Point(140, y), Size = new Size(260, 28), Font = new Font("Segoe UI", 11), DropDownStyle = ComboBoxStyle.DropDownList };
            cboGT.Items.AddRange(new object[] { "Nam", "Nữ" }); cboGT.SelectedIndex = 0;
            pnlMain.Controls.Add(cboGT); y += 40;

            pnlMain.Controls.Add(new Label { Text = "Vai trò:", Location = new Point(0, y + 3), AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold) });
            cboVT = new ComboBox { Location = new Point(140, y), Size = new Size(260, 28), Font = new Font("Segoe UI", 11), DropDownStyle = ComboBoxStyle.DropDownList };
            cboVT.Items.AddRange(new object[] { "Admin", "NhanVien" }); cboVT.SelectedIndex = 1;
            pnlMain.Controls.Add(cboVT); y += 50;

            var btnOK = UIHelper.CreateActionButton("Xác nhận", UIHelper.clrPrimary, BtnOK_Click);
            btnOK.Location = new Point(140, y);
            var btnC = UIHelper.CreateActionButton("Hủy", Color.Gray, (s, e) => this.Close());
            btnC.Location = new Point(280, y);
            
            pnlMain.Controls.AddRange(new Control[] { btnOK, btnC });
            this.Controls.Add(pnlMain);
        }

        private void AddF(Panel p, string l, ref int y, out TextBox t)
        {
            p.Controls.Add(new Label { Text = l, Location = new Point(0, y + 3), AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = UIHelper.clrTextBase });
            t = new TextBox { Location = new Point(140, y), Size = new Size(260, 30), Font = new Font("Segoe UI", 11), BorderStyle = BorderStyle.FixedSingle };
            p.Controls.Add(t); y += 40;
        }

        private void FillData()
        {
            if (_ex == null) return;
            txtU.Text = _ex.Username; txtP.Text = _ex.Password; txtHT.Text = _ex.HoTen;
            txtDC.Text = _ex.DiaChi; txtSDT.Text = _ex.SoDienThoai;
            if (_ex.NgaySinh.HasValue) dtpNS.Value = _ex.NgaySinh.Value;
            if (_ex.GioiTinh != null) cboGT.SelectedItem = _ex.GioiTinh;
            cboVT.SelectedItem = _ex.VaiTro;
        }

        private void BtnOK_Click(object? sender, EventArgs e)
        {
            try {
                var tk = new TaiKhoanDTO { Username = txtU.Text.Trim(), Password = txtP.Text.Trim(), HoTen = txtHT.Text.Trim(), DiaChi = txtDC.Text.Trim(), NgaySinh = dtpNS.Value.Date, SoDienThoai = txtSDT.Text.Trim(), GioiTinh = cboGT.SelectedItem?.ToString(), VaiTro = cboVT.SelectedItem?.ToString() ?? "NhanVien", TrangThai = _ex?.TrangThai ?? "Active" };
                if (_isEdit) bll.Update(tk); else bll.Insert(tk);
                this.DialogResult = DialogResult.OK; this.Close();
            } catch (Exception ex) { MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
    }
}
