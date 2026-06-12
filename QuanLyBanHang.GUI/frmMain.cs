using QuanLyBanHang.BLL;
using System.Data;

namespace QuanLyBanHang.GUI
{
    public class frmMain : Form
    {
        private Panel pnlSidebar = null!;
        private Panel pnlHeader = null!;
        private Panel pnlContent = null!;
        private Label lblTitle = null!;
        private Label lblUserInfo = null!;
        private string _currentUser;
        private string _vaiTro;

        // Color Palette
        private readonly Color clrSidebar = Color.FromArgb(15, 23, 42); // Deep Slate
        private readonly Color clrHeader = Color.White;
        private readonly Color clrPrimary = Color.FromArgb(63, 81, 181); // Indigo
        private readonly Color clrAccent = Color.FromArgb(16, 185, 129); // Emerald
        private readonly Color clrTextLight = Color.FromArgb(248, 250, 252);
        private readonly Color clrBackground = Color.FromArgb(241, 245, 249);

        public frmMain(string username, string vaiTro)
        {
            _currentUser = username;
            _vaiTro = vaiTro;
            InitializeComponent();
            ShowDashboard();
        }

        private void InitializeComponent()
        {
            this.Text = "ANTIGRAVITY POS - Version 3.0";
            this.Size = new Size(1300, 800);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = clrBackground;
            this.Font = new Font("Segoe UI", 10);

            // 1. Sidebar
            pnlSidebar = new Panel
            {
                Width = 250,
                Dock = DockStyle.Left,
                BackColor = clrSidebar,
                Padding = new Padding(0, 20, 0, 0)
            };

            // Logo area in sidebar
            Label lblLogo = new Label
            {
                Text = "🚀 AG POS V3",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = clrTextLight,
                Dock = DockStyle.Top,
                Height = 60,
                TextAlign = ContentAlignment.MiddleCenter
            };
            pnlSidebar.Controls.Add(lblLogo);

            // Menu Items for Sidebar
            AddSidebarButton("🏠 Trang chủ", (s, e) => ShowDashboard(), true);
            AddSidebarButton("🛒 Bán hàng (POS)", (s, e) => OpenFormInPanel(new frmPOS()));
            AddSidebarSeparator("DANH MỤC");
            AddSidebarButton("📁 Danh mục", (s, e) => OpenFormInPanel(new frmDanhMuc()));
            AddSidebarButton("👥 Khách hàng", (s, e) => OpenFormInPanel(new frmKhachHang()));
            AddSidebarButton("📦 Sản phẩm", (s, e) => OpenFormInPanel(new frmSanPham()));
            AddSidebarButton("🏭 Nhà cung cấp", (s, e) => OpenFormInPanel(new frmNhaCungCap()));
            AddSidebarButton("🏢 Kho hàng", (s, e) => OpenFormInPanel(new frmKho()));

            AddSidebarSeparator("GIAO DỊCH");
            AddSidebarButton("📄 HĐ Nhập", (s, e) => OpenFormInPanel(new frmHoaDonNhap()));
            AddSidebarButton("🧾 HĐ Xuất", (s, e) => OpenFormInPanel(new frmHoaDonXuat()));
            AddSidebarButton("🕒 Lịch sử", (s, e) => OpenFormInPanel(new frmLichSuBanHang()));
            AddSidebarButton("↩️ Trả hàng", (s, e) => OpenFormInPanel(new frmTraHang()));

            AddSidebarSeparator("THỐNG KÊ");
            AddSidebarButton("📊 Doanh thu", (s, e) => OpenFormInPanel(new frmDoanhThu()));
            AddSidebarButton("📉 Tồn kho", (s, e) => OpenFormInPanel(new frmBaoCaoTonKho()));

            if (_vaiTro == "Admin")
            {
                AddSidebarSeparator("HỆ THỐNG");
                AddSidebarButton("⚙️ Tài khoản", (s, e) => OpenFormInPanel(new frmTaiKhoan()));
                AddSidebarButton("💾 Sao lưu", (s, e) => OpenFormInPanel(new frmSaoLuu()));
            }

            // Power button at bottom
            Button btnLogout = new Button
            {
                Text = "🚪 Đăng xuất",
                Dock = DockStyle.Bottom,
                Height = 50,
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0, MouseOverBackColor = Color.FromArgb(220, 38, 38) },
                ForeColor = clrTextLight,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.Transparent
            };
            btnLogout.Click += (s, e) =>
            {
                if (MessageBox.Show("Bạn có muốn đăng xuất?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                { this.Hide(); new frmDangNhap().Show(); }
            };
            pnlSidebar.Controls.Add(btnLogout);

            // 2. Header
            pnlHeader = new Panel
            {
                Height = 65,
                Dock = DockStyle.Top,
                BackColor = clrHeader,
                Padding = new Padding(20, 0, 20, 0)
            };
            pnlHeader.Paint += (s, e) => e.Graphics.DrawLine(new Pen(Color.FromArgb(226, 232, 240), 1), 0, pnlHeader.Height - 1, pnlHeader.Width, pnlHeader.Height - 1);

            lblTitle = new Label
            {
                Text = "Bảng điều khiển",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = clrSidebar,
                Dock = DockStyle.Left,
                TextAlign = ContentAlignment.MiddleLeft,
                AutoSize = true
            };

            lblUserInfo = new Label
            {
                Text = $"👤 {_currentUser} ({_vaiTro})",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(71, 85, 105),
                Dock = DockStyle.Right,
                TextAlign = ContentAlignment.MiddleRight,
                AutoSize = true
            };

            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(lblUserInfo);

            // 3. Content Panel
            pnlContent = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = clrBackground
            };

            this.Controls.Add(pnlContent);
            this.Controls.Add(pnlHeader);
            this.Controls.Add(pnlSidebar);
        }

