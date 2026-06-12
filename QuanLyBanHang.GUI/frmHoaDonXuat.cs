using QuanLyBanHang.BLL;
using QuanLyBanHang.DTO;
using System.Data;
using System.Drawing.Printing;

namespace QuanLyBanHang.GUI
{
    public class frmHoaDonXuat : Form
    {
        private TextBox txtSoPhieu = null!;
        private ComboBox cboKhachHang = null!, cboKho = null!, cboSanPham = null!;
        private DateTimePicker dtpNgay = null!;
        private NumericUpDown numSoLuong = null!, numDonGia = null!, numChietKhau = null!, numThue = null!;
        private Button btnThemSP = null!, btnLuu = null!, btnIn = null!, btnXoaDong = null!;
        private DataGridView dgvChiTiet = null!, dgvDanhSach = null!;
        private Label lblTongTien = null!;
        private SplitContainer splitContainer = null!;
        private HoaDonXuatBLL bll = new();
        private KhachHangBLL khBLL = new();
        private KhoBLL khoBLL = new();
        private SanPhamBLL spBLL = new();
        private DataTable dtChiTiet = null!;

        public frmHoaDonXuat()
        {
            InitChiTietTable();
            InitializeComponent();
            LoadCombos();
            LoadDanhSach();
        }

        private void InitChiTietTable()
        {
            dtChiTiet = new DataTable();
            dtChiTiet.Columns.Add("MaKho", typeof(string));
            dtChiTiet.Columns.Add("MaSanPham", typeof(string));
            dtChiTiet.Columns.Add("TenSanPham", typeof(string));
            dtChiTiet.Columns.Add("SoLuong", typeof(int));
            dtChiTiet.Columns.Add("DonGia", typeof(decimal));
            dtChiTiet.Columns.Add("ChietKhau", typeof(decimal));
            dtChiTiet.Columns.Add("ThanhTien", typeof(decimal));
        }

        private void InitializeComponent()
        {
            this.ApplyModernStyle();
            this.Text = "🛒 XUẤT HÀNG";

            splitContainer = new SplitContainer { 
                Dock = DockStyle.Fill, Orientation = Orientation.Horizontal, 
                SplitterDistance = 450, SplitterWidth = 10,
                BackColor = Color.FromArgb(241, 245, 249)
            };

            var pnlTop = new Panel { Dock = DockStyle.Fill, Padding = new Padding(15), BackColor = Color.White };

            var pnlHeader = UIHelper.CreateHeader("Xuất hàng / Bán lẻ");
            pnlHeader.Height = 50;

            // Invoice Info Bar
            var pnlInfo = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 60, Padding = new Padding(10, 10, 10, 5), BackColor = Color.FromArgb(248, 250, 252) };
            
            pnlInfo.Controls.Add(new Label { Text = "Số phiếu:", AutoSize = true, Margin = new Padding(0, 8, 5, 0), Font = new Font("Segoe UI", 10, FontStyle.Bold) });
            txtSoPhieu = new TextBox { Width = 110, Font = new Font("Segoe UI", 11), Text = "PX" + DateTime.Now.ToString("yyMMddHHmm") };
            pnlInfo.Controls.Add(txtSoPhieu);

            pnlInfo.Controls.Add(new Label { Text = "Khách hàng:", AutoSize = true, Margin = new Padding(10, 8, 5, 0), Font = new Font("Segoe UI", 10, FontStyle.Bold) });
            cboKhachHang = new ComboBox { Width = 180, Font = new Font("Segoe UI", 11), DropDownStyle = ComboBoxStyle.DropDownList };
            pnlInfo.Controls.Add(cboKhachHang);

            pnlInfo.Controls.Add(new Label { Text = "Ngày:", AutoSize = true, Margin = new Padding(10, 8, 5, 0), Font = new Font("Segoe UI", 10, FontStyle.Bold) });
            dtpNgay = new DateTimePicker { Width = 120, Font = new Font("Segoe UI", 11), Format = DateTimePickerFormat.Short };
            pnlInfo.Controls.Add(dtpNgay);

