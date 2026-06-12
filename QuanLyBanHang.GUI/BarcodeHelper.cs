using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Printing;

namespace QuanLyBanHang.GUI
{
    /// <summary>
    /// Tạo và in mã vạch Code128 bằng GDI+ thuần (không cần thư viện ngoài).
    /// </summary>
    public static class BarcodeHelper
    {
        // Code128B encoding table (characters 0-127 mapped to bar patterns)
        // Each pattern is 11 modules: sequence of bar/space widths
        private static readonly int[][] Code128Patterns = new int[][]
        {
            new[]{2,1,2,2,2,2}, new[]{2,2,2,1,2,2}, new[]{2,2,2,2,2,1}, new[]{1,2,1,2,2,3},
            new[]{1,2,1,3,2,2}, new[]{1,3,1,2,2,2}, new[]{1,2,2,2,1,3}, new[]{1,2,2,3,1,2},
            new[]{1,3,2,2,1,2}, new[]{2,2,1,2,1,3}, new[]{2,2,1,3,1,2}, new[]{2,3,1,2,1,2},
            new[]{1,1,2,2,3,2}, new[]{1,2,2,1,3,2}, new[]{1,2,2,2,3,1}, new[]{1,1,3,2,2,2},
            new[]{1,2,3,1,2,2}, new[]{1,2,3,2,2,1}, new[]{2,2,3,2,1,1}, new[]{2,2,1,1,3,2},
            new[]{2,2,1,2,3,1}, new[]{2,1,3,2,1,2}, new[]{2,2,3,1,1,2}, new[]{3,1,2,1,3,1},
            new[]{3,1,1,2,2,2}, new[]{3,2,1,1,2,2}, new[]{3,2,1,2,2,1}, new[]{3,1,2,2,1,2},
            new[]{3,2,2,1,1,2}, new[]{3,2,2,2,1,1}, new[]{2,1,2,1,2,3}, new[]{2,1,2,3,2,1},
            new[]{2,3,2,1,2,1}, new[]{1,1,1,3,2,3}, new[]{1,3,1,1,2,3}, new[]{1,3,1,3,2,1},
            new[]{1,1,2,3,1,3}, new[]{1,3,2,1,1,3}, new[]{1,3,2,3,1,1}, new[]{2,1,1,3,1,3},
            new[]{2,3,1,1,1,3}, new[]{2,3,1,3,1,1}, new[]{1,1,2,1,3,3}, new[]{1,1,2,3,3,1},
            new[]{1,3,2,1,3,1}, new[]{1,1,3,1,2,3}, new[]{1,1,3,3,2,1}, new[]{1,3,3,1,2,1},
            new[]{3,1,3,1,2,1}, new[]{2,1,1,3,3,1}, new[]{2,3,1,1,3,1}, new[]{2,1,3,1,1,3},
            new[]{2,1,3,3,1,1}, new[]{2,1,3,1,3,1}, new[]{3,1,1,1,2,3}, new[]{3,1,1,3,2,1},
            new[]{3,3,1,1,2,1}, new[]{3,1,2,1,1,3}, new[]{3,1,2,3,1,1}, new[]{3,3,2,1,1,1},
            new[]{3,1,4,1,1,1}, new[]{2,2,1,4,1,1}, new[]{4,3,1,1,1,1}, new[]{1,1,1,2,2,4},
            new[]{1,1,1,4,2,2}, new[]{1,2,1,1,2,4}, new[]{1,2,1,4,2,1}, new[]{1,4,1,1,2,2},
            new[]{1,4,1,2,2,1}, new[]{1,1,2,2,1,4}, new[]{1,1,2,4,1,2}, new[]{1,2,2,1,1,4},
            new[]{1,2,2,4,1,1}, new[]{1,4,2,1,1,2}, new[]{1,4,2,2,1,1}, new[]{2,4,1,2,1,1},
            new[]{2,2,1,1,1,4}, new[]{4,1,3,1,1,1}, new[]{2,4,1,1,1,2}, new[]{1,3,4,1,1,1},
            new[]{1,1,1,2,4,2}, new[]{1,2,1,1,4,2}, new[]{1,2,1,2,4,1}, new[]{1,1,4,2,1,2},
            new[]{1,2,4,1,1,2}, new[]{1,2,4,2,1,1}, new[]{4,1,1,2,1,2}, new[]{4,2,1,1,1,2},
            new[]{4,2,1,2,1,1}, new[]{2,1,2,1,4,1}, new[]{2,1,4,1,2,1}, new[]{4,1,2,1,2,1},
            new[]{1,1,1,1,4,3}, new[]{1,1,1,3,4,1}, new[]{1,3,1,1,4,1}, new[]{1,1,4,1,1,3},
            new[]{1,1,4,3,1,1}, new[]{4,1,1,1,1,3}, new[]{4,1,1,3,1,1}, new[]{1,1,3,1,4,1},
            new[]{1,1,4,1,3,1}, new[]{3,1,1,1,4,1}, new[]{4,1,1,1,3,1}, new[]{2,1,1,4,1,2},
            new[]{2,1,1,2,1,4}, new[]{2,1,1,2,3,2}
            // 103=StartB, 104=StartC, 105=StartA (not in this array, handled separately)
        };