        private void AddSidebarButton(string text, EventHandler onClick, bool isTop = false)
        {
            Button btn = new Button
            {
                Text = "   " + text,
                Dock = DockStyle.Top,
                Height = 45,
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0, MouseOverBackColor = Color.FromArgb(30, 41, 59) },
                ForeColor = Color.FromArgb(148, 163, 184),
                Font = new Font("Segoe UI Semibold", 10),
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = Color.Transparent,
                Padding = new Padding(20, 0, 0, 0)
            };
            btn.Click += (s, e) =>
            {
                ResetSidebarButtons();
                btn.ForeColor = Color.White;
                btn.BackColor = Color.FromArgb(31, 41, 55);
                lblTitle.Text = text.Substring(text.IndexOf(' ') + 1);
                onClick(s, e);
            };
            
            // Add in reverse to maintain order since we use DockStyle.Top
            // But actually we want them in order. Let's use a workaround or index.
            // A simple way is to add them to a FlowLayoutPanel docked fill.
            // For now, I'll add them to a list and then add in reverse.
            pnlSidebar.Controls.Add(btn);
            btn.BringToFront(); // This keeps them in the order they are added
        }

        private void AddSidebarSeparator(string title)
        {
            Label lbl = new Label
            {
                Text = title,
                Dock = DockStyle.Top,
                Height = 30,
                ForeColor = Color.FromArgb(71, 85, 105),
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                TextAlign = ContentAlignment.BottomLeft,
                Padding = new Padding(25, 0, 0, 5)
            };
            pnlSidebar.Controls.Add(lbl);
            lbl.BringToFront();
        }

        private void ResetSidebarButtons()
        {
            foreach (Control ctrl in pnlSidebar.Controls)
            {
                if (ctrl is Button btn)
                {
                    btn.ForeColor = Color.FromArgb(148, 163, 184);
                    btn.BackColor = Color.Transparent;
                }
            }
        }

        private void ShowDashboard()
        {
            pnlContent.Controls.Clear();
            var dashPanel = new Panel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(30) };