            pnlInfo.Controls.Add(new Label { Text = "Thuế:", AutoSize = true, Margin = new Padding(10, 8, 5, 0), Font = new Font("Segoe UI", 10, FontStyle.Bold) });
            numThue = new NumericUpDown { Width = 100, Font = new Font("Segoe UI", 11), Maximum = 1000000000, ThousandsSeparator = true };
            pnlInfo.Controls.Add(numThue);

            // Item Input Bar
            var pnlItemInput = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 65, Padding = new Padding(10, 5, 10, 10), BackColor = Color.FromArgb(248, 250, 252) };
            
            pnlItemInput.Controls.Add(new Label { Text = "Kho:", AutoSize = true, Margin = new Padding(0, 8, 5, 0), Font = new Font("Segoe UI", 9, FontStyle.Bold) });
            cboKho = new ComboBox { Width = 100, Font = new Font("Segoe UI", 10), DropDownStyle = ComboBoxStyle.DropDownList };
            pnlItemInput.Controls.Add(cboKho);

            pnlItemInput.Controls.Add(new Label { Text = "Sản phẩm:", AutoSize = true, Margin = new Padding(10, 8, 5, 0), Font = new Font("Segoe UI", 9, FontStyle.Bold) });
            cboSanPham = new ComboBox { Width = 180, Font = new Font("Segoe UI", 10), DropDownStyle = ComboBoxStyle.DropDownList };
            cboSanPham.SelectedIndexChanged += (s, e) => {
                if (cboSanPham.SelectedValue == null) return;
                try { DataTable dt = spBLL.GetByMa(cboSanPham.SelectedValue.ToString()!); if (dt.Rows.Count > 0) numDonGia.Value = Convert.ToDecimal(dt.Rows[0]["DonGia"]); } catch { }
            };
            pnlItemInput.Controls.Add(cboSanPham);

            pnlItemInput.Controls.Add(new Label { Text = "SL:", AutoSize = true, Margin = new Padding(10, 8, 5, 0), Font = new Font("Segoe UI", 9, FontStyle.Bold) });
            numSoLuong = new NumericUpDown { Width = 60, Font = new Font("Segoe UI", 10), Minimum = 1, Maximum = 10000, Value = 1 };
            pnlItemInput.Controls.Add(numSoLuong);

            pnlItemInput.Controls.Add(new Label { Text = "Giá:", AutoSize = true, Margin = new Padding(10, 8, 5, 0), Font = new Font("Segoe UI", 9, FontStyle.Bold) });
            numDonGia = new NumericUpDown { Width = 110, Font = new Font("Segoe UI", 10), Maximum = 1000000000, ThousandsSeparator = true };
            pnlItemInput.Controls.Add(numDonGia);

            btnThemSP = UIHelper.CreateActionButton("➕", UIHelper.clrPrimary, (s, e) => {
                if (cboKho.SelectedValue == null || cboSanPham.SelectedValue == null) { MessageBox.Show("Chọn kho và SP."); return; }
                decimal thanhTien = (int)numSoLuong.Value * numDonGia.Value * (1 - numChietKhau.Value / 100);
                dtChiTiet.Rows.Add(cboKho.SelectedValue.ToString(), cboSanPham.SelectedValue.ToString(), cboSanPham.Text, (int)numSoLuong.Value, numDonGia.Value, numChietKhau.Value, thanhTien);
                UpdateTongTien();
            });
            btnThemSP.Width = 45; pnlItemInput.Controls.Add(btnThemSP);

            btnXoaDong = UIHelper.CreateActionButton("🗑️", UIHelper.clrDanger, (s, e) =>
            {
                if (dgvChiTiet.CurrentRow == null || dgvChiTiet.CurrentRow.IsNewRow) return;
                var ds = dgvChiTiet.DataSource as DataTable;
                if (ds == null) return;
                int idx = dgvChiTiet.CurrentRow.Index;
                if (idx >= 0 && idx < ds.Rows.Count)
                {
                    ds.Rows.RemoveAt(idx);
                    // Sync dtChiTiet nếu DataSource bị đổi
                    if (!ReferenceEquals(ds, dtChiTiet)) dtChiTiet = ds;
                    UpdateTongTien();
                }
            });
            btnXoaDong.Width = 45; pnlItemInput.Controls.Add(btnXoaDong);

