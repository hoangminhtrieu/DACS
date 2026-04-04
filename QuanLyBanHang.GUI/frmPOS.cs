using QuanLyBanHang.BLL;
using QuanLyBanHang.DTO;
using System.Data;
using System.Drawing.Printing;

namespace QuanLyBanHang.GUI
{
    public class frmPOS : Form
    {
        private TextBox txtTimKiem = null!, txtSoPhieu = null!, txtMaGiamGia = null!;
        private NumericUpDown numTienKhach = null!, numGiamThem = null!;
        private ComboBox cboKhachHang = null!, cboKho = null!, cboLoaiGiamThem = null!;
        private DataGridView dgvSanPham = null!, dgvGioHang = null!;
        private Label lblTongTien = null!, lblGiamGia = null!, lblTongCong = null!, lblTienThua = null!;
        private Button btnThanhToan = null!, btnHold = null!, btnIn = null!, btnApMa = null!;
        private DataTable dtGioHang = null!;
        private SanPhamBLL spBLL = new(); private KhachHangBLL khBLL = new(); private KhoBLL khoBLL = new();
        private HoaDonXuatBLL hdxBLL = new(); private MaGiamGiaBLL mgBLL = new();
        private decimal _giamGiaMa = 0;

        // V3 Colors
        private readonly Color clrPrimary = Color.FromArgb(63, 81, 181);
        private readonly Color clrAccent = Color.FromArgb(16, 185, 129);
        private readonly Color clrDanger = Color.FromArgb(239, 68, 68);
        private readonly Color clrBackground = Color.FromArgb(248, 250, 252);
        private readonly Color clrBorder = Color.FromArgb(226, 232, 240);

        public frmPOS()
        {
            InitGioHang();
            InitializeComponent();
            LoadData();
        }

        private void InitGioHang()
        {
            dtGioHang = new DataTable();
            dtGioHang.Columns.Add("MaSanPham", typeof(string));
            dtGioHang.Columns.Add("TenSanPham", typeof(string));
            dtGioHang.Columns.Add("SoLuong", typeof(int));
            dtGioHang.Columns.Add("DonGia", typeof(decimal));
            dtGioHang.Columns.Add("ThanhTien", typeof(decimal));
        }

