using QuanLyBanHang.BLL;
using ClosedXML.Excel;
using System.Data;

namespace QuanLyBanHang.GUI
{
    public class frmDoanhThu : Form
    {
        private DataGridView dgv = null!;
        private DateTimePicker dtpTu = null!, dtpDen = null!;
        private NumericUpDown numNam = null!;
        private Label lblTong = null!;
        private BaoCaoBLL bll = new BaoCaoBLL();

        public frmDoanhThu() { InitializeComponent(); }

        private void InitializeComponent()
        {
            this.ApplyModernStyle();
            this.Text = "💰 BÁO CÁO DOANH THU";

            var pnlHeader = UIHelper.CreateHeader("Báo cáo Doanh thu");

            // Filter Bar
            var pnlFilter = new FlowLayoutPanel { 
                Dock = DockStyle.Top, 
                Height = 110, 
                Padding = new Padding(20, 10, 20, 10), 
                BackColor = Color.White 
            };
            
            pnlFilter.Controls.Add(new Label { 
                Text = "Từ ngày:", 
                AutoSize = true, 
                Margin = new Padding(0, 8, 5, 0), 
                Font = new Font("Segoe UI", 10, FontStyle.Bold) 
            });

            dtpTu = new DateTimePicker { 
                Width = 130, 
                Font = new Font("Segoe UI", 11), 
                Format = DateTimePickerFormat.Short, 
                Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1) 
            };
            pnlFilter.Controls.Add(dtpTu);

            pnlFilter.Controls.Add(new Label { 
                Text = "Đến:", 
                AutoSize = true, 
                Margin = new Padding(10, 8, 5, 0), 
                Font = new Font("Segoe UI", 10, FontStyle.Bold) 
            });

            dtpDen = new DateTimePicker { 
                Width = 130, 
                Font = new Font("Segoe UI", 11), 
                Format = DateTimePickerFormat.Short 
            };
            pnlFilter.Controls.Add(dtpDen);

            var btnXemNgay = UIHelper.CreateActionButton("📋 Xem theo ngày", UIHelper.clrPrimary, (s, e) => LoadData(() => bll.DoanhThuTheoNgay(dtpTu.Value.Date, dtpDen.Value.Date.AddDays(1))));
            pnlFilter.Controls.Add(btnXemNgay);

            var pnlYear = new FlowLayoutPanel { Width = 800, Height = 45, Padding = new Padding(0, 5, 0, 0) };
            pnlYear.Controls.Add(new Label { Text = "Năm:", AutoSize = true, Margin = new Padding(0, 8, 5, 0), Font = new Font("Segoe UI", 10, FontStyle.Bold) });
            numNam = new NumericUpDown { Width = 80, Font = new Font("Segoe UI", 11), Minimum = 2000, Maximum = 2100, Value = DateTime.Now.Year };
            pnlYear.Controls.Add(numNam);

            var btnXemThang = UIHelper.CreateActionButton("📊 Xem theo tháng", UIHelper.clrPrimary, (s, e) => LoadData(() => bll.DoanhThuTheoThang((int)numNam.Value)));
            pnlYear.Controls.Add(btnXemThang);

            var btnExcel = UIHelper.CreateActionButton("📥 Xuất Excel", UIHelper.clrAccent, BtnExcel_Click);
            pnlYear.Controls.Add(btnExcel);
            
            pnlFilter.Controls.Add(pnlYear);

            dgv = UIHelper.CreateModernDGV();
            dgv.Dock = DockStyle.Fill;

            var pnlFoot = new Panel { Dock = DockStyle.Bottom, Height = 60, BackColor = Color.FromArgb(248, 250, 252), Padding = new Padding(20, 10, 20, 10) };
            lblTong = new Label { Text = "Tổng doanh thu: 0 đ", Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = UIHelper.clrAccent, Dock = DockStyle.Right, AutoSize = true };
            pnlFoot.Controls.Add(lblTong);

            this.Controls.Add(dgv);
            this.Controls.Add(pnlFoot);
            this.Controls.Add(pnlFilter);
            this.Controls.Add(pnlHeader);
        }

        private void LoadData(Func<DataTable> source)
        {
            try
            {
                dgv.DataSource = source();
                TinhTong();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải dữ liệu: {ex.Message}", "Lỗi");
            }
        }

        private void TinhTong()
        {
            decimal total = 0;
            if (!dgv.Columns.Contains("DoanhThu")) return;
            foreach (DataGridViewRow r in dgv.Rows)
            {
                if (r.Cells["DoanhThu"].Value is decimal val)
                    total += val;
                else if (r.Cells["DoanhThu"].Value != null && r.Cells["DoanhThu"].Value != DBNull.Value)
                    total += Convert.ToDecimal(r.Cells["DoanhThu"].Value);
            }
            lblTong.Text = $"Tổng doanh thu: {total:N0} đ";
        }

        private void BtnExcel_Click(object? sender, EventArgs e)
        {
            if (dgv.DataSource == null) { MessageBox.Show("Chưa có dữ liệu."); return; }
            using var dlg = new SaveFileDialog { Filter = "Excel|*.xlsx", FileName = $"DoanhThu_{DateTime.Now:yyyyMMdd}" };
            if (dlg.ShowDialog() != DialogResult.OK) return;
            try {
                var dt = (DataTable)dgv.DataSource;
                using var wb = new XLWorkbook();
                var ws = wb.Worksheets.Add("DoanhThu");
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
                MessageBox.Show("Xuất Excel thành công!", "Thông báo");
            } catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }
    }
}
