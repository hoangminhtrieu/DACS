using QuanLyBanHang.BLL;
using QuanLyBanHang.DTO;
using System.Data;
using System.Drawing.Printing;
using System.Net.NetworkInformation;

namespace QuanLyBanHang.GUI
{
    public class frmPOS : Form
    {
        private TextBox txtTimKiem = null!, txtSoPhieu = null!, txtMaGiamGia = null!, txtSoDienThoai = null!;
        private NumericUpDown numTienKhach = null!, numGiamThem = null!;
        private ComboBox cboKhachHang = null!, cboKho = null!, cboLoaiGiamThem = null!;
        private DataGridView dgvSanPham = null!, dgvGioHang = null!;
        private Label lblTongTien = null!, lblGiamGia = null!, lblTongCong = null!, lblTienThua = null!;
        private Button btnThanhToan = null!, btnHold = null!, btnIn = null!, btnApMa = null!, btnPhoneScan = null!;
        private DataTable dtGioHang = null!;
        private SanPhamBLL spBLL = new(); private KhachHangBLL khBLL = new(); private KhoBLL khoBLL = new();
        private HoaDonXuatBLL hdxBLL = new(); private MaGiamGiaBLL mgBLL = new();
        private decimal _giamGiaMa = 0;
        private BarcodeScannerServer? _scannerServer;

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
            this.Size = new Size(1300, 900);
            this.StartPosition = FormStartPosition.CenterScreen;

