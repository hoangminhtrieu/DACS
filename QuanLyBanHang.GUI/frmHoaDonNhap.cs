using QuanLyBanHang.BLL;
using QuanLyBanHang.DTO;
using System.Data;
using System.Drawing.Printing;

namespace QuanLyBanHang.GUI
{
    public class frmHoaDonNhap : Form
    {
        // Header controls
        private TextBox txtSoPhieu = null!;
        private ComboBox cboNCC = null!;
        private DateTimePicker dtpNgay = null!;
        // Detail controls
        private ComboBox cboKho = null!, cboSanPham = null!;
        private NumericUpDown numSoLuong = null!, numDonGia = null!, numChietKhau = null!;
        private Button btnThemSP = null!, btnLuu = null!, btnIn = null!, btnXoaDong = null!;
        private DataGridView dgvChiTiet = null!;
        private Label lblTongTien = null!;
        // Data
        private DataGridView dgvDanhSach = null!;
        private SplitContainer splitContainer = null!;
        private HoaDonNhapBLL bll = new();
        private NhaCungCapBLL nccBLL = new();
        private KhoBLL khoBLL = new();
        private SanPhamBLL spBLL = new();
        private DataTable dtChiTiet = null!;

        public frmHoaDonNhap()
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
            this.Text = "📥 NHẬP HÀNG";

            splitContainer = new SplitContainer { 
                Dock = DockStyle.Fill, Orientation = Orientation.Horizontal, 
                SplitterDistance = 450, SplitterWidth = 10, 
                BackColor = Color.FromArgb(241, 245, 249) 
            };

            // ===== TOP: Entry Form =====
            var pnlTop = new Panel { Dock = DockStyle.Fill, Padding = new Padding(15), BackColor = Color.White };
            
            var pnlHeader = UIHelper.CreateHeader("Nhập hàng mới");
            pnlHeader.Height = 50;

            // Invoice Info Bar
            var pnlInfo = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 60, Padding = new Padding(10, 10, 10, 5), BackColor = Color.FromArgb(248, 250, 252) };
            
            pnlInfo.Controls.Add(new Label { Text = "Số phiếu:", AutoSize = true, Margin = new Padding(0, 8, 5, 0), Font = new Font("Segoe UI", 10, FontStyle.Bold) });
            txtSoPhieu = new TextBox { Width = 120, Font = new Font("Segoe UI", 11), Text = "PN" + DateTime.Now.ToString("yyMMddHHmm") };
            pnlInfo.Controls.Add(txtSoPhieu);

            pnlInfo.Controls.Add(new Label { Text = "Nhà cung cấp:", AutoSize = true, Margin = new Padding(15, 8, 5, 0), Font = new Font("Segoe UI", 10, FontStyle.Bold) });
            cboNCC = new ComboBox { Width = 200, Font = new Font("Segoe UI", 11), DropDownStyle = ComboBoxStyle.DropDownList };
            pnlInfo.Controls.Add(cboNCC);

            pnlInfo.Controls.Add(new Label { Text = "Ngày:", AutoSize = true, Margin = new Padding(15, 8, 5, 0), Font = new Font("Segoe UI", 10, FontStyle.Bold) });
            dtpNgay = new DateTimePicker { Width = 130, Font = new Font("Segoe UI", 11), Format = DateTimePickerFormat.Short };
            pnlInfo.Controls.Add(dtpNgay);

