using QuanLyBanHang.BLL;
using QuanLyBanHang.DTO;
using System.Data;

namespace QuanLyBanHang.GUI
{
    public class frmKho : Form
    {
        private ListBox lstKho = null!;
        private DataGridView dgvSanPham = null!;
        private Label lblKhoTitle = null!;
        private KhoBLL bll = new KhoBLL();
        private SplitContainer split = null!;

        public frmKho()
        {
            InitializeComponent();
            LoadKho();
            this.Load += (s, e) =>
            {
                split.Panel1MinSize = 200;
                split.Panel2MinSize = 400;
                split.SplitterDistance = 260;
            };
        }

        private void InitializeComponent()
        {
            this.ApplyModernStyle();
            this.Text = "🏢 QUẢN LÝ KHO HÀNG";
            this.Size = new Size(1100, 700);
            this.StartPosition = FormStartPosition.CenterParent;

            // ===== HEADER =====
            var pnlHeader = UIHelper.CreateHeader("Quản lý Kho hàng");

            // ===== ACTION BAR =====
            var pnlActions = new FlowLayoutPanel
            {
                Dock = DockStyle.Top, Height = 50,
                Padding = new Padding(20, 5, 20, 5), BackColor = Color.White
            };
            pnlActions.Controls.Add(UIHelper.CreateActionButton("➕ Thêm kho", UIHelper.clrPrimary, BtnThem_Click));
            pnlActions.Controls.Add(UIHelper.CreateActionButton("✏️ Sửa kho", UIHelper.clrAccent, BtnSua_Click));
            pnlActions.Controls.Add(UIHelper.CreateActionButton("🗑️ Xóa kho", UIHelper.clrDanger, BtnXoa_Click));
            pnlActions.Controls.Add(UIHelper.CreateActionButton("🔄 Làm mới", Color.Gray, (s, e) => LoadKho()));

            // ===== MAIN SPLIT LAYOUT =====
            split = new SplitContainer
            {
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyle.None,
                BackColor = UIHelper.clrBackground
            };

            // ---- LEFT: Danh sách Kho ----
            var pnlLeft = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(0) };

            var lblKhoHeader = new Label
            {
                Text = "  📦 DANH SÁCH KHO",
                Dock = DockStyle.Top,
                Height = 42,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                BackColor = Color.FromArgb(15, 23, 42),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleLeft
            };