            dgvChiTiet = UIHelper.CreateModernDGV();
            dgvChiTiet.Dock = DockStyle.Fill;
            dgvChiTiet.DataSource = dtChiTiet;

            var pnlFooter = new Panel { Dock = DockStyle.Bottom, Height = 60, BackColor = Color.White, Padding = new Padding(10) };
            lblTongTien = new Label { Text = "Tổng cộng: 0 đ", Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = UIHelper.clrDanger, Location = new Point(10, 15), AutoSize = true };
            
            btnIn = UIHelper.CreateActionButton("🖨️ In hóa đơn", Color.Gray, BtnIn_Click);
            btnIn.Dock = DockStyle.Right; btnIn.Width = 140;
            
            btnLuu = UIHelper.CreateActionButton("🛒 XUẤT HÀNG / THANH TOÁN", UIHelper.clrAccent, BtnLuu_Click);
            btnLuu.Dock = DockStyle.Right; btnLuu.Width = 220; btnLuu.Margin = new Padding(0, 0, 10, 0);

            pnlFooter.Controls.Add(lblTongTien);
            pnlFooter.Controls.Add(btnLuu);
            pnlFooter.Controls.Add(btnIn);

            pnlTop.Controls.Add(dgvChiTiet);
            pnlTop.Controls.Add(pnlFooter);
            pnlTop.Controls.Add(pnlItemInput);
            pnlTop.Controls.Add(pnlInfo);
            pnlTop.Controls.Add(pnlHeader);

            // Bottom list
            var pnlBottom = new Panel { Dock = DockStyle.Fill, Padding = new Padding(15), BackColor = Color.White };
            pnlBottom.Controls.Add(new Label { Text = "Lịch sử phiếu xuất", Font = new Font("Segoe UI", 11, FontStyle.Bold), Dock = DockStyle.Top, Height = 35 });
            dgvDanhSach = UIHelper.CreateModernDGV();
            dgvDanhSach.Dock = DockStyle.Fill;
            dgvDanhSach.CellClick += (s, e) => {
                if (e.RowIndex < 0) return;
                string sp = dgvDanhSach.Rows[e.RowIndex].Cells["SoPhieuXuat"].Value?.ToString() ?? "";
                try {
                    dgvChiTiet.DataSource = bll.GetChiTiet(sp); txtSoPhieu.Text = sp;
                    decimal total = 0;
                    foreach (DataGridViewRow r in dgvChiTiet.Rows) total += Convert.ToDecimal(r.Cells["ThanhTien"].Value);
                    lblTongTien.Text = $"Tổng tiền: {total:N0} đ";
                } catch { }
            };
            pnlBottom.Controls.Add(dgvDanhSach);

