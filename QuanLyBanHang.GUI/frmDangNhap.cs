using QuanLyBanHang.BLL;
using System.Data;

namespace QuanLyBanHang.GUI
{
    public class frmDangNhap : Form
    {
        private TextBox txtUsername = null!, txtPassword = null!;
        private Button btnDangNhap = null!, btnThoat = null!;
        private Panel pnlCard = null!;

        // V3 Design Tokens
        private readonly Color clrPrimary = Color.FromArgb(63, 81, 181); // Indigo
        private readonly Color clrBackground = Color.FromArgb(15, 23, 42); // Deep Slate
        private readonly Color clrTextBase = Color.FromArgb(30, 41, 59);

        public frmDangNhap() { InitializeComponent(); }

        private void InitializeComponent()
        {
            this.Text = "ANTIGRAVITY POS - Login";
            this.Size = new Size(900, 550);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.None; // Frameless modern look
            this.BackColor = clrBackground;

            // Left side: Branding/Logo (Simulated)
            var pnlBranding = new Panel { Dock = DockStyle.Left, Width = 400, BackColor = clrPrimary };
            pnlBranding.Controls.Add(new Label { 
                Text = "🚀\nAG POS V3\nManagement System", 
                Font = new Font("Segoe UI", 24, FontStyle.Bold), 
                ForeColor = Color.White, 
                Dock = DockStyle.Fill, 
                TextAlign = ContentAlignment.MiddleCenter 
            });

            // Right side: Login Card
            var pnlContainer = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(60, 80, 60, 80) };
            
            pnlCard = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };

            var lblTitle = new Label { Text = "Welcome back", Font = new Font("Segoe UI", 22, FontStyle.Bold), ForeColor = clrTextBase, Dock = DockStyle.Top, Height = 50 };
            var lblSubTitle = new Label { Text = "Please enter your details to sign in", Font = new Font("Segoe UI", 10), ForeColor = Color.Gray, Dock = DockStyle.Top, Height = 30 };

            // Username
            var pnlUser = new Panel { Dock = DockStyle.Top, Height = 80, Padding = new Padding(0, 10, 0, 0) };
            pnlUser.Controls.Add(new Label { Text = "Username", Font = new Font("Segoe UI Semibold", 9), ForeColor = clrTextBase, Location = new Point(0, 5), AutoSize = true });
            txtUsername = new TextBox { Name = "txtUsername", AccessibleName = "txtUsername", Location = new Point(0, 30), Width = 350, Font = new Font("Segoe UI", 12), PlaceholderText = "Enter your username" };
            pnlUser.Controls.Add(txtUsername);

            // Password
            var pnlPass = new Panel { Dock = DockStyle.Top, Height = 80 };
            pnlPass.Controls.Add(new Label { Text = "Password", Font = new Font("Segoe UI Semibold", 9), ForeColor = clrTextBase, Location = new Point(0, 5), AutoSize = true });
            txtPassword = new TextBox { Name = "txtPassword", AccessibleName = "txtPassword", Location = new Point(0, 30), Width = 350, Font = new Font("Segoe UI", 12), PasswordChar = '●', PlaceholderText = "••••••••" };
            pnlPass.Controls.Add(txtPassword);

            // Buttons
            btnDangNhap = new Button { Name = "btnDangNhap", AccessibleName = "btnDangNhap", Text = "Sign In", Font = new Font("Segoe UI", 11, FontStyle.Bold), BackColor = clrPrimary, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnDangNhap.FlatAppearance.BorderSize = 0;
            btnDangNhap.Size = new Size(350, 45);
            btnDangNhap.Location = new Point(0, 230);
            btnDangNhap.Click += BtnDangNhap_Click;

            btnThoat = new Button { Name = "btnThoat", AccessibleName = "btnThoat", Text = "×", Font = new Font("Segoe UI", 14), ForeColor = Color.Gray, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand, Size = new Size(30,30), Location = new Point(460, 10) };
            btnThoat.FlatAppearance.BorderSize = 0;
            btnThoat.Click += (s, e) => Application.Exit();

            pnlCard.Controls.Add(btnDangNhap);
            pnlCard.Controls.Add(pnlPass);
            pnlCard.Controls.Add(pnlUser);
            pnlCard.Controls.Add(lblSubTitle);
            pnlCard.Controls.Add(lblTitle);

            pnlContainer.Controls.Add(pnlCard);
            pnlContainer.Controls.Add(btnThoat); // Exit button on top right of container

            this.Controls.Add(pnlContainer);
            this.Controls.Add(pnlBranding);
            this.AcceptButton = btnDangNhap;
            
            // Allow dragging (modern frameless)
            bool dragging = false; Point dragCursorPoint = Point.Empty; Point dragFormPoint = Point.Empty;
            pnlBranding.MouseDown += (s, e) => { dragging = true; dragCursorPoint = Cursor.Position; dragFormPoint = this.Location; };
            pnlBranding.MouseMove += (s, e) => { if (dragging) { Point dif = Point.Subtract(Cursor.Position, new Size(dragCursorPoint)); this.Location = Point.Add(dragFormPoint, new Size(dif)); } };
            pnlBranding.MouseUp += (s, e) => dragging = false;
        }

        private void BtnDangNhap_Click(object? sender, EventArgs e)
        {
            try {
                TaiKhoanBLL bll = new TaiKhoanBLL();
                DataTable dt = bll.DangNhap(txtUsername.Text.Trim(), txtPassword.Text.Trim());
                if (dt.Rows.Count > 0) {
                    if (dt.Rows[0]["TrangThai"].ToString() == "Locked") {
                        MessageBox.Show("Tài khoản đã bị khóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning); return;
                    }
                    string vaiTro = dt.Rows[0]["VaiTro"].ToString() ?? "NhanVien";
                    this.Hide();
                    frmMain mainForm = new frmMain(txtUsername.Text.Trim(), vaiTro);
                    mainForm.FormClosed += (s, args) => Application.Exit();
                    mainForm.Show();
                } else {
                    MessageBox.Show("Sai tài khoản hoặc mật khẩu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            } catch (Exception ex) { MessageBox.Show(ex.Message); }
        }
    }
}