            // MAIN CONTAINER: 2 Columns
            var pnlMain = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, BackColor = Color.Transparent };
            pnlMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50)); // Left
            pnlMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50)); // Right

            // ================= LEFT: PRODUCT SELECTION =================
            var pnlLeft = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20) };
            
            var pnlSearchArea = new Panel { Dock = DockStyle.Top, Height = 130 };
            pnlSearchArea.Controls.Add(new Label { Text = "DANH SÁCH SẢN PHẨM", Font = new Font("Segoe UI", 16, FontStyle.Bold), ForeColor = Color.FromArgb(15, 23, 42), Location = new Point(0, 0), AutoSize = true });
            
            var lblSearchStatus = new Label { Text = "", Font = new Font("Segoe UI", 9), ForeColor = Color.Gray, Location = new Point(0, 95), AutoSize = true };
            pnlSearchArea.Controls.Add(lblSearchStatus);

            txtTimKiem = new TextBox { Width = 350, Height = 45, Location = new Point(0, 45), Font = new Font("Segoe UI", 12), PlaceholderText = "🔍 Tìm nhanh hoặc quét mã vạch..." };
            txtTimKiem.TextChanged += (s, e) => {
                try {
                    string kw = txtTimKiem.Text.Trim();
                    DataTable dt = string.IsNullOrWhiteSpace(kw) ? spBLL.GetAllVoiTon() : spBLL.Search(kw);
                    dgvSanPham.DataSource = dt;
                    lblSearchStatus.Text = string.IsNullOrWhiteSpace(kw) ? "" : $"Tìm thấy {dt.Rows.Count} sản phẩm";
                } catch (Exception ex) {
                    lblSearchStatus.Text = "Lỗi: " + ex.Message;
                }
            };
            // Enter key: tìm chính xác theo mã vạch → thêm vào giỏ (cho máy quét USB)
            txtTimKiem.KeyDown += (s, e) => {
                if (e.KeyCode == Keys.Enter) {
                    e.SuppressKeyPress = true;
                    string code = txtTimKiem.Text.Trim();
                    if (!string.IsNullOrEmpty(code)) { ThemBangMaVach(code); txtTimKiem.Clear(); }
                }
            };
            pnlSearchArea.Controls.Add(txtTimKiem);

            // Nút quét bằng điện thoại
            btnPhoneScan = new Button {
                Text = "📱 Quét bằng ĐT", Width = 140, Height = 40, Location = new Point(360, 45),
                BackColor = Color.FromArgb(63, 81, 181), ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI Semibold", 9), Cursor = Cursors.Hand
            };
            btnPhoneScan.FlatAppearance.BorderSize = 0;
            btnPhoneScan.Click += BtnPhoneScan_Click;
            pnlSearchArea.Controls.Add(btnPhoneScan);

            dgvSanPham = CreateModernDGV();
            dgvSanPham.Dock = DockStyle.Fill;
            dgvSanPham.AutoGenerateColumns = false;
            dgvSanPham.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "MaSanPham", Name = "MaSanPham", HeaderText = "Mã SP", Width = 80 });
            dgvSanPham.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TenSanPham", Name = "TenSanPham", HeaderText = "Tên Sản Phẩm", FillWeight = 200 });
            dgvSanPham.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "DonViTinh", Name = "DonViTinh", HeaderText = "ĐVT", Width = 60 });
            dgvSanPham.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "DonGia", Name = "DonGia", HeaderText = "Đơn Giá", Width = 100 });
            dgvSanPham.Columns["DonGia"].DefaultCellStyle.Format = "N0";
            dgvSanPham.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TonHienTai", Name = "TonHienTai", HeaderText = "Tồn", Width = 60, ReadOnly = true });
            dgvSanPham.Columns["TonHienTai"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvSanPham.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) ThemVaoGio(e.RowIndex); };

            // Explicit Docking Order for Left Panel: Top first, then Fill
            pnlLeft.Controls.Add(dgvSanPham);     // Fill
            pnlLeft.Controls.Add(pnlSearchArea); // Top
            // In WinForms, Fill is added first so Top occupies the 'remaining' Top part and Fill takes what remains after Top.
            // Actually, the standard is: Top controls are added, then Fill control takes the rest.
            // BUT WinForms processing is: the control at index 0 (added LAST) is processed first.
            // Let's use the most reliable way: Clear and add in sequence.
            pnlLeft.Controls.Clear();
            pnlLeft.Controls.Add(dgvSanPham); // Index 0
            pnlLeft.Controls.Add(pnlSearchArea); // Index 1
            // Since dgvSanPham is Fill and pnlSearchArea is Top. 
            // Control at higher index (pnlSearchArea) usually docks first.

            // ================= RIGHT: ORDER DETAILS =================
            var pnlRight = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
            pnlRight.Paint += (s, e) => e.Graphics.DrawLine(new Pen(clrBorder, 1), 0, 0, 0, pnlRight.Height);

            // 1. TOP PANEL: Header & Info & Toolbar
            var pnlTopRight = new Panel { Dock = DockStyle.Top, Height = 250, Padding = new Padding(20, 15, 20, 0) };
            
            var flowTools = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 45, FlowDirection = FlowDirection.LeftToRight };
            Button btnRemove = CreateActionButton("Xóa dòng", clrDanger, (s, e) => { if (dgvGioHang.CurrentRow != null) { dtGioHang.Rows.RemoveAt(dgvGioHang.CurrentRow.Index); TinhTong(); } });
            btnRemove.Width = 100;
            Button btnClear = CreateActionButton("Xóa tất cả", Color.FromArgb(245, 158, 11), (s, e) => { if (MessageBox.Show("Xóa toàn bộ giỏ hàng?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes) { dtGioHang.Rows.Clear(); TinhTong(); } });
            btnClear.Width = 100;
            flowTools.Controls.AddRange(new Control[] { btnRemove, btnClear });
            pnlTopRight.Controls.Add(flowTools);

            var tblHeaderInfo = new TableLayoutPanel { Dock = DockStyle.Top, Height = 100, ColumnCount = 4, RowCount = 2, Margin = new Padding(0, 10, 0, 10) };
            tblHeaderInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100));
            tblHeaderInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            tblHeaderInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100));
            tblHeaderInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));

            tblHeaderInfo.Controls.Add(new Label { Text = "Số phiếu:", TextAlign = ContentAlignment.MiddleLeft, Dock = DockStyle.Fill }, 0, 0);
            txtSoPhieu = new TextBox { Dock = DockStyle.Fill, ReadOnly = true, Margin = new Padding(0, 3, 10, 3) };
            tblHeaderInfo.Controls.Add(txtSoPhieu, 1, 0);

            tblHeaderInfo.Controls.Add(new Label { Text = "Kho xuất:", TextAlign = ContentAlignment.MiddleLeft, Dock = DockStyle.Fill }, 2, 0);
            cboKho = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList, Margin = new Padding(0, 3, 0, 3) };
            tblHeaderInfo.Controls.Add(cboKho, 3, 0);

            tblHeaderInfo.Controls.Add(new Label { Text = "Khách hàng:", TextAlign = ContentAlignment.MiddleLeft, Dock = DockStyle.Fill }, 0, 1);
            cboKhachHang = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDown, Margin = new Padding(0, 3, 10, 3), AutoCompleteMode = AutoCompleteMode.SuggestAppend, AutoCompleteSource = AutoCompleteSource.ListItems };
            tblHeaderInfo.Controls.Add(cboKhachHang, 1, 1);

            tblHeaderInfo.Controls.Add(new Label { Text = "SĐT:", TextAlign = ContentAlignment.MiddleLeft, Dock = DockStyle.Fill }, 2, 1);
            txtSoDienThoai = new TextBox { Dock = DockStyle.Fill, Margin = new Padding(0, 3, 0, 3) };
            tblHeaderInfo.Controls.Add(txtSoDienThoai, 3, 1);
            
            pnlTopRight.Controls.Add(tblHeaderInfo);

            var lblDetailsTitle = new Label { Text = "CHI TIẾT ĐƠN HÀNG", Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = clrPrimary, Dock = DockStyle.Bottom, Height = 40, TextAlign = ContentAlignment.BottomLeft };
            pnlTopRight.Controls.Add(lblDetailsTitle);

            // 2. BOTTOM PANEL: Payment Summary
            var pnlBottomRight = new Panel { Dock = DockStyle.Bottom, Height = 400, Padding = new Padding(20, 0, 20, 15) };
            pnlBottomRight.Paint += (s, e) => e.Graphics.DrawLine(new Pen(clrBorder, 1), 0, 5, pnlBottomRight.Width, 5);

            var tblFullSummary = new TableLayoutPanel { Dock = DockStyle.Top, ColumnCount = 2, Height = 310, Padding = new Padding(0, 15, 0, 0) };
            tblFullSummary.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180));
            tblFullSummary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            tblFullSummary.Controls.Add(new Label { Text = "Tạm tính:", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, 0);
            lblTongTien = new Label { Text = "0 đ", Font = new Font("Segoe UI", 11, FontStyle.Bold), Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleRight };
            tblFullSummary.Controls.Add(lblTongTien, 1, 0);

            tblFullSummary.Controls.Add(new Label { Text = "Giảm thêm:", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, 1);
            var flowGiamThem = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft };
            cboLoaiGiamThem = new ComboBox { Width = 60, DropDownStyle = ComboBoxStyle.DropDownList };
            cboLoaiGiamThem.Items.AddRange(new object[] { "VND", "%" }); cboLoaiGiamThem.SelectedIndex = 0;
            numGiamThem = new NumericUpDown { Width = 150, Maximum = 999999999, ThousandsSeparator = true, TextAlign = HorizontalAlignment.Right };
            flowGiamThem.Controls.AddRange(new Control[] { cboLoaiGiamThem, numGiamThem });
            tblFullSummary.Controls.Add(flowGiamThem, 1, 1);

            tblFullSummary.Controls.Add(new Label { Text = "Mã Voucher:", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, 2);
            var flowVoucher = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft };
            btnApMa = CreateActionButton("Áp dụng", clrPrimary, BtnApMa_Click); btnApMa.Width = 80; btnApMa.Height = 30;
            txtMaGiamGia = new TextBox { Width = 130, TextAlign = HorizontalAlignment.Right, PlaceholderText = "CODE..." };
            flowVoucher.Controls.AddRange(new Control[] { btnApMa, txtMaGiamGia });
            tblFullSummary.Controls.Add(flowVoucher, 1, 2);

            tblFullSummary.Controls.Add(new Label { Text = "Tổng giảm giá:", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, 3);
            lblGiamGia = new Label { Text = "0 đ", Font = new Font("Segoe UI", 11, FontStyle.Bold), Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleRight, ForeColor = clrAccent };
            tblFullSummary.Controls.Add(lblGiamGia, 1, 3);

            lblTongCong = new Label { Text = "TỔNG CỘNG: 0 đ", Font = new Font("Segoe UI", 24, FontStyle.Bold), ForeColor = clrPrimary, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleRight };
            tblFullSummary.SetColumnSpan(lblTongCong, 2);
            tblFullSummary.Controls.Add(lblTongCong, 0, 4);

            tblFullSummary.Controls.Add(new Label { Text = "TIỀN KHÁCH ĐƯA (F8):", Font = new Font("Segoe UI", 11, FontStyle.Bold), Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, 5);
            numTienKhach = new NumericUpDown { Width = 250, Font = new Font("Segoe UI", 18, FontStyle.Bold), Maximum = 999999999, ThousandsSeparator = true, TextAlign = HorizontalAlignment.Right, Dock = DockStyle.Right };
            tblFullSummary.Controls.Add(numTienKhach, 1, 5);

            tblFullSummary.Controls.Add(new Label { Text = "TIỀN THỪA:", Font = new Font("Segoe UI", 12, FontStyle.Bold), Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, 6);
            lblTienThua = new Label { Text = "0 đ", Font = new Font("Segoe UI", 26, FontStyle.Bold), ForeColor = clrAccent, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleRight };
            tblFullSummary.Controls.Add(lblTienThua, 1, 6);

            for (int i = 0; i < 7; i++)
            {
                if (i == 4) tblFullSummary.RowStyles.Add(new RowStyle(SizeType.Absolute, 60)); // TỔNG CỘNG
                else if (i == 6) tblFullSummary.RowStyles.Add(new RowStyle(SizeType.Absolute, 70)); // TIỀN THỪA (Large)
                else tblFullSummary.RowStyles.Add(new RowStyle(SizeType.Absolute, 35)); // Others
            }
            pnlBottomRight.Controls.Add(tblFullSummary);

            var tblActionBtns = new TableLayoutPanel { Dock = DockStyle.Bottom, Height = 70, ColumnCount = 3 };
            tblActionBtns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            tblActionBtns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            tblActionBtns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));

            btnThanhToan = CreateActionButton("THANH TOÁN (F12)", clrAccent, BtnThanhToan_Click);
            btnThanhToan.Dock = DockStyle.Fill; btnThanhToan.Font = new Font("Segoe UI", 14, FontStyle.Bold); btnThanhToan.Margin = new Padding(0, 5, 5, 5);
            btnHold = CreateActionButton("TẠM GIỮ", Color.FromArgb(245, 158, 11), BtnHold_Click);
            btnHold.Dock = DockStyle.Fill; btnHold.Margin = new Padding(5, 5, 5, 5);
            btnIn = CreateActionButton("🖨️ IN BIÊN LAI", Color.FromArgb(59, 130, 246), BtnIn_Click);
            btnIn.Dock = DockStyle.Fill; btnIn.Margin = new Padding(5, 5, 0, 5);

            tblActionBtns.Controls.Add(btnThanhToan, 0, 0);
            tblActionBtns.Controls.Add(btnHold, 1, 0);
            tblActionBtns.Controls.Add(btnIn, 2, 0);
            pnlBottomRight.Controls.Add(tblActionBtns);

            // 3. FILL: Cart Grid
            var pnlMiddleRight = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20, 0, 20, 0) };
            dgvGioHang = CreateModernDGV();
            dgvGioHang.Dock = DockStyle.Fill;
            dgvGioHang.AutoGenerateColumns = false;
            dgvGioHang.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "MaSanPham", Name = "MaSanPham", HeaderText = "Mã SP", Width = 80, ReadOnly = true });
            dgvGioHang.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TenSanPham", Name = "TenSanPham", HeaderText = "Tên Sản Phẩm", FillWeight = 200, ReadOnly = true });
            dgvGioHang.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "SoLuong", Name = "SoLuong", HeaderText = "SL", Width = 50 });
            dgvGioHang.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "DonGia", Name = "DonGia", HeaderText = "Đơn Giá", Width = 100, ReadOnly = true });
            dgvGioHang.Columns["DonGia"].DefaultCellStyle.Format = "N0";
            dgvGioHang.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ThanhTien", Name = "ThanhTien", HeaderText = "Thành Tiền", Width = 120, ReadOnly = true });
            dgvGioHang.Columns["ThanhTien"].DefaultCellStyle.Format = "N0";
            dgvGioHang.DataSource = dtGioHang;
            dgvGioHang.CellEndEdit += DgvGioHang_CellEndEdit;
            pnlMiddleRight.Controls.Add(dgvGioHang);

            // Explicit Docking Order for Right Panel
            pnlRight.Controls.Clear();
            pnlRight.Controls.Add(pnlMiddleRight); // Fill
            pnlRight.Controls.Add(pnlBottomRight); // Bottom
            pnlRight.Controls.Add(pnlTopRight);    // Top

            // Final Assembly
            pnlMain.Controls.Add(pnlLeft, 0, 0);
            pnlMain.Controls.Add(pnlRight, 1, 0);
            this.Controls.Add(pnlMain);

            // Bind Events
            numGiamThem.ValueChanged += (s, e) => TinhTong();
            cboLoaiGiamThem.SelectedIndexChanged += (s, e) => TinhTong();
            numTienKhach.ValueChanged += (s, e) => TinhTienThua();
            cboKhachHang.SelectedIndexChanged += CboKhachHang_SelectedIndexChanged;
            txtSoDienThoai.Leave += TxtSoDienThoai_Leave;

            // Shortcuts
            this.KeyPreview = true;
            this.KeyDown += (s, e) => {
                if (e.KeyCode == Keys.F12) btnThanhToan.PerformClick();
                if (e.KeyCode == Keys.F8) numTienKhach.Focus();
                if (e.KeyCode == Keys.F7) btnPhoneScan.PerformClick();
            };

            // Cleanup scanner server on form close/dispose
            this.FormClosed += (s, e) => { 
                if (_scannerServer != null) {
                    Console.WriteLine("[frmPOS] FormClosed: Disposing scanner server...");
                    _scannerServer.Dispose(); 
                    _scannerServer = null;
                }
            };
            this.Disposed += (s, e) => {
                if (_scannerServer != null) {
                    Console.WriteLine("[frmPOS] Disposed: Disposing scanner server...");
                    _scannerServer.Dispose();
                    _scannerServer = null;
                }
            };
        }

        private DataGridView CreateModernDGV() => new DataGridView
        {
            AllowUserToAddRows = false, AllowUserToDeleteRows = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = Color.White, BorderStyle = BorderStyle.None,
            RowHeadersVisible = false, Font = new Font("Segoe UI", 10), GridColor = Color.FromArgb(241, 245, 249),
            ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(15, 23, 42), ForeColor = Color.White, Font = new Font("Segoe UI", 10, FontStyle.Bold), Padding = new Padding(10) },
            DefaultCellStyle = new DataGridViewCellStyle { SelectionBackColor = Color.FromArgb(238, 242, 255), SelectionForeColor = Color.FromArgb(63, 81, 181), Padding = new Padding(5) },
            EnableHeadersVisualStyles = false, RowTemplate = { Height = 40 },
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
            ColumnHeadersHeight = 40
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

        private void LoadSanPham()
        {
            dgvSanPham.DataSource = spBLL.GetAllVoiTon();
        }

        private void LoadData()
        {
            try {
                LoadSanPham();
                cboKhachHang.DisplayMember = "TenKhachHang"; cboKhachHang.ValueMember = "MaKhachHang"; cboKhachHang.DataSource = khBLL.GetAll();
                cboKho.DisplayMember = "TenKho"; cboKho.ValueMember = "MaKho"; cboKho.DataSource = khoBLL.GetAll();
                txtSoPhieu.Text = hdxBLL.GetNextSoPhieu();
            }
            catch (Exception ex) { MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message); }
        }

        private void ThemVaoGio(int rowIndex)
        {
            var row = dgvSanPham.Rows[rowIndex];
            string maSP = row.Cells["MaSanPham"].Value?.ToString() ?? "";
            string tenSP = row.Cells["TenSanPham"].Value?.ToString() ?? "";
            decimal donGia = Convert.ToDecimal(row.Cells["DonGia"].Value);

            bool exists = false;
            foreach (DataRow dr in dtGioHang.Rows)
                if (dr["MaSanPham"].ToString() == maSP) {
                    dr["SoLuong"] = Convert.ToInt32(dr["SoLuong"]) + 1;
                    dr["ThanhTien"] = Convert.ToInt32(dr["SoLuong"]) * Convert.ToDecimal(dr["DonGia"]);
                    exists = true; break;
                }
            if (!exists) dtGioHang.Rows.Add(maSP, tenSP, 1, donGia, donGia);
            TinhTong();
            dgvGioHang.Refresh();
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
            lblTongTien.Text = $"{tong:N0} đ";
            decimal tongGiam = GetGiamGia(tong);
            lblGiamGia.Text = $"{tongGiam:N0} đ";
            decimal tongCong = Math.Max(0, tong - tongGiam);
            lblTongCong.Text = $"TỔNG CỘNG: {tongCong:N0} đ";
            TinhTienThua();
        }

        private void TinhTienThua()
        {
            decimal tongCong = Math.Max(0, GetTongTienHang() - GetGiamGia(GetTongTienHang()));
            decimal thua = numTienKhach.Value - tongCong;
            lblTienThua.Text = $"{(thua > 0 ? thua : 0):N0} đ";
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

        private void CboKhachHang_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (txtSoDienThoai != null && cboKhachHang.SelectedItem is DataRowView drv)
            {
                txtSoDienThoai.Text = drv["SoDienThoai"]?.ToString() ?? "";
            }
        }

        private void TxtSoDienThoai_Leave(object? sender, EventArgs e)
        {
            string phone = txtSoDienThoai.Text.Trim();
            if (string.IsNullOrEmpty(phone)) return;

            if (cboKhachHang.DataSource is DataTable dt)
            {
                foreach (DataRow row in dt.Rows)
                {
                    if (row["SoDienThoai"]?.ToString()?.Trim() == phone)
                    {
                        cboKhachHang.SelectedValue = row["MaKhachHang"];
                        return;
                    }
                }
            }
        }

        /// <summary>
        /// Lấy hoặc tạo MaKhachHang từ ComboBox và cập nhật thông tin qua mục khách hàng nếu thay đổi.
        /// </summary>
        private string GetOrCreateKhachHang()
        {
            string tenKH = cboKhachHang.Text.Trim();
            string sdt = txtSoDienThoai.Text.Trim();

            if (string.IsNullOrWhiteSpace(tenKH))
                throw new ArgumentException("Vui lòng chọn hoặc nhập tên khách hàng.");

            string maKH = "";
            bool isModified = false;

            // 1. Trường hợp chọn từ ComboBox có sẵn
            if (cboKhachHang.SelectedValue != null && cboKhachHang.SelectedIndex >= 0)
            {
                maKH = cboKhachHang.SelectedValue.ToString()!;
                DataTable dt = khBLL.GetByMa(maKH);
                if (dt.Rows.Count > 0)
                {
                    DataRow r = dt.Rows[0];
                    string currentName = r["TenKhachHang"]?.ToString() ?? "";
                    string currentSdt = r["SoDienThoai"]?.ToString() ?? "";

                    if (currentName != tenKH || currentSdt != sdt)
                    {
                        var khUpdate = new KhachHangDTO
                        {
                            MaKhachHang = maKH,
                            TenKhachHang = tenKH,
                            SoDienThoai = sdt,
                            DiaChi = r["DiaChi"]?.ToString(),
                            GioiTinh = r["GioiTinh"]?.ToString(),
                            MaSoThue = r["MaSoThue"]?.ToString()
                        };
                        khBLL.Update(khUpdate);
                        isModified = true;
                    }
                }
            }
            else
            {
                // 2. Trường hợp nhập tay (không chọn từ danh sách)
                // Kiểm tra theo Số điện thoại trước
                if (!string.IsNullOrEmpty(sdt))
                {
                    DataTable dtAll = khBLL.GetAll();
                    DataRow? existingRow = null;
                    foreach (DataRow r in dtAll.Rows)
                    {
                        if (r["SoDienThoai"]?.ToString()?.Trim() == sdt)
                        {
                            existingRow = r;
                            break;
                        }
                    }

                    if (existingRow != null)
                    {
                        maKH = existingRow["MaKhachHang"].ToString()!;
                        string currentName = existingRow["TenKhachHang"]?.ToString() ?? "";
                        if (currentName != tenKH)
                        {
                            var khUpdate = new KhachHangDTO
                            {
                                MaKhachHang = maKH,
                                TenKhachHang = tenKH,
                                SoDienThoai = sdt,
                                DiaChi = existingRow["DiaChi"]?.ToString(),
                                GioiTinh = existingRow["GioiTinh"]?.ToString(),
                                MaSoThue = existingRow["MaSoThue"]?.ToString()
                            };
                            khBLL.Update(khUpdate);
                            isModified = true;
                        }
                    }
                }

                // Nếu không khớp SĐT, kiểm tra khớp Tên
                if (string.IsNullOrEmpty(maKH))
                {
                    DataTable dtAll = khBLL.GetAll();
                    DataRow? existingRow = null;
                    foreach (DataRow r in dtAll.Rows)
                    {
                        if (r["TenKhachHang"]?.ToString()?.Trim().Equals(tenKH, StringComparison.OrdinalIgnoreCase) == true)
                        {
                            existingRow = r;
                            break;
                        }
                    }

                    if (existingRow != null)
                    {
                        maKH = existingRow["MaKhachHang"].ToString()!;
                        string currentSdt = existingRow["SoDienThoai"]?.ToString() ?? "";
                        if (currentSdt != sdt)
                        {
                            var khUpdate = new KhachHangDTO
                            {
                                MaKhachHang = maKH,
                                TenKhachHang = tenKH,
                                SoDienThoai = sdt,
                                DiaChi = existingRow["DiaChi"]?.ToString(),
                                GioiTinh = existingRow["GioiTinh"]?.ToString(),
                                MaSoThue = existingRow["MaSoThue"]?.ToString()
                            };
                            khBLL.Update(khUpdate);
                            isModified = true;
                        }
                    }
                }

                // Nếu hoàn toàn mới cả Tên lẫn SĐT → Tạo mới
                if (string.IsNullOrEmpty(maKH))
                {
                    DataTable dtAll = khBLL.GetAll();
                    int maxNum = 0;
                    foreach (DataRow r in dtAll.Rows)
                    {
                        string ma = r["MaKhachHang"].ToString() ?? "";
                        if (ma.StartsWith("KH") && int.TryParse(ma.Substring(2), out int num) && num > maxNum)
                            maxNum = num;
                    }
                    maKH = "KH" + (maxNum + 1).ToString("D2");

                    var khMoi = new KhachHangDTO
                    {
                        MaKhachHang = maKH,
                        TenKhachHang = tenKH,
                        SoDienThoai = sdt
                    };
                    khBLL.Insert(khMoi);
                    isModified = true;
                }
            }

            if (isModified)
            {
                cboKhachHang.DataSource = khBLL.GetAll();
            }
            cboKhachHang.SelectedValue = maKH;

            return maKH;
        }

        private void BtnThanhToan_Click(object? sender, EventArgs e)
        {
            if (dtGioHang.Rows.Count == 0) return;
            decimal tongCong = Math.Max(0, GetTongTienHang() - GetGiamGia(GetTongTienHang()));
            if (numTienKhach.Value < tongCong) { MessageBox.Show("Tiền khách chưa đủ!"); return; }

            try {
                string maKH = GetOrCreateKhachHang();
                var hdx = new HoaDonXuatDTO {
                    SoPhieuXuat = txtSoPhieu.Text, MaKhachHang = maKH,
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
                LoadSanPham(); // Refresh tồn kho sau khi bán
            } catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void BtnHold_Click(object? sender, EventArgs e)
        {
            if (dtGioHang.Rows.Count == 0) return;
            try {
                string maKH = GetOrCreateKhachHang();
                var hdx = new HoaDonXuatDTO { SoPhieuXuat = txtSoPhieu.Text, MaKhachHang = maKH, NgayTao = DateTime.Now, TrangThai = "Hold" };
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
            txtSoPhieu.Text = hdxBLL.GetNextSoPhieu(); txtMaGiamGia.Clear(); numTienKhach.Value = 0;
            if (txtSoDienThoai != null) txtSoDienThoai.Clear();
            cboKhachHang.DataSource = khBLL.GetAll(); // Refresh DS khách hàng
        }

        // ================= BARCODE SCANNER =================

        /// <summary>Tìm SP theo mã vạch và tự động thêm vào giỏ hàng.</summary>
        private bool ThemBangMaVach(string maVach)
        {
            try {
                Console.WriteLine($"[ThemBangMaVach] Tìm sản phẩm với mã vạch: '{maVach}'");
                DataTable dt = spBLL.GetByMaVach(maVach);
                Console.WriteLine($"[ThemBangMaVach] GetByMaVach trả về {dt.Rows.Count} dòng");
                if (dt.Rows.Count == 0) {
                    // Fallback: tìm theo MaSanPham
                    dt = spBLL.Search(maVach);
                    Console.WriteLine($"[ThemBangMaVach] Search trả về {dt.Rows.Count} dòng");
                    if (dt.Rows.Count == 0) {
                        Console.WriteLine($"[ThemBangMaVach] KHÔNG TÌM THẤY sản phẩm!");
                        return false;
                    }
                }

                var row = dt.Rows[0];
                string maSP = row["MaSanPham"].ToString() ?? "";
                string tenSP = row["TenSanPham"].ToString() ?? "";
                decimal donGia = Convert.ToDecimal(row["DonGia"]);
                Console.WriteLine($"[ThemBangMaVach] Tìm thấy: {maSP} - {tenSP} - {donGia:N0}");

                // Thêm hoặc tăng số lượng
                bool exists = false;
                foreach (DataRow dr in dtGioHang.Rows)
                    if (dr["MaSanPham"].ToString() == maSP) {
                        dr["SoLuong"] = Convert.ToInt32(dr["SoLuong"]) + 1;
                        dr["ThanhTien"] = Convert.ToInt32(dr["SoLuong"]) * Convert.ToDecimal(dr["DonGia"]);
                        exists = true; break;
                    }
                if (!exists) dtGioHang.Rows.Add(maSP, tenSP, 1, donGia, donGia);
                TinhTong();
                dgvGioHang.Refresh();
                Console.WriteLine($"[ThemBangMaVach] ĐÃ THÊM VÀO GIỎ HÀNG thành công!");
                return true;
            }
            catch (Exception ex) {
                Console.WriteLine($"[ThemBangMaVach] LỖI: {ex.Message}");
                MessageBox.Show("Lỗi: " + ex.Message);
                return false;
            }
        }

        /// <summary>Tra cứu SP cho scanner server (trả về thông tin để hiển thị trên điện thoại).</summary>
        private (bool found, string name, string price) LookupForScanner(string maVach)
        {
            try {
                DataTable dt = spBLL.GetByMaVach(maVach);
                if (dt.Rows.Count == 0) dt = spBLL.Search(maVach);
                if (dt.Rows.Count == 0) return (false, "", "");

                var row = dt.Rows[0];
                string name = row["TenSanPham"].ToString() ?? "";
                decimal price = Convert.ToDecimal(row["DonGia"]);
                return (true, name, $"{price:N0} đ");
            }
            catch { return (false, "", ""); }
        }

        private void BtnPhoneScan_Click(object? sender, EventArgs e)
        {
            if (_scannerServer != null && _scannerServer.IsRunning)
            {
                _scannerServer.Stop();
                _scannerServer.Dispose();
                _scannerServer = null;
                btnPhoneScan!.Text = "📱 Quét bằng ĐT";
                btnPhoneScan.BackColor = Color.FromArgb(63, 81, 181);
                return;
            }

            try {
                _scannerServer = new BarcodeScannerServer(5050);
                _scannerServer.LookupProduct = LookupForScanner;
                _scannerServer.OnBarcodeScanned += (barcode) => {
                    this.BeginInvoke(new Action(() => {
                        Console.WriteLine($"[SCANNER] Nhận mã: {barcode}, đang thêm vào giỏ...");
                        bool ok = ThemBangMaVach(barcode);
                        Console.WriteLine($"[SCANNER] Kết quả thêm giỏ: {ok}");
                    }));
                };
                _scannerServer.Start();

                btnPhoneScan!.Text = "🔴 Đang quét...";
                btnPhoneScan.BackColor = Color.FromArgb(16, 185, 129);

                string url = _scannerServer.ServerUrl;
                string msg = $"✅ Server đang chạy!\n\n" +
                             $"📱 Mở trình duyệt trên điện thoại và truy cập:\n\n" +
                             $"👉  {url}\n\n" +
                             $"⚠️ Đảm bảo PC và điện thoại cùng mạng WiFi.\n" +
                             $"💡 Nhấn F7 hoặc click lại nút để tắt.";
                MessageBox.Show(msg, "Quét mã vạch bằng điện thoại", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) {
                MessageBox.Show($"Không thể khởi động server:\n{ex.Message}\n\nThử chạy ứng dụng với quyền Admin.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnIn_Click(object? sender, EventArgs e)
        {
            PrintDocument doc = new PrintDocument();
            doc.PrintPage += (s, ev) => {
                var g = ev.Graphics!; float y = 20; var f = new Font("Segoe UI", 10);
                g.DrawString("💎 PHẦN MỀM BÁN HÀNG V3", new Font("Segoe UI", 16, FontStyle.Bold), Brushes.Black, 100, y); y += 40;
                g.DrawString($"Số: {txtSoPhieu.Text} | {DateTime.Now:dd/MM/yyyy HH:mm}", f, Brushes.Black, 20, y); y += 25;
                string khText = $"Khách hàng: {cboKhachHang.Text}";
                if (!string.IsNullOrWhiteSpace(txtSoDienThoai.Text)) khText += $" - SĐT: {txtSoDienThoai.Text}";
                g.DrawString(khText, f, Brushes.Black, 20, y); y += 30;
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
