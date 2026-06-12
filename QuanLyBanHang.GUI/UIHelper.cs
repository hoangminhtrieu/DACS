using System;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyBanHang.GUI
{
    public static class UIHelper
    {
        // V3 Design Tokens
        public static readonly Color clrPrimary = Color.FromArgb(63, 81, 181); // Indigo
        public static readonly Color clrAccent = Color.FromArgb(16, 185, 129); // Emerald
        public static readonly Color clrDanger = Color.FromArgb(239, 68, 68);
        public static readonly Color clrWarning = Color.FromArgb(245, 158, 11);
        public static readonly Color clrBackground = Color.FromArgb(248, 250, 252);
        public static readonly Color clrBorder = Color.FromArgb(226, 232, 240);
        public static readonly Color clrTextBase = Color.FromArgb(15, 23, 42); 
        public static readonly Color clrTextMuted = Color.FromArgb(100, 116, 139);

        public static void ApplyModernStyle(this Form form)
        {
            form.BackColor = clrBackground;
            form.Font = new Font("Segoe UI", 10);
        }

        public static DataGridView CreateModernDGV()
        {
            var dgv = new DataGridView
            {
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                Font = new Font("Segoe UI", 10),
                GridColor = Color.FromArgb(241, 245, 249),
                EnableHeadersVisualStyles = false,
                RowTemplate = { Height = 40 },
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                ColumnHeadersHeight = 40
            };

            dgv.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(15, 23, 42),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Padding = new Padding(10),
                Alignment = DataGridViewContentAlignment.MiddleLeft
            };

            dgv.DefaultCellStyle = new DataGridViewCellStyle
            {
                SelectionBackColor = Color.FromArgb(238, 242, 255),
                SelectionForeColor = clrPrimary,
                Padding = new Padding(5),
                BackColor = Color.White,
                ForeColor = clrTextBase
            };

            dgv.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(248, 250, 252)
            };

            return dgv;
        }

        public static Button CreateActionButton(string text, Color backColor, EventHandler onClick)
        {
            var btn = new Button
            {
                Text = text,
                BackColor = backColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI Semibold", 10),
                Cursor = Cursors.Hand,
                Size = new Size(120, 38),
                ImageAlign = ContentAlignment.MiddleLeft,
                TextAlign = ContentAlignment.MiddleCenter
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += onClick;
            return btn;
        }

        public static Panel CreateHeader(string title, Control? searchBox = null)
        {
            var pnl = new Panel { Dock = DockStyle.Top, Height = 70, Padding = new Padding(20, 15, 20, 15) };
            
            var lbl = new Label
            {
                Text = title.ToUpper(),
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = clrTextBase,
                AutoSize = true,
                Location = new Point(20, 20)
            };
            pnl.Controls.Add(lbl);

            if (searchBox != null)
            {
                searchBox.Location = new Point(pnl.Width - searchBox.Width - 20, 20);
                searchBox.Anchor = AnchorStyles.Right | AnchorStyles.Top;
                pnl.Controls.Add(searchBox);
            }

            return pnl;
        }
    }
}
