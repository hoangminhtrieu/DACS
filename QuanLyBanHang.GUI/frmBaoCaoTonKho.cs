using QuanLyBanHang.BLL;
using ClosedXML.Excel;
using System.Data;

namespace QuanLyBanHang.GUI
{
    public class frmBaoCaoTonKho : Form
    {
        private DataGridView dgv = null!;
        private DateTimePicker dtpTu = null!, dtpDen = null!;
        private BaoCaoBLL bll = new();
    
        public frmBaoCaoTonKho() { InitializeComponent(); }

        private void InitializeComponent()
        {
            this.ApplyModernStyle();
            this.Text = "📊 BÁO CÁO TỒN KHO";

            var pnlHeader = UIHelper.CreateHeader("Báo cáo Tồn kho");

            // Filter Bar
            var pnlFilter = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 60, Padding = new Padding(20, 10, 20, 10), BackColor = Color.White, VerticalScroll = { Visible = false } };
            
            pnlFilter.Controls.Add(new Label { Text = "Từ ngày:", AutoSize = true, Margin = new Padding(0, 8, 5, 0), Font = new Font("Segoe UI", 10, FontStyle.Bold) });
            dtpTu = new DateTimePicker { Width = 130, Font = new Font("Segoe UI", 11), Format = DateTimePickerFormat.Short, Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1) };
            pnlFilter.Controls.Add(dtpTu);

            pnlFilter.Controls.Add(new Label { Text = "Đến ngày:", AutoSize = true, Margin = new Padding(15, 8, 5, 0), Font = new Font("Segoe UI", 10, FontStyle.Bold) });
            dtpDen = new DateTimePicker { Width = 130, Font = new Font("Segoe UI", 11), Format = DateTimePickerFormat.Short };
            pnlFilter.Controls.Add(dtpDen);

            var btnXem = UIHelper.CreateActionButton("📋 Xem báo cáo", UIHelper.clrPrimary, BtnXem_Click);
            btnXem.Width = 140; pnlFilter.Controls.Add(btnXem);

            var btnExcel = UIHelper.CreateActionButton("📥 Xuất Excel", UIHelper.clrAccent, BtnExcel_Click);
            btnExcel.Width = 130; pnlFilter.Controls.Add(btnExcel);

            dgv = UIHelper.CreateModernDGV();
            dgv.Dock = DockStyle.Fill;

            this.Controls.Add(dgv);
            this.Controls.Add(pnlFilter);
            this.Controls.Add(pnlHeader);
        }

        private void BtnXem_Click(object? sender, EventArgs e)
        {
            try {
                dgv.DataSource = bll.BaoCaoTonKho(dtpTu.Value.Date, dtpDen.Value.Date.AddDays(1).AddSeconds(-1));
                if (dgv.Columns.Count > 0) {
                    var ns = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight };
                    foreach (var col in new[] { "TonDauKy", "SoLuongNhap", "SoLuongXuat", "TonCuoiKy", "DonGia", "GiaTriTon" })
                        if (dgv.Columns.Contains(col)) dgv.Columns[col].DefaultCellStyle = ns;
                    
                    foreach (DataGridViewRow row in dgv.Rows)
                        if (row.Cells["TonCuoiKy"].Value != null && Convert.ToInt32(row.Cells["TonCuoiKy"].Value) < 0)
                            row.DefaultCellStyle.ForeColor = UIHelper.clrDanger;
                }
            } catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        private void BtnExcel_Click(object? sender, EventArgs e)
        {
            if (dgv.DataSource == null) { MessageBox.Show("Chưa có dữ liệu."); return; }
            using var dlg = new SaveFileDialog { Filter = "Excel|*.xlsx", FileName = $"TonKho_{DateTime.Now:yyyyMMdd}" };
            if (dlg.ShowDialog() != DialogResult.OK) return;
            try {
                var dt = (DataTable)dgv.DataSource;
                using var wb = new XLWorkbook();
                var ws = wb.Worksheets.Add("TonKho");
                for (int c = 0; c < dt.Columns.Count; c++) ws.Cell(1, c + 1).Value = dt.Columns[c].ColumnName;
                for (int r = 0; r < dt.Rows.Count; r++)
                    for (int c = 0; c < dt.Columns.Count; c++) {
                        var v = dt.Rows[r][c];
                        if (v is decimal d) ws.Cell(r + 2, c + 1).Value = d;
                        else if (v is int i) ws.Cell(r + 2, c + 1).Value = i;
                        else ws.Cell(r + 2, c + 1).Value = v?.ToString() ?? "";
                    }
                ws.Range(1, 1, 1, dt.Columns.Count).Style.Font.Bold = true;
                ws.Columns().AdjustToContents();
                wb.SaveAs(dlg.FileName);
                MessageBox.Show("Xuất Excel thành công!", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
            } catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }
    }
}