            try
            {
                BaoCaoBLL bll = new BaoCaoBLL();
                DataTable dt = bll.GetDashboardStats();
                if (dt.Rows.Count > 0)
                {
                    var row = dt.Rows[0];
                    var cards = new (string title, string value, string icon, Color color)[]
                    {
                        ("Tổng Sản phẩm", row["TongSanPham"].ToString()!, "📦", Color.FromArgb(79, 70, 229)),
                        ("Khách hàng", row["TongKhachHang"].ToString()!, "👥", Color.FromArgb(16, 185, 129)),
                        ("Nhà cung cấp", row["TongNhaCungCap"].ToString()!, "🏢", Color.FromArgb(245, 158, 11)),
                        ("Hóa đơn đã bán", row["TongHoaDonXuat"].ToString()!, "🧾", Color.FromArgb(236, 72, 153)),
                        ("Doanh thu tổng", string.Format("{0:N0}", row["TongDoanhThu"]), "💰", Color.FromArgb(14, 165, 233))
                    };

                    FlowLayoutPanel flow = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, WrapContents = true };
                    foreach (var c in cards)
                    {
                        flow.Controls.Add(CreateDashboardCard(c.title, c.value, c.icon, c.color));
                    }
                    dashPanel.Controls.Add(flow);

                    // Add a space
                    Panel spacer = new Panel { Dock = DockStyle.Top, Height = 40 };
                    dashPanel.Controls.Add(spacer);

                    // Cảnh báo hết hàng
                    SanPhamBLL spBll = new SanPhamBLL();
                    DataTable dtCanhBao = spBll.GetCanhBaoHetHang();
                    if (dtCanhBao.Rows.Count > 0)
                    {
                        var pnlAlert = new Panel
                        {
                            Dock = DockStyle.Top,
                            Height = 60,
                            BackColor = Color.FromArgb(254, 242, 242),
                            Padding = new Padding(20, 0, 0, 0)
                        };
                        pnlAlert.Controls.Add(new Label { Text = $"⚠️ {dtCanhBao.Rows.Count} sản phẩm có tồn kho dưới mức tối thiểu. Hãy kiểm tra ngay!", ForeColor = Color.FromArgb(220, 38, 38), Font = new Font("Segoe UI", 11, FontStyle.Bold), Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft });
                        dashPanel.Controls.Add(pnlAlert);
                    }
                }
            }
            catch (Exception ex)
            {
                dashPanel.Controls.Add(new Label { Text = $"⚠️ Lỗi kết nối dữ liệu: {ex.Message}", Font = new Font("Segoe UI", 11), ForeColor = Color.Red, Dock = DockStyle.Top, AutoSize = true });
            }
            pnlContent.Controls.Add(dashPanel);
        }

        private Panel CreateDashboardCard(string title, string value, string icon, Color color)
        {
            var card = new Panel { Size = new Size(240, 130), BackColor = Color.White, Margin = new Padding(0, 0, 20, 20) };
            card.Paint += (s, e) => {
                ControlPaint.DrawBorder(e.Graphics, card.ClientRectangle, Color.FromArgb(241, 245, 249), ButtonBorderStyle.Solid);
            };

            Label lblIcon = new Label { Text = icon, Font = new Font("Segoe UI", 24), ForeColor = color, Location = new Point(170, 20), Size = new Size(50, 50), TextAlign = ContentAlignment.MiddleCenter };
            Label lblTitle = new Label { Text = title, Font = new Font("Segoe UI", 9, FontStyle.Bold), ForeColor = Color.FromArgb(100, 116, 139), Location = new Point(20, 20), AutoSize = true };
            Label lblValue = new Label { Text = value, Font = new Font("Segoe UI", 20, FontStyle.Bold), ForeColor = Color.FromArgb(15, 23, 42), Location = new Point(15, 55), AutoSize = true };

            card.Controls.Add(lblIcon);
            card.Controls.Add(lblTitle);
            card.Controls.Add(lblValue);
            return card;
        }

        private void OpenFormInPanel(Form form)
        {
            // Dispose and close existing child forms/controls in pnlContent to prevent resource leaks
            foreach (Control ctrl in pnlContent.Controls)
            {
                if (ctrl is Form oldForm)
                {
                    oldForm.Close();
                }
                ctrl.Dispose();
            }
            pnlContent.Controls.Clear();

            form.TopLevel = false; 
            form.FormBorderStyle = FormBorderStyle.None; 
            form.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(form); 
            form.Show();
        }
    }
}