        private static readonly int[] StartCodeB = { 2, 1, 1, 2, 1, 4 };   // Code 104 → Start Code B
        private static readonly int[] StopPattern = { 2, 3, 3, 1, 1, 1, 2 }; // Stop pattern (13 modules)

        /// <summary>
        /// Sinh mã vạch tự động từ MaSanPham (dạng số EAN-like).
        /// </summary>
        public static string GenerateBarcode(string maSanPham)
        {
            // Lấy phần số từ mã SP, pad thành 12 ký tự, thêm check digit
            string digits = new string(maSanPham.Where(char.IsDigit).ToArray());
            if (string.IsNullOrEmpty(digits)) digits = Math.Abs(maSanPham.GetHashCode()).ToString();
            digits = digits.PadLeft(12, '0');
            if (digits.Length > 12) digits = digits.Substring(0, 12);

            // Tính check digit (EAN-13 algorithm)
            int sum = 0;
            for (int i = 0; i < 12; i++)
                sum += (digits[i] - '0') * (i % 2 == 0 ? 1 : 3);
            int checkDigit = (10 - (sum % 10)) % 10;
            return digits + checkDigit;
        }

        /// <summary>
        /// Tạo ảnh mã vạch Code128B.
        /// </summary>
        public static Bitmap CreateBarcodeImage(string code, int width = 300, int height = 80)
        {
            if (string.IsNullOrEmpty(code)) code = "0000000000000";

            // Encode using Code128B
            var modules = new List<bool>(); // true = bar, false = space

            // Start Code B (value 104)
            AddPattern(modules, StartCodeB);

            int checksum = 104; // Start Code B value
            for (int i = 0; i < code.Length; i++)
            {
                int value = code[i] - 32; // Code128B: ASCII - 32
                if (value < 0 || value >= Code128Patterns.Length) value = 0;
                AddPattern(modules, Code128Patterns[value]);
                checksum += value * (i + 1);
            }

            // Checksum
            int checksumValue = checksum % 103;
            if (checksumValue < Code128Patterns.Length)
                AddPattern(modules, Code128Patterns[checksumValue]);

            // Stop
            AddPattern(modules, StopPattern);

            // Draw barcode
            var bmp = new Bitmap(width, height);
            using var g = Graphics.FromImage(bmp);
            g.Clear(Color.White);

            float moduleWidth = (float)(width - 20) / modules.Count; // 10px margin each side
            float x = 10;
            for (int i = 0; i < modules.Count; i++)
            {
                if (modules[i])
                    g.FillRectangle(Brushes.Black, x, 5, moduleWidth + 0.5f, height - 10);
                x += moduleWidth;
            }

            return bmp;
        }