            splitContainer.Panel1.Controls.Add(pnlTop);
            splitContainer.Panel2.Controls.Add(pnlBottom);
            this.Controls.Add(splitContainer);
        }

        private void LoadCombos()
        {
            try
            {
                cboKhachHang.DisplayMember = "TenKhachHang"; cboKhachHang.ValueMember = "MaKhachHang"; cboKhachHang.DataSource = khBLL.GetAll();
                cboKho.DisplayMember = "TenKho"; cboKho.ValueMember = "MaKho"; cboKho.DataSource = khoBLL.GetAll();
                cboSanPham.DisplayMember = "TenSanPham"; cboSanPham.ValueMember = "MaSanPham"; cboSanPham.DataSource = spBLL.GetAll();
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        private void LoadDanhSach() { try { dgvDanhSach.DataSource = bll.GetAll(); } catch { } }

        private void UpdateTongTien()
        {
            decimal total = 0;
            foreach (DataRow row in dtChiTiet.Rows) total += Convert.ToDecimal(row["ThanhTien"]);
            lblTongTien.Text = $"Tổng tiền: {total:N0} đ";
        }

        private void BtnLuu_Click(object? sender, EventArgs e)
        {
            try
            {
                if (dtChiTiet.Rows.Count == 0) { MessageBox.Show("Vui lòng thêm sản phẩm."); return; }
                var hdx = new HoaDonXuatDTO { SoPhieuXuat = txtSoPhieu.Text.Trim(), MaKhachHang = cboKhachHang.SelectedValue?.ToString() ?? "", NgayTao = dtpNgay.Value, Thue = numThue.Value };
                var list = new List<ChiTietHoaDonXuatDTO>();
                foreach (DataRow row in dtChiTiet.Rows)
                    list.Add(new ChiTietHoaDonXuatDTO { MaKho = row["MaKho"].ToString()!, MaSanPham = row["MaSanPham"].ToString()!, SoLuong = Convert.ToInt32(row["SoLuong"]), DonGia = Convert.ToDecimal(row["DonGia"]), ChietKhau = Convert.ToDecimal(row["ChietKhau"]), ThanhTien = Convert.ToDecimal(row["ThanhTien"]) });
                bll.LuuHoaDon(hdx, list);
                MessageBox.Show("Lưu hóa đơn xuất thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtSoPhieu.Text = "PX" + DateTime.Now.ToString("yyMMddHHmm"); dtChiTiet.Clear(); UpdateTongTien(); LoadDanhSach();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnIn_Click(object? sender, EventArgs e)
        {
            PrintDocument doc = new PrintDocument();
            doc.PrintPage += (s, ev) =>
            {
                var g = ev.Graphics!; float y = 20;
                g.DrawString("HÓA ĐƠN BÁN HÀNG", new Font("Segoe UI", 16, FontStyle.Bold), Brushes.Black, 200, y); y += 40;
                g.DrawString($"Số phiếu: {txtSoPhieu.Text}", new Font("Segoe UI", 10), Brushes.Black, 20, y); y += 25;
                g.DrawString($"Khách hàng: {cboKhachHang.Text}", new Font("Segoe UI", 10), Brushes.Black, 20, y); y += 25;
                g.DrawString($"Ngày: {dtpNgay.Value:dd/MM/yyyy}", new Font("Segoe UI", 10), Brushes.Black, 20, y); y += 30;

                var f = new Font("Segoe UI", 10);
                g.DrawString("STT", f, Brushes.Black, 20, y); g.DrawString("Sản phẩm", f, Brushes.Black, 60, y);
                g.DrawString("SL", f, Brushes.Black, 300, y); g.DrawString("Đơn giá", f, Brushes.Black, 350, y);
                g.DrawString("Thành tiền", f, Brushes.Black, 480, y); y += 20;
                g.DrawLine(Pens.Black, 20, y, 580, y); y += 5;

                int stt = 1; decimal tongTien = 0;
                foreach (DataGridViewRow row in dgvChiTiet.Rows)
                {
                    tongTien += Convert.ToDecimal(row.Cells["ThanhTien"].Value);
                    g.DrawString(stt.ToString(), f, Brushes.Black, 20, y);
                    g.DrawString(row.Cells["TenSanPham"].Value?.ToString() ?? "", f, Brushes.Black, 60, y);
                    g.DrawString(row.Cells["SoLuong"].Value?.ToString() ?? "", f, Brushes.Black, 300, y);
                    g.DrawString(string.Format("{0:N0}", row.Cells["DonGia"].Value), f, Brushes.Black, 350, y);
                    g.DrawString(string.Format("{0:N0}", row.Cells["ThanhTien"].Value), f, Brushes.Black, 480, y);
                    y += 22; stt++;
                }
                y += 5; g.DrawLine(Pens.Black, 20, y, 580, y); y += 10;
                g.DrawString($"Thuế: {numThue.Value:N0} đ", f, Brushes.Black, 350, y); y += 25;
                g.DrawString($"TỔNG CỘNG: {tongTien + numThue.Value:N0} đ", new Font("Segoe UI", 12, FontStyle.Bold), Brushes.Black, 350, y);
            };
            new PrintPreviewDialog { Document = doc, Width = 800, Height = 600 }.ShowDialog();
        }
    }
}
