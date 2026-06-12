using QuanLyBanHang.BLL;
using QuanLyBanHang.DTO;
using System.Data;

namespace QuanLyBanHang.GUI
{
    public class frmTraHang : Form
    {
        private TextBox txtMaTra = null!, txtSoPhieu = null!, txtLyDo = null!;
        private DataGridView dgvChiTietHD = null!;
        private Label lblTongHoan = null!;
        private HoaDonXuatBLL hdBLL = new(); private TraHangBLL traBLL = new();
        private DataTable? dtChiTietHD;

        public frmTraHang() { InitializeComponent(); }

        private void InitializeComponent()
        {
            this.ApplyModernStyle();
            this.Text = "↩️ TRẢ HÀNG & HOÀN TIỀN";

            var pnlHeader = UIHelper.CreateHeader("Trả hàng / Hoàn tiền");
            
            // Return Info Panel
            var pnlInfo = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 100, Padding = new Padding(20, 10, 20, 10), BackColor = Color.White };
            
            var pnlRow1 = new Panel { Width = 800, Height = 35, Margin = new Padding(0) };
            pnlRow1.Controls.Add(new Label { Text = "Mã trả hàng:", AutoSize = true, Location = new Point(0, 8), Font = new Font("Segoe UI", 10, FontStyle.Bold) });
            txtMaTra = new TextBox { Location = new Point(120, 5), Width = 150, Font = new Font("Segoe UI", 11), Text = $"TH{DateTime.Now:yyMMddHHmm}" };
            pnlRow1.Controls.Add(txtMaTra);
            
            pnlRow1.Controls.Add(new Label { Text = "Số phiếu xuất:", AutoSize = true, Location = new Point(300, 8), Font = new Font("Segoe UI", 10, FontStyle.Bold) });
            txtSoPhieu = new TextBox { Location = new Point(420, 5), Width = 150, Font = new Font("Segoe UI", 11) };
            pnlRow1.Controls.Add(txtSoPhieu);
            
            var btnTimHD = UIHelper.CreateActionButton("🔍 Tìm hóa đơn", UIHelper.clrPrimary, BtnTimHD_Click);
            btnTimHD.Location = new Point(580, 2);
            pnlRow1.Controls.Add(btnTimHD);
            pnlInfo.Controls.Add(pnlRow1);

            var pnlRow2 = new Panel { Width = 800, Height = 35, Margin = new Padding(0, 10, 0, 0) };
            pnlRow2.Controls.Add(new Label { Text = "Lý do trả hàng:", AutoSize = true, Location = new Point(0, 8), Font = new Font("Segoe UI", 10, FontStyle.Bold) });
            txtLyDo = new TextBox { Location = new Point(120, 5), Width = 450, Font = new Font("Segoe UI", 11) };
            pnlRow2.Controls.Add(txtLyDo);
            pnlInfo.Controls.Add(pnlRow2);

            dgvChiTietHD = UIHelper.CreateModernDGV();
            dgvChiTietHD.Dock = DockStyle.Fill;

            var pnlBottom = new Panel { Dock = DockStyle.Bottom, Height = 70, BackColor = Color.FromArgb(248, 250, 252), Padding = new Padding(20) };
            lblTongHoan = new Label { Text = "Tổng tiền hoàn: 0 đ", Font = new Font("Segoe UI", 15, FontStyle.Bold), ForeColor = UIHelper.clrDanger, Dock = DockStyle.Left, AutoSize = true };
            
            var btnTraAct = UIHelper.CreateActionButton("↩️ XÁC NHẬN TRẢ HÀNG", UIHelper.clrDanger, BtnTra_Click);
            btnTraAct.Dock = DockStyle.Right; btnTraAct.Width = 250; btnTraAct.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            
            pnlBottom.Controls.Add(lblTongHoan);
            pnlBottom.Controls.Add(btnTraAct);

            this.Controls.Add(dgvChiTietHD);
            this.Controls.Add(pnlBottom);
            this.Controls.Add(pnlInfo);
            this.Controls.Add(pnlHeader);
        }

        private void BtnTimHD_Click(object? sender, EventArgs e)
        {
            try
            {
                dtChiTietHD = hdBLL.GetChiTiet(txtSoPhieu.Text.Trim());
                if (dtChiTietHD.Rows.Count == 0) { MessageBox.Show("Không tìm thấy hóa đơn."); return; }

                // Thêm cột SoLuongTra (editable)
                if (!dtChiTietHD.Columns.Contains("SoLuongTra"))
                    dtChiTietHD.Columns.Add("SoLuongTra", typeof(int));
                foreach (DataRow row in dtChiTietHD.Rows) row["SoLuongTra"] = 0;

                dgvChiTietHD.DataSource = dtChiTietHD;
                dgvChiTietHD.Columns["SoLuongTra"].ReadOnly = false;
                dgvChiTietHD.CellEndEdit += (s, ev) =>
                {
                    decimal total = 0;
                    foreach (DataRow row in dtChiTietHD.Rows)
                    {
                        int slTra = row["SoLuongTra"] == DBNull.Value ? 0 : Convert.ToInt32(row["SoLuongTra"]);
                        total += slTra * Convert.ToDecimal(row["DonGia"]);
                    }
                    lblTongHoan.Text = $"Tổng tiền hoàn: {total:N0} đ";
                };
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        private void BtnTra_Click(object? sender, EventArgs e)
        {
            if (dtChiTietHD == null || dtChiTietHD.Rows.Count == 0) { MessageBox.Show("Chưa có hóa đơn nào."); return; }
            try
            {
                var list = new List<ChiTietTraHangDTO>();
                decimal tongHoan = 0;
                foreach (DataRow row in dtChiTietHD.Rows)
                {
                    int slTra = row["SoLuongTra"] == DBNull.Value ? 0 : Convert.ToInt32(row["SoLuongTra"]);
                    if (slTra > 0)
                    {
                        decimal thanhTien = slTra * Convert.ToDecimal(row["DonGia"]);
                        tongHoan += thanhTien;
                        list.Add(new ChiTietTraHangDTO
                        {
                            MaSanPham = row["MaSanPham"].ToString()!,
                            MaKho = row["MaKho"].ToString()!,
                            SoLuong = slTra,
                            DonGia = Convert.ToDecimal(row["DonGia"]),
                            ThanhTien = thanhTien
                        });
                    }
                }
                if (list.Count == 0) { MessageBox.Show("Chưa nhập số lượng trả cho sản phẩm nào."); return; }

                var th = new TraHangDTO { MaTraHang = txtMaTra.Text.Trim(), SoPhieuXuat = txtSoPhieu.Text.Trim(), NgayTra = DateTime.Now, LyDo = txtLyDo.Text.Trim(), TongTienHoan = tongHoan };
                traBLL.LuuTraHang(th, list);
                MessageBox.Show($"Trả hàng thành công! Hoàn tiền: {tongHoan:N0} đ", "✅ Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtMaTra.Text = $"TH{DateTime.Now:yyMMddHHmm}";
                txtSoPhieu.Clear(); txtLyDo.Clear();
                dtChiTietHD = null; dgvChiTietHD.DataSource = new DataTable();
                lblTongHoan.Text = "Tổng tiền hoàn: 0 đ";
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
    }
}
