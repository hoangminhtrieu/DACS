using QuanLyBanHang.BLL;

namespace QuanLyBanHang.GUI
{
    public class frmSaoLuu : Form
    {
        private TextBox txtLog = null!;
        private BaoCaoBLL bll = new BaoCaoBLL();

        public frmSaoLuu() { InitializeComponent(); }

        private void InitializeComponent()
        {
            this.ApplyModernStyle();
            this.Text = "💾 SAO LƯU & KHÔI PHỤC";

            var pnlHeader = UIHelper.CreateHeader("Sao lưu & Khôi phục");

            var pnlActions = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 80, Padding = new Padding(20, 15, 20, 15), BackColor = Color.White };
            
            var btnBackup = UIHelper.CreateActionButton("💾 SAO LƯU DỮ LIỆU", UIHelper.clrPrimary, BtnBackup_Click);
            btnBackup.Width = 220; btnBackup.Height = 45;
            pnlActions.Controls.Add(btnBackup);

            var btnRestore = UIHelper.CreateActionButton("🔄 KHÔI PHỤC DỮ LIỆU", UIHelper.clrWarning, BtnRestore_Click);
            btnRestore.Width = 220; btnRestore.Height = 45;
            pnlActions.Controls.Add(btnRestore);

            txtLog = new TextBox { Dock = DockStyle.Fill, Multiline = true, ScrollBars = ScrollBars.Vertical, ReadOnly = true, Font = new Font("Consolas", 11), BackColor = Color.FromArgb(15, 23, 42), ForeColor = Color.FromArgb(34, 197, 94), BorderStyle = BorderStyle.None };
            txtLog.Text = $"[{DateTime.Now:HH:mm:ss}] Hệ thống sẵn sàng.\r\n";

            this.Controls.Add(txtLog);
            this.Controls.Add(pnlActions);
            this.Controls.Add(pnlHeader);
        }

        private void BtnBackup_Click(object? sender, EventArgs e)
        {
            using var dlg = new SaveFileDialog { Filter = "Backup Files|*.bak", FileName = $"QuanLyBanHang_{DateTime.Now:yyyyMMdd_HHmmss}.bak", Title = "Chọn nơi lưu file backup" };
            if (dlg.ShowDialog() != DialogResult.OK) return;
            try {
                Log("Đang bắt đầu quá trình sao lưu...");
                bll.BackupDatabase(dlg.FileName);
                Log($"✅ Sao lưu thành công tại: {dlg.FileName}");
                MessageBox.Show("Sao lưu dữ liệu thành công!", "Thông báo");
            } catch (Exception ex) { Log($"❌ Lỗi: {ex.Message}"); MessageBox.Show("Lỗi sao lưu: " + ex.Message, "Lỗi"); }
        }

        private void BtnRestore_Click(object? sender, EventArgs e)
        {
            using var dlg = new OpenFileDialog { Filter = "Backup Files|*.bak", Title = "Chọn file backup" };
            if (dlg.ShowDialog() != DialogResult.OK) return;
            if (MessageBox.Show("⚠️ CẢNH BÁO: Khôi phục sẽ GHI ĐÈ toàn bộ dữ liệu hiện tại!\nBạn có chắc chắn muốn tiếp tục?", "Cảnh báo bảo mật", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            try {
                Log("Đang bắt đầu quá trình khôi phục...");
                bll.RestoreDatabase(dlg.FileName);
                Log($"✅ Khôi phục thành công từ: {dlg.FileName}");
                MessageBox.Show("Khôi phục thành công!\nVui lòng khởi động lại ứng dụng để áp dụng thay đổi.", "Thông báo");
            } catch (Exception ex) { Log($"❌ Lỗi: {ex.Message}"); MessageBox.Show("Lỗi khôi phục: " + ex.Message, "Lỗi"); }
        }

        private void Log(string msg) { txtLog.AppendText($"[{DateTime.Now:HH:mm:ss}] {msg}\r\n"); }
    }
}
