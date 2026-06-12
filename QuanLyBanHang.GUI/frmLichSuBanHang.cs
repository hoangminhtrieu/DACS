using QuanLyBanHang.BLL;
using System.Data;

namespace QuanLyBanHang.GUI
{
    public class frmLichSuBanHang : Form
    {
        private DataGridView dgvHoaDon = null!, dgvChiTiet = null!;
        private TextBox txtSearch = null!;
        private HoaDonXuatBLL bll = new();

        public frmLichSuBanHang() { InitializeComponent(); LoadData(); }

        private void InitializeComponent()
        {
            this.ApplyModernStyle();
            this.Text = "📜 LỊCH SỬ BÁN HÀNG";

            var pnlHeader = UIHelper.CreateHeader("Lịch sử bán hàng");

            var pnlActions = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 60, Padding = new Padding(20, 10, 20, 10), BackColor = Color.White };
            
            txtSearch = new TextBox { Width = 250, Font = new Font("Segoe UI", 11), PlaceholderText = "🔍 Tìm số phiếu, khách hàng..." };
            txtSearch.TextChanged += (s, e) => { dgvHoaDon.DataSource = string.IsNullOrWhiteSpace(txtSearch.Text) ? bll.GetAll() : bll.Search(txtSearch.Text.Trim()); };
            pnlActions.Controls.Add(txtSearch);

            pnlActions.Controls.Add(UIHelper.CreateActionButton("❌ Hủy Hóa Đơn", UIHelper.clrDanger, BtnHuy_Click));
            pnlActions.Controls.Add(UIHelper.CreateActionButton("🔄 Làm mới", UIHelper.clrPrimary, (s, e) => LoadData()));

            var split = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Horizontal, SplitterDistance = 300, SplitterWidth = 8, BackColor = Color.FromArgb(241, 245, 249) };

            // Panel 1: List
            var pnlLeft = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };
            var lblListTitle = new Label { Text = "Danh sách hóa đơn", Font = new Font("Segoe UI", 10, FontStyle.Bold), Dock = DockStyle.Top, Height = 30 };
            dgvHoaDon = UIHelper.CreateModernDGV();
            dgvHoaDon.Dock = DockStyle.Fill;
            dgvHoaDon.CellClick += (s, e) => {
                if (e.RowIndex < 0) return;
                string sp = dgvHoaDon.Rows[e.RowIndex].Cells["SoPhieuXuat"].Value?.ToString() ?? "";
                dgvChiTiet.DataSource = bll.GetChiTiet(sp);
                FormatMoneyColumns(dgvChiTiet);
            };
            // WinForms dock order: Fill first, then Top (processed in reverse)
            pnlLeft.Controls.Add(dgvHoaDon);
            pnlLeft.Controls.Add(lblListTitle);
            split.Panel1.Controls.Add(pnlLeft);

            // Panel 2: Detail
            var pnlRight = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };
            var lblDetailTitle = new Label { Text = "Chi tiết hóa đơn", Font = new Font("Segoe UI", 10, FontStyle.Bold), Dock = DockStyle.Top, Height = 30 };
            dgvChiTiet = UIHelper.CreateModernDGV();
            dgvChiTiet.Dock = DockStyle.Fill;
            // WinForms dock order: Fill first, then Top (processed in reverse)
            pnlRight.Controls.Add(dgvChiTiet);
            pnlRight.Controls.Add(lblDetailTitle);
            split.Panel2.Controls.Add(pnlRight);

            this.Controls.Add(split);
            this.Controls.Add(pnlActions);
            this.Controls.Add(pnlHeader);
        }

        private void FormatMoneyColumns(DataGridView dgv)
        {
            string[] moneyCols = { "Thue", "GiamGia", "TienKhachDua", "TienThua", "DonGia", "ThanhTien", "ChietKhau" };
            foreach (DataGridViewColumn col in dgv.Columns)
                if (Array.Exists(moneyCols, c => c == col.Name))
                    col.DefaultCellStyle.Format = "N0";
        }

        private void LoadData()
        {
            try {
                dgvHoaDon.DataSource = bll.GetAll();
                FormatMoneyColumns(dgvHoaDon);
                dgvHoaDon.CellFormatting += (s, e) => {
                    if (e.ColumnIndex >= 0 && dgvHoaDon.Columns[e.ColumnIndex].Name == "TrangThai" && e.Value != null) {
                        string val = e.Value.ToString()!;
                        if (val == "Cancelled") e.CellStyle!.ForeColor = UIHelper.clrDanger;
                        else if (val == "Hold") e.CellStyle!.ForeColor = UIHelper.clrWarning;
                        else e.CellStyle!.ForeColor = UIHelper.clrAccent;
                        e.CellStyle!.Font = new Font(dgvHoaDon.Font, FontStyle.Bold);
                    }
                };
            } catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        private void BtnHuy_Click(object? sender, EventArgs e)
        {
            if (dgvHoaDon.CurrentRow == null) return;
            string soPhieu = dgvHoaDon.CurrentRow.Cells["SoPhieuXuat"].Value?.ToString() ?? "";
            string trangThai = dgvHoaDon.CurrentRow.Cells["TrangThai"].Value?.ToString() ?? "";
            if (trangThai == "Cancelled") { MessageBox.Show("Hóa đơn đã bị hủy trước đó."); return; }
            if (MessageBox.Show($"Bạn có chắc chắn muốn hủy hóa đơn '{soPhieu}'?\nThao tác này sẽ hoàn lại số lượng tồn kho.", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try { bll.HuyHoaDon(soPhieu); LoadData(); MessageBox.Show("Đã hủy hóa đơn thành công!"); }
                catch (Exception ex) { MessageBox.Show(ex.Message); }
            }
        }
    }
}