        private static void AddPattern(List<bool> modules, int[] pattern)
        {
            bool isBar = true;
            foreach (int width in pattern)
            {
                for (int i = 0; i < width; i++)
                    modules.Add(isBar);
                isBar = !isBar;
            }
        }

        /// <summary>
        /// Tạo ảnh nhãn sản phẩm có mã vạch + thông tin.
        /// </summary>
        public static Bitmap CreateLabel(string barcode, string tenSP, decimal donGia, int labelWidth = 400, int labelHeight = 200)
        {
            var bmp = new Bitmap(labelWidth, labelHeight);
            using var g = Graphics.FromImage(bmp);
            g.Clear(Color.White);
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;

            // Tên SP
            var fontName = new Font("Segoe UI", 11, FontStyle.Bold);
            string displayName = tenSP.Length > 35 ? tenSP.Substring(0, 35) + "..." : tenSP;
            g.DrawString(displayName, fontName, Brushes.Black, 10, 8);

            // Giá
            var fontPrice = new Font("Segoe UI", 13, FontStyle.Bold);
            g.DrawString($"{donGia:N0} đ", fontPrice, Brushes.Black, 10, 32);

            // Barcode image
            using var barcodeImg = CreateBarcodeImage(barcode, labelWidth - 40, 90);
            g.DrawImage(barcodeImg, 20, 62);

            // Mã số bên dưới barcode
            var fontCode = new Font("Consolas", 10);
            var codeSize = g.MeasureString(barcode, fontCode);
            g.DrawString(barcode, fontCode, Brushes.Black, (labelWidth - codeSize.Width) / 2, 155);

            // Border
            g.DrawRectangle(new Pen(Color.LightGray, 1), 0, 0, labelWidth - 1, labelHeight - 1);

            return bmp;
        }

        /// <summary>
        /// Hiển thị Print Preview cho nhãn mã vạch.
        /// </summary>
        public static void PrintLabel(string barcode, string tenSP, decimal donGia)
        {
            var doc = new PrintDocument();
            doc.DefaultPageSettings.PaperSize = new PaperSize("Label", 400, 200);

            doc.PrintPage += (s, e) =>
            {
                using var label = CreateLabel(barcode, tenSP, donGia);
                e.Graphics!.DrawImage(label, 0, 0);
            };

            using var preview = new PrintPreviewDialog { Document = doc, Width = 600, Height = 400 };
            preview.ShowDialog();
        }

        /// <summary>
        /// In hàng loạt nhãn mã vạch (nhiều SP trên cùng 1 trang).
        /// </summary>
        public static void PrintMultipleLabels(List<(string barcode, string tenSP, decimal donGia)> items)
        {
            var doc = new PrintDocument();
            int currentIndex = 0;
            int labelsPerRow = 2;
            int labelsPerCol = 4;
            int labelW = 380, labelH = 180;
            int marginX = 10, marginY = 10;

            doc.PrintPage += (s, e) =>
            {
                int x = marginX, y = marginY;
                int col = 0;
                while (currentIndex < items.Count)
                {
                    var item = items[currentIndex];
                    using var label = CreateLabel(item.barcode, item.tenSP, item.donGia, labelW, labelH);
                    e.Graphics!.DrawImage(label, x, y);

                    col++;
                    if (col >= labelsPerRow) { col = 0; x = marginX; y += labelH + 5; }
                    else x += labelW + 5;

                    currentIndex++;

                    // Check if page is full
                    if (y + labelH > e.PageBounds.Height - marginY)
                    {
                        e.HasMorePages = currentIndex < items.Count;
                        return;
                    }
                }
                e.HasMorePages = false;
            };

            using var preview = new PrintPreviewDialog { Document = doc, Width = 800, Height = 600 };
            preview.ShowDialog();
        }
    }
}