            // Item Input Bar
            var pnlItemInput = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 65, Padding = new Padding(10, 5, 10, 10), BackColor = Color.FromArgb(248, 250, 252) };
            
            pnlItemInput.Controls.Add(new Label { Text = "Kho:", AutoSize = true, Margin = new Padding(0, 8, 5, 0), Font = new Font("Segoe UI", 9, FontStyle.Bold) });
            cboKho = new ComboBox { Width = 100, Font = new Font("Segoe UI", 10), DropDownStyle = ComboBoxStyle.DropDownList };
            pnlItemInput.Controls.Add(cboKho);

            pnlItemInput.Controls.Add(new Label { Text = "Sản phẩm:", AutoSize = true, Margin = new Padding(10, 8, 5, 0), Font = new Font("Segoe UI", 9, FontStyle.Bold) });
            cboSanPham = new ComboBox { Width = 180, Font = new Font("Segoe UI", 10), DropDownStyle = ComboBoxStyle.DropDownList };
            cboSanPham.SelectedIndexChanged += CboSanPham_Changed;
            pnlItemInput.Controls.Add(cboSanPham);

            pnlItemInput.Controls.Add(new Label { Text = "SL:", AutoSize = true, Margin = new Padding(10, 8, 5, 0), Font = new Font("Segoe UI", 9, FontStyle.Bold) });
            numSoLuong = new NumericUpDown { Width = 60, Font = new Font("Segoe UI", 10), Minimum = 1, Maximum = 10000, Value = 1 };
            pnlItemInput.Controls.Add(numSoLuong);

            pnlItemInput.Controls.Add(new Label { Text = "Giá:", AutoSize = true, Margin = new Padding(10, 8, 5, 0), Font = new Font("Segoe UI", 9, FontStyle.Bold) });
            numDonGia = new NumericUpDown { Width = 110, Font = new Font("Segoe UI", 10), Maximum = 1000000000, ThousandsSeparator = true };
            pnlItemInput.Controls.Add(numDonGia);

            btnThemSP = UIHelper.CreateActionButton("➕", UIHelper.clrPrimary, BtnThemSP_Click);
            btnThemSP.Width = 45; pnlItemInput.Controls.Add(btnThemSP);

            btnXoaDong = UIHelper.CreateActionButton("🗑️", UIHelper.clrDanger, BtnXoaDong_Click);
            btnXoaDong.Width = 45; pnlItemInput.Controls.Add(btnXoaDong);

            dgvChiTiet = UIHelper.CreateModernDGV();
            dgvChiTiet.Dock = DockStyle.Fill;
            dgvChiTiet.DataSource = dtChiTiet;

            var pnlFooter = new Panel { Dock = DockStyle.Bottom, Height = 60, BackColor = Color.White, Padding = new Padding(10) };
            lblTongTien = new Label { Text = "Tổng tiền: 0 đ", Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = UIHelper.clrDanger, Location = new Point(10, 15), AutoSize = true };
            
            btnIn = UIHelper.CreateActionButton("🖨️ Xem trước & In", Color.Gray, BtnIn_Click);
            btnIn.Dock = DockStyle.Right; btnIn.Width = 160;
            
            btnLuu = UIHelper.CreateActionButton("💾 HOÀN TẤT NHẬP HÀNG", UIHelper.clrAccent, BtnLuu_Click);
            btnLuu.Dock = DockStyle.Right; btnLuu.Width = 200; btnLuu.Margin = new Padding(0, 0, 10, 0);

            pnlFooter.Controls.Add(lblTongTien);
            pnlFooter.Controls.Add(btnLuu);
            pnlFooter.Controls.Add(btnIn);

            pnlTop.Controls.Add(dgvChiTiet);
            pnlTop.Controls.Add(pnlFooter);
            pnlTop.Controls.Add(pnlItemInput);
            pnlTop.Controls.Add(pnlInfo);
            pnlTop.Controls.Add(pnlHeader);

            // ===== BOTTOM: Invoice List =====
            var pnlBottom = new Panel { Dock = DockStyle.Fill, Padding = new Padding(15), BackColor = Color.White };
            pnlBottom.Controls.Add(new Label { Text = "Danh sách phiếu nhập", Font = new Font("Segoe UI", 11, FontStyle.Bold), Dock = DockStyle.Top, Height = 35 });
            dgvDanhSach = UIHelper.CreateModernDGV();
            dgvDanhSach.Dock = DockStyle.Fill;
            dgvDanhSach.CellClick += DgvDanhSach_CellClick;
            pnlBottom.Controls.Add(dgvDanhSach);

            splitContainer.Panel1.Controls.Add(pnlTop);
            splitContainer.Panel2.Controls.Add(pnlBottom);
            this.Controls.Add(splitContainer);
        }

        private void LoadCombos()
        {
            try
            {
                DataTable dtNCC = nccBLL.GetAll();
                cboNCC.DisplayMember = "TenNhaCungCap";
                cboNCC.ValueMember = "MaNhaCungCap";
                cboNCC.DataSource = dtNCC;

                DataTable dtKho = khoBLL.GetAll();
                cboKho.DisplayMember = "TenKho";
                cboKho.ValueMember = "MaKho";
                cboKho.DataSource = dtKho;

                DataTable dtSP = spBLL.GetAll();
                cboSanPham.DisplayMember = "TenSanPham";
                cboSanPham.ValueMember = "MaSanPham";
                cboSanPham.DataSource = dtSP;
            }
            catch (Exception ex) { MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message); }
        }

        private void LoadDanhSach()
        {
            try { dgvDanhSach.DataSource = bll.GetAll(); }
            catch { }
        }

        private void CboSanPham_Changed(object? sender, EventArgs e)
        {
            if (cboSanPham.SelectedValue == null) return;
            try
            {
                DataTable dt = spBLL.GetByMa(cboSanPham.SelectedValue.ToString()!);
                if (dt.Rows.Count > 0)
                    numDonGia.Value = Convert.ToDecimal(dt.Rows[0]["DonGia"]);
            }
            catch { }
        }

        private void BtnThemSP_Click(object? sender, EventArgs e)
        {
            if (cboKho.SelectedValue == null || cboSanPham.SelectedValue == null) { MessageBox.Show("Vui lòng chọn kho và sản phẩm."); return; }

            decimal donGia = numDonGia.Value;
            int soLuong = (int)numSoLuong.Value;
            decimal chietKhau = 0; // Fixed: numChietKhau is not used in V3 yet or removed to simplify
            decimal thanhTien = soLuong * donGia;

            dtChiTiet.Rows.Add(
                cboKho.SelectedValue.ToString(),
                cboSanPham.SelectedValue.ToString(),
                cboSanPham.Text,
                soLuong, donGia, chietKhau, thanhTien
            );

            UpdateTongTien();
        }

        private void BtnXoaDong_Click(object? sender, EventArgs e)
        {
            if (dgvChiTiet.CurrentRow == null) return;
            dtChiTiet.Rows.RemoveAt(dgvChiTiet.CurrentRow.Index);
            UpdateTongTien();
        }

        private void UpdateTongTien()
        {
            decimal total = 0;
            foreach (DataRow row in dtChiTiet.Rows)
                total += Convert.ToDecimal(row["ThanhTien"]);
            lblTongTien.Text = $"Tổng tiền: {total:N0} đ";
        }

        private void BtnLuu_Click(object? sender, EventArgs e)
        {
            try
            {
                if (dtChiTiet.Rows.Count == 0) { MessageBox.Show("Vui lòng thêm sản phẩm."); return; }
                var hdn = new HoaDonNhapDTO
                {
                    SoPhieuNhap = txtSoPhieu.Text.Trim(),
                    MaNhaCungCap = cboNCC.SelectedValue?.ToString() ?? "",
                    NgayTao = dtpNgay.Value
                };

                var chiTietList = new List<ChiTietHoaDonNhapDTO>();
                foreach (DataRow row in dtChiTiet.Rows)
                {
                    chiTietList.Add(new ChiTietHoaDonNhapDTO
                    {
                        MaKho = row["MaKho"].ToString()!,
                        MaSanPham = row["MaSanPham"].ToString()!,
                        SoLuong = Convert.ToInt32(row["SoLuong"]),
                        DonGia = Convert.ToDecimal(row["DonGia"]),
                        ChietKhau = Convert.ToDecimal(row["ChietKhau"]),
                        ThanhTien = Convert.ToDecimal(row["ThanhTien"])
                    });
                }

                bll.LuuHoaDon(hdn, chiTietList);
                MessageBox.Show("Lưu hóa đơn nhập thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Reset
                txtSoPhieu.Text = "PN" + DateTime.Now.ToString("yyMMddHHmm");
                dtChiTiet.Clear();
                UpdateTongTien();
                LoadDanhSach();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvDanhSach_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            string soPhieu = dgvDanhSach.Rows[e.RowIndex].Cells["SoPhieuNhap"].Value?.ToString() ?? "";
            try
            {
                DataTable dt = bll.GetChiTiet(soPhieu);
                dgvChiTiet.DataSource = dt;
                txtSoPhieu.Text = soPhieu;

                decimal total = 0;
                foreach (DataRow row in dt.Rows) total += Convert.ToDecimal(row["ThanhTien"]);
                lblTongTien.Text = $"Tổng tiền: {total:N0} đ";
            }
            catch { }
        }

        private void BtnIn_Click(object? sender, EventArgs e)
        {
            PrintDocument doc = new PrintDocument();
            doc.PrintPage += (s, ev) =>
            {
                var g = ev.Graphics!;
                float y = 20;
                var fontTitle = new Font("Segoe UI", 16, FontStyle.Bold);
                var fontBody = new Font("Segoe UI", 10);

                g.DrawString("HÓA ĐƠN NHẬP HÀNG", fontTitle, Brushes.Black, 200, y); y += 40;
                g.DrawString($"Số phiếu: {txtSoPhieu.Text}", fontBody, Brushes.Black, 20, y); y += 25;
                g.DrawString($"Nhà cung cấp: {cboNCC.Text}", fontBody, Brushes.Black, 20, y); y += 25;
                g.DrawString($"Ngày: {dtpNgay.Value:dd/MM/yyyy}", fontBody, Brushes.Black, 20, y); y += 30;

                // Header line
                g.DrawString("STT", fontBody, Brushes.Black, 20, y);
                g.DrawString("Sản phẩm", fontBody, Brushes.Black, 60, y);
                g.DrawString("SL", fontBody, Brushes.Black, 300, y);
                g.DrawString("Đơn giá", fontBody, Brushes.Black, 350, y);
                g.DrawString("Thành tiền", fontBody, Brushes.Black, 480, y);
                y += 20;
                g.DrawLine(Pens.Black, 20, y, 580, y); y += 5;

                int stt = 1;
                decimal tongTien = 0;
                foreach (DataGridViewRow row in dgvChiTiet.Rows)
                {
                    string tenSP = row.Cells["TenSanPham"].Value?.ToString() ?? "";
                    string sl = row.Cells["SoLuong"].Value?.ToString() ?? "0";
                    string dg = string.Format("{0:N0}", row.Cells["DonGia"].Value);
                    string tt = string.Format("{0:N0}", row.Cells["ThanhTien"].Value);
                    tongTien += Convert.ToDecimal(row.Cells["ThanhTien"].Value);

                    g.DrawString(stt.ToString(), fontBody, Brushes.Black, 20, y);
                    g.DrawString(tenSP, fontBody, Brushes.Black, 60, y);
                    g.DrawString(sl, fontBody, Brushes.Black, 300, y);
                    g.DrawString(dg, fontBody, Brushes.Black, 350, y);
                    g.DrawString(tt, fontBody, Brushes.Black, 480, y);
                    y += 22; stt++;
                }
                y += 5;
                g.DrawLine(Pens.Black, 20, y, 580, y); y += 10;
                g.DrawString($"TỔNG CỘNG: {tongTien:N0} đ", new Font("Segoe UI", 12, FontStyle.Bold), Brushes.Black, 350, y);
            };

            PrintPreviewDialog preview = new PrintPreviewDialog { Document = doc, Width = 800, Height = 600 };
            preview.ShowDialog();
        }
    }
}