            lstKho = new ListBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 12),
                BorderStyle = BorderStyle.None,
                ItemHeight = 42,
                BackColor = Color.White,
                ForeColor = UIHelper.clrTextBase,
                DrawMode = DrawMode.OwnerDrawFixed
            };
            lstKho.DrawItem += LstKho_DrawItem;
            lstKho.SelectedIndexChanged += LstKho_SelectedIndexChanged;

            pnlLeft.Controls.Add(lstKho);
            pnlLeft.Controls.Add(lblKhoHeader);
            split.Panel1.Controls.Add(pnlLeft);

            // ---- RIGHT: Sản phẩm trong kho ----
            var pnlRight = new Panel { Dock = DockStyle.Fill, BackColor = UIHelper.clrBackground, Padding = new Padding(0) };

            lblKhoTitle = new Label
            {
                Text = "  👈 Chọn một kho để xem sản phẩm",
                Dock = DockStyle.Top,
                Height = 42,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                BackColor = UIHelper.clrPrimary,
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleLeft
            };

            dgvSanPham = UIHelper.CreateModernDGV();
            dgvSanPham.Dock = DockStyle.Fill;
            dgvSanPham.AutoGenerateColumns = false;
            dgvSanPham.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "MaSanPham", HeaderText = "Mã SP", Width = 90 });
            dgvSanPham.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TenSanPham", HeaderText = "Tên Sản Phẩm", FillWeight = 200 });
            dgvSanPham.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "DonViTinh", HeaderText = "ĐVT", Width = 70 });
            dgvSanPham.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "DonGia", HeaderText = "Đơn Giá", Width = 120,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight }
            });
            dgvSanPham.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "TonKho", HeaderText = "Tồn Kho", Width = 100,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });

            pnlRight.Controls.Add(dgvSanPham);
            pnlRight.Controls.Add(lblKhoTitle);
            split.Panel2.Controls.Add(pnlRight);

            // ===== ASSEMBLE =====
            this.Controls.Add(split);
            this.Controls.Add(pnlActions);
            this.Controls.Add(pnlHeader);
        }

        // Custom draw để làm nổi bật item kho được chọn
        private void LstKho_DrawItem(object? sender, DrawItemEventArgs e)
        {
            if (e.Index < 0 || lstKho.Items[e.Index] is not DataRowView drv) return;

            bool selected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
            Color bg = selected ? UIHelper.clrPrimary : Color.White;
            Color fg = selected ? Color.White : UIHelper.clrTextBase;

            e.Graphics.FillRectangle(new SolidBrush(bg), e.Bounds);

            string ma = drv["MaKho"]?.ToString() ?? "";
            string ten = drv["TenKho"]?.ToString() ?? "";
            string text = $"  🏢 {ten}  ({ma})";

            e.Graphics.DrawString(text, new Font("Segoe UI", 11, selected ? FontStyle.Bold : FontStyle.Regular),
                new SolidBrush(fg), e.Bounds.X, e.Bounds.Y + 10);

            // Divider line
            if (!selected)
                e.Graphics.DrawLine(new Pen(UIHelper.clrBorder), e.Bounds.Left, e.Bounds.Bottom - 1, e.Bounds.Right, e.Bounds.Bottom - 1);
        }

        private void LstKho_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (lstKho.SelectedItem is not DataRowView drv) return;
            string maKho = drv["MaKho"]?.ToString() ?? "";
            string tenKho = drv["TenKho"]?.ToString() ?? "";

            lblKhoTitle.Text = $"  📦 Sản phẩm trong kho: {tenKho} ({maKho})";
            try
            {
                dgvSanPham.DataSource = bll.GetSanPhamTheoKho(maKho);
                if (dgvSanPham.Rows.Count == 0)
                    lblKhoTitle.Text = $"  ⚠️ Kho {tenKho} chưa có sản phẩm nào được nhập";
            }
            catch (Exception ex) { MessageBox.Show("Lỗi tải sản phẩm: " + ex.Message); }
        }

        private void LoadKho()
        {
            try
            {
                var dt = bll.GetAll();
                lstKho.DataSource = dt;
                lstKho.DisplayMember = "TenKho";
                lstKho.ValueMember = "MaKho";

                // Clear product grid nếu danh sách kho được làm mới
                dgvSanPham.DataSource = null;
                lblKhoTitle.Text = "  👈 Chọn một kho để xem sản phẩm";
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        private string GetSelectedMaKho()
        {
            if (lstKho.SelectedItem is DataRowView drv)
                return drv["MaKho"]?.ToString() ?? "";
            return "";
        }

        private void BtnThem_Click(object? sender, EventArgs e)
        {
            using var frm = new frmKhoDialog();
            if (frm.ShowDialog() == DialogResult.OK) LoadKho();
        }

        private void BtnSua_Click(object? sender, EventArgs e)
        {
            if (lstKho.SelectedItem is not DataRowView drv) { MessageBox.Show("Vui lòng chọn một kho."); return; }
            var kho = new KhoDTO
            {
                MaKho = drv["MaKho"]?.ToString() ?? "",
                TenKho = drv["TenKho"]?.ToString() ?? ""
            };
            using var frm = new frmKhoDialog(kho);
            if (frm.ShowDialog() == DialogResult.OK) LoadKho();
        }

        private void BtnXoa_Click(object? sender, EventArgs e)
        {
            string ma = GetSelectedMaKho();
            if (string.IsNullOrEmpty(ma)) { MessageBox.Show("Vui lòng chọn một kho."); return; }
            if (MessageBox.Show($"Xóa kho '{ma}'?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try { bll.Delete(ma); LoadKho(); }
                catch (Exception ex) { MessageBox.Show(ex.Message); }
            }
        }
    }

    public class frmKhoDialog : Form
    {
        private TextBox txtMa = null!, txtTen = null!;
        private bool _isEdit; private KhoDTO? _existing; private KhoBLL bll = new KhoBLL();

        public frmKhoDialog(KhoDTO? existing = null) { _existing = existing; _isEdit = existing != null; InitializeComponent(); if (_isEdit) FillData(); }

        private void InitializeComponent()
        {
            this.ApplyModernStyle();
            this.Text = _isEdit ? "SỬA KHO" : "THÊM KHO MỚI";
            this.Size = new Size(450, 220); this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog; this.MaximizeBox = false; this.MinimizeBox = false;

            var pnlMain = new Panel { Dock = DockStyle.Fill, Padding = new Padding(30) };
            int y = 0;
            pnlMain.Controls.Add(new Label { Text = "Mã kho:", Location = new Point(0, y + 3), AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = UIHelper.clrTextBase });
            txtMa = new TextBox { Location = new Point(130, y), Size = new Size(260, 30), Font = new Font("Segoe UI", 11), BorderStyle = BorderStyle.FixedSingle };
            if (_isEdit) txtMa.ReadOnly = true;
            pnlMain.Controls.Add(txtMa); y += 45;

            pnlMain.Controls.Add(new Label { Text = "Tên kho:", Location = new Point(0, y + 3), AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = UIHelper.clrTextBase });
            txtTen = new TextBox { Location = new Point(130, y), Size = new Size(260, 30), Font = new Font("Segoe UI", 11), BorderStyle = BorderStyle.FixedSingle };
            pnlMain.Controls.Add(txtTen); y += 50;

            var btnOK = UIHelper.CreateActionButton("Xác nhận", UIHelper.clrPrimary, (s, e) => {
                try {
                    var kho = new KhoDTO { MaKho = txtMa.Text.Trim(), TenKho = txtTen.Text.Trim() };
                    if (_isEdit) bll.Update(kho); else bll.Insert(kho);
                    this.DialogResult = DialogResult.OK; this.Close();
                } catch (Exception ex) { MessageBox.Show(ex.Message); }
            });
            btnOK.Location = new Point(130, y);
            var btnCancel = UIHelper.CreateActionButton("Hủy", Color.Gray, (s, e) => this.Close());
            btnCancel.Location = new Point(270, y);

            pnlMain.Controls.AddRange(new Control[] { btnOK, btnCancel });
            this.Controls.Add(pnlMain);
        }

        private void FillData() { if (_existing != null) { txtMa.Text = _existing.MaKho; txtTen.Text = _existing.TenKho; } }
    }
}