        private void InitializeComponent()
        {
            this.Text = "🛒 PHẦN MỀM BÁN HÀNG V3";
            this.BackColor = clrBackground;
            this.Font = new Font("Segoe UI", 10);

            // Container Panel
            var pnlMain = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, BackColor = Color.Transparent };
            pnlMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));
            pnlMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));

            // === LEFT: Product Selection ===
            var pnlLeft = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20) };
            
            var pnlSearch = new Panel { Dock = DockStyle.Top, Height = 100, BackColor = Color.Transparent };
            pnlSearch.Controls.Add(new Label { Text = "SẢN PHẨM", Font = new Font("Segoe UI", 16, FontStyle.Bold), ForeColor = Color.FromArgb(15, 23, 42), Location = new Point(0, 0), AutoSize = true });
            
            txtTimKiem = new TextBox { Width = 400, Location = new Point(0, 45), Font = new Font("Segoe UI", 12), PlaceholderText = "🔍 Tìm kiếm sản phẩm hoặc quét mã vạch..." };
            txtTimKiem.TextChanged += (s, e) => { dgvSanPham.DataSource = string.IsNullOrWhiteSpace(txtTimKiem.Text) ? spBLL.GetAll() : spBLL.Search(txtTimKiem.Text.Trim()); };
            pnlSearch.Controls.Add(txtTimKiem);
            pnlLeft.Controls.Add(pnlSearch);

            dgvSanPham = CreateModernDGV();
            dgvSanPham.Dock = DockStyle.Fill;
            dgvSanPham.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) ThemVaoGio(e.RowIndex); };
            pnlLeft.Controls.Add(dgvSanPham);

            // === RIGHT: Order & Payment ===
            var pnlRight = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(20) };
            pnlRight.Paint += (s, e) => e.Graphics.DrawLine(new Pen(clrBorder, 1), 0, 0, 0, pnlRight.Height);

            // Invoice Info Header
            var pnlInvoiceHeader = new Panel { Dock = DockStyle.Top, Height = 120, BackColor = Color.Transparent };
            pnlInvoiceHeader.Controls.Add(new Label { Text = "CHI TIẾT ĐƠN HÀNG", Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = Color.FromArgb(15, 23, 42), Location = new Point(0, 0), AutoSize = true });
            
            // Row 1: SoPhieu & Kho
            pnlInvoiceHeader.Controls.Add(new Label { Text = "Số phiếu:", Location = new Point(0, 40), AutoSize = true });
            txtSoPhieu = new TextBox { Location = new Point(80, 37), Width = 150, Text = $"PX{DateTime.Now:yyMMddHHmm}", ReadOnly = true };
            pnlInvoiceHeader.Controls.Add(txtSoPhieu);

            pnlInvoiceHeader.Controls.Add(new Label { Text = "Kho:", Location = new Point(250, 40), AutoSize = true });
            cboKho = new ComboBox { Location = new Point(290, 37), Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
            pnlInvoiceHeader.Controls.Add(cboKho);

            // Row 2: Customer
            pnlInvoiceHeader.Controls.Add(new Label { Text = "Khách hàng:", Location = new Point(0, 75), AutoSize = true });
            cboKhachHang = new ComboBox { Location = new Point(100, 72), Width = 340, DropDownStyle = ComboBoxStyle.DropDownList };
            pnlInvoiceHeader.Controls.Add(cboKhachHang);

            pnlRight.Controls.Add(pnlInvoiceHeader);

            // Cart Items
            dgvGioHang = CreateModernDGV();
            dgvGioHang.Dock = DockStyle.Fill;
            dgvGioHang.DataSource = dtGioHang;
            dgvGioHang.ReadOnly = false;
            dgvGioHang.CellEndEdit += DgvGioHang_CellEndEdit;
            pnlRight.Controls.Add(dgvGioHang);

            // Cart Actions (Toolbar)
            var pnlCartActions = new Panel { Dock = DockStyle.Top, Height = 45 };
            Button btnRemove = CreateActionButton("Xóa dòng", clrDanger, (s, e) => { if (dgvGioHang.CurrentRow != null) { dtGioHang.Rows.RemoveAt(dgvGioHang.CurrentRow.Index); TinhTong(); } });
            btnRemove.Location = new Point(0, 5); btnRemove.Width = 100;
            Button btnClear = CreateActionButton("Xóa tất cả", Color.FromArgb(245, 158, 11), (s, e) => { if (MessageBox.Show("Xóa toàn bộ giỏ hàng?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes) { dtGioHang.Rows.Clear(); TinhTong(); } });
            btnClear.Location = new Point(110, 5); btnClear.Width = 100;
            pnlCartActions.Controls.AddRange(new Control[] { btnRemove, btnClear });
            pnlRight.Controls.Add(pnlCartActions);

            // Payment Panel
            var pnlPayment = new Panel { Dock = DockStyle.Bottom, Height = 310, Padding = new Padding(0, 20, 0, 0) };
            pnlPayment.Paint += (s, e) => e.Graphics.DrawLine(new Pen(clrBorder, 1), 0, 10, pnlPayment.Width, 10);

            lblTongTien = new Label { Text = "Tạm tính: 0 đ", Font = new Font("Segoe UI", 11), Location = new Point(0, 25), AutoSize = true, ForeColor = Color.FromArgb(71, 85, 105) };
            
            pnlPayment.Controls.Add(new Label { Text = "Thêm:", Location = new Point(260, 25), AutoSize = true });
            numGiamThem = new NumericUpDown { Location = new Point(315, 23), Width = 120, Maximum = 999999999, ThousandsSeparator = true };
            cboLoaiGiamThem = new ComboBox { Location = new Point(445, 23), Width = 55, DropDownStyle = ComboBoxStyle.DropDownList };
            cboLoaiGiamThem.Items.AddRange(new object[] { "VND", "%" }); cboLoaiGiamThem.SelectedIndex = 0;
            numGiamThem.ValueChanged += (s, e) => TinhTong();
            cboLoaiGiamThem.SelectedIndexChanged += (s, e) => TinhTong();

            txtMaGiamGia = new TextBox { Location = new Point(0, 60), Width = 150, PlaceholderText = "Mã giảm giá" };
            btnApMa = CreateActionButton("Áp mã", Color.FromArgb(109, 40, 217), BtnApMa_Click);
            btnApMa.Location = new Point(160, 58); btnApMa.Width = 80; btnApMa.Height = 32;

            lblGiamGia = new Label { Text = "Tổng giảm: 0 đ", Font = new Font("Segoe UI", 11), Location = new Point(260, 62), AutoSize = true, ForeColor = clrAccent };
            lblTongCong = new Label { Text = "TỔNG CỘNG: 0 đ", Font = new Font("Segoe UI", 20, FontStyle.Bold), Location = new Point(-2, 100), AutoSize = true, ForeColor = clrPrimary };

            numTienKhach = new NumericUpDown { Location = new Point(130, 155), Width = 180, Font = new Font("Segoe UI", 14, FontStyle.Bold), Maximum = 999999999, ThousandsSeparator = true };
            numTienKhach.ValueChanged += (s, e) => TinhTienThua();
            pnlPayment.Controls.Add(new Label { Text = "TIỀN KHÁCH ĐƯA:", Font = new Font("Segoe UI", 10, FontStyle.Bold), Location = new Point(0, 162), AutoSize = true });
            pnlPayment.Controls.Add(numTienKhach);
            
            lblTienThua = new Label { Text = "Tiền thừa: 0 đ", Font = new Font("Segoe UI", 11, FontStyle.Bold), Location = new Point(320, 162), AutoSize = true, ForeColor = clrPrimary };

            btnThanhToan = CreateActionButton("THANH TOÁN (F12)", clrAccent, BtnThanhToan_Click);
            btnThanhToan.Location = new Point(0, 210); btnThanhToan.Width = 230; btnThanhToan.Height = 50; btnThanhToan.Font = new Font("Segoe UI", 12, FontStyle.Bold);

            btnHold = CreateActionButton("TẠM GIỮ", Color.FromArgb(245, 158, 11), BtnHold_Click);
            btnHold.Location = new Point(245, 210); btnHold.Width = 100; btnHold.Height = 50;

            btnIn = CreateActionButton("🖨️ IN", Color.FromArgb(59, 130, 246), BtnIn_Click);
            btnIn.Location = new Point(355, 210); btnIn.Width = 80; btnIn.Height = 50;

            pnlPayment.Controls.AddRange(new Control[] { lblTongTien, numGiamThem, cboLoaiGiamThem, txtMaGiamGia, btnApMa, lblGiamGia, lblTongCong, lblTienThua, btnThanhToan, btnHold, btnIn });
            pnlRight.Controls.Add(pnlPayment);

            pnlMain.Controls.Add(pnlLeft, 0, 0);
            pnlMain.Controls.Add(pnlRight, 1, 0);
            this.Controls.Add(pnlMain);
        }

        private DataGridView CreateModernDGV() => new DataGridView
        {
            AllowUserToAddRows = false, AllowUserToDeleteRows = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = Color.White, BorderStyle = BorderStyle.None,
            RowHeadersVisible = false, Font = new Font("Segoe UI", 10), GridColor = Color.FromArgb(241, 245, 249),
            ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(15, 23, 42), ForeColor = Color.White, Font = new Font("Segoe UI", 10, FontStyle.Bold), Padding = new Padding(10) },
            DefaultCellStyle = new DataGridViewCellStyle { SelectionBackColor = Color.FromArgb(238, 242, 255), SelectionForeColor = Color.FromArgb(63, 81, 181), Padding = new Padding(5) },
            EnableHeadersVisualStyles = false, RowTemplate = { Height = 40 }
        };

        private Button CreateActionButton(string text, Color backColor, EventHandler onClick)
        {
            var btn = new Button
            {
                Text = text, BackColor = backColor, ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI Semibold", 10),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += onClick;
            return btn;
        }

        private void LoadData()
        {
            try {
                dgvSanPham.DataSource = spBLL.GetAll();
                cboKhachHang.DisplayMember = "TenKhachHang"; cboKhachHang.ValueMember = "MaKhachHang"; cboKhachHang.DataSource = khBLL.GetAll();
                cboKho.DisplayMember = "TenKho"; cboKho.ValueMember = "MaKho"; cboKho.DataSource = khoBLL.GetAll();
            }
            catch (Exception ex) { MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message); }
        }

        private void ThemVaoGio(int rowIndex)
        {
            var row = dgvSanPham.Rows[rowIndex];
            string maSP = row.Cells["MaSanPham"].Value?.ToString() ?? "";
            string tenSP = row.Cells["TenSanPham"].Value?.ToString() ?? "";
            decimal donGia = Convert.ToDecimal(row.Cells["DonGia"].Value);

            foreach (DataRow dr in dtGioHang.Rows)
                if (dr["MaSanPham"].ToString() == maSP) {
                    dr["SoLuong"] = Convert.ToInt32(dr["SoLuong"]) + 1;
                    dr["ThanhTien"] = Convert.ToInt32(dr["SoLuong"]) * Convert.ToDecimal(dr["DonGia"]);
                    TinhTong(); return;
                }
            dtGioHang.Rows.Add(maSP, tenSP, 1, donGia, donGia);
            TinhTong();
        }

        private void DgvGioHang_CellEndEdit(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex < 0 || e.RowIndex < 0) return;
            try {
                var row = dtGioHang.Rows[e.RowIndex];
                int sl = Convert.ToInt32(row["SoLuong"]);
                decimal dg = Convert.ToDecimal(row["DonGia"]);
                row["ThanhTien"] = sl * dg; TinhTong();
            } catch { }
        }

        private decimal GetGiamGia(decimal tongTienHang)
        {
            decimal giamThem = 0;
            if (numGiamThem != null && cboLoaiGiamThem != null)
            {
                if (cboLoaiGiamThem.Text == "%") giamThem = tongTienHang * (numGiamThem.Value / 100m);
                else giamThem = numGiamThem.Value;
            }
            return _giamGiaMa + giamThem;
        }

        private void TinhTong()
        {
            decimal tong = GetTongTienHang();
            lblTongTien.Text = $"Tạm tính: {tong:N0} đ";
            decimal tongGiam = GetGiamGia(tong);
            lblGiamGia.Text = $"Tổng giảm: {tongGiam:N0} đ";
            decimal tongCong = Math.Max(0, tong - tongGiam);
            lblTongCong.Text = $"TỔNG CỘNG: {tongCong:N0} đ";
            TinhTienThua();
        }

        private void TinhTienThua()
        {
            decimal tongCong = Math.Max(0, GetTongTienHang() - GetGiamGia(GetTongTienHang()));
            decimal thua = numTienKhach.Value - tongCong;
            lblTienThua.Text = $"Tiền thừa: {(thua > 0 ? thua : 0):N0} đ";
            lblTienThua.ForeColor = thua >= 0 ? clrAccent : clrDanger;
        }

        private decimal GetTongTienHang() { decimal t = 0; foreach (DataRow r in dtGioHang.Rows) t += Convert.ToDecimal(r["ThanhTien"]); return t; }

        private void BtnApMa_Click(object? sender, EventArgs e)
        {
            try {
                _giamGiaMa = mgBLL.ApDungMaGiam(txtMaGiamGia.Text.Trim(), GetTongTienHang());
                TinhTong();
                MessageBox.Show("Áp dụng mã thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            } catch (Exception ex) { MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }

        private void BtnThanhToan_Click(object? sender, EventArgs e)
        {
            if (dtGioHang.Rows.Count == 0) return;
            decimal tongCong = Math.Max(0, GetTongTienHang() - GetGiamGia(GetTongTienHang()));
            if (numTienKhach.Value < tongCong) { MessageBox.Show("Tiền khách chưa đủ!"); return; }

            try {
                var hdx = new HoaDonXuatDTO {
                    SoPhieuXuat = txtSoPhieu.Text, MaKhachHang = cboKhachHang.SelectedValue?.ToString() ?? "",
                    NgayTao = DateTime.Now, GiamGia = GetGiamGia(GetTongTienHang()), TienKhachDua = numTienKhach.Value,
                    TienThua = numTienKhach.Value - tongCong, TrangThai = "Completed",
                    MaGiamGia = string.IsNullOrWhiteSpace(txtMaGiamGia.Text) ? null : txtMaGiamGia.Text.Trim()
                };
                var list = new List<ChiTietHoaDonXuatDTO>();
                foreach (DataRow row in dtGioHang.Rows)
                    list.Add(new ChiTietHoaDonXuatDTO {
                        MaKho = cboKho.SelectedValue?.ToString() ?? "", MaSanPham = row["MaSanPham"].ToString()!,
                        SoLuong = Convert.ToInt32(row["SoLuong"]), DonGia = Convert.ToDecimal(row["DonGia"]), ThanhTien = Convert.ToDecimal(row["ThanhTien"])
                    });
                hdxBLL.LuuHoaDon(hdx, list);
                MessageBox.Show($"Thanh toán thành công!\nTiền thừa: {hdx.TienThua:N0} đ", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ResetForm();
            } catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void BtnHold_Click(object? sender, EventArgs e)
        {
            if (dtGioHang.Rows.Count == 0) return;
            try {
                var hdx = new HoaDonXuatDTO { SoPhieuXuat = txtSoPhieu.Text, MaKhachHang = cboKhachHang.SelectedValue?.ToString() ?? "", NgayTao = DateTime.Now, TrangThai = "Hold" };
                var list = new List<ChiTietHoaDonXuatDTO>();
                foreach (DataRow row in dtGioHang.Rows)
                    list.Add(new ChiTietHoaDonXuatDTO { MaKho = cboKho.SelectedValue?.ToString() ?? "", MaSanPham = row["MaSanPham"].ToString()!, SoLuong = Convert.ToInt32(row["SoLuong"]), DonGia = Convert.ToDecimal(row["DonGia"]), ThanhTien = Convert.ToDecimal(row["ThanhTien"]) });
                hdxBLL.HoldHoaDon(hdx, list);
                MessageBox.Show("Đã tạm giữ!"); ResetForm();
            } catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void ResetForm()
        {
            dtGioHang.Clear(); _giamGiaMa = 0; numGiamThem.Value = 0; TinhTong();
            txtSoPhieu.Text = $"PX{DateTime.Now:yyMMddHHmm}"; txtMaGiamGia.Clear(); numTienKhach.Value = 0;
        }

        private void BtnIn_Click(object? sender, EventArgs e)
        {
            PrintDocument doc = new PrintDocument();
            doc.PrintPage += (s, ev) => {
                var g = ev.Graphics!; float y = 20; var f = new Font("Segoe UI", 10);
                g.DrawString("💎 PHẦN MỀM BÁN HÀNG V3", new Font("Segoe UI", 16, FontStyle.Bold), Brushes.Black, 100, y); y += 40;
                g.DrawString($"Số: {txtSoPhieu.Text} | {DateTime.Now:dd/MM/yyyy HH:mm}", f, Brushes.Black, 20, y); y += 25;
                g.DrawString($"Khách hàng: {cboKhachHang.Text}", f, Brushes.Black, 20, y); y += 30;
                var fb = new Font("Segoe UI", 10, FontStyle.Bold);
                g.DrawString("Sản phẩm", fb, Brushes.Black, 20, y); g.DrawString("SL", fb, Brushes.Black, 300, y); g.DrawString("T.Tiền", fb, Brushes.Black, 450, y); y += 20;
                g.DrawLine(Pens.Gray, 20, y, 550, y); y += 5;
                foreach (DataRow r in dtGioHang.Rows) {
                    g.DrawString(r["TenSanPham"].ToString(), f, Brushes.Black, 20, y);
                    g.DrawString(r["SoLuong"].ToString(), f, Brushes.Black, 300, y);
                    g.DrawString(string.Format("{0:N0}", r["ThanhTien"]), f, Brushes.Black, 450, y); y += 22;
                }
                y += 10; g.DrawLine(Pens.Gray, 20, y, 550, y); y += 10;
                g.DrawString($"TỔNG CỘNG: {GetTongTienHang() - GetGiamGia(GetTongTienHang()):N0} đ", new Font("Segoe UI", 12, FontStyle.Bold), Brushes.Black, 300, y);
            };
            new PrintPreviewDialog { Document = doc }.ShowDialog();
        }
    }
}
