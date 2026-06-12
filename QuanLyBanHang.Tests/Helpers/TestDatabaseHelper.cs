using QuanLyBanHang.DAL;
using Microsoft.Data.SqlClient;
using System.Data;

namespace QuanLyBanHang.Tests.Helpers
{
    /// <summary>
    /// Helper class để thiết lập và dọn dẹp dữ liệu test trên DB thật.
    /// Sử dụng prefix "TEST_" cho mọi mã test data để tránh xung đột.
    /// </summary>
    public class TestDatabaseHelper : IDisposable
    {
        private readonly List<Action> _cleanupActions = new();
        private bool _disposed;

        /// <summary>
        /// Kiểm tra kết nối DB có sẵn sàng không.
        /// Nếu không có DB → skip integration tests thay vì fail.
        /// </summary>
        public static bool IsDatabaseAvailable()
        {
            try
            {
                return DatabaseHelper.TestConnection();
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Tạo tài khoản test. Tự động cleanup khi dispose.
        /// </summary>
        public void CreateTestTaiKhoan(string username, string plainPassword, string hoTen,
            string vaiTro = "NhanVien", string trangThai = "Active")
        {
            // Idempotent: xóa nếu đã tồn tại từ lần chạy trước
            DeleteTaiKhoan(username);

            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(plainPassword);
            string query = @"INSERT INTO TaiKhoan (Username, Password, HoTen, VaiTro, TrangThai)
                             VALUES (@Username, @Password, @HoTen, @VaiTro, @TrangThai)";
            SqlParameter[] parameters =
            {
                new SqlParameter("@Username", username),
                new SqlParameter("@Password", hashedPassword),
                new SqlParameter("@HoTen", hoTen),
                new SqlParameter("@VaiTro", vaiTro),
                new SqlParameter("@TrangThai", trangThai)
            };
            DatabaseHelper.ExecuteNonQuery(query, parameters);
            _cleanupActions.Add(() => DeleteTaiKhoan(username));
        }

        /// <summary>
        /// Tạo sản phẩm test.
        /// </summary>
        public void CreateTestSanPham(string maSP, string tenSP, decimal donGia,
            int tonKho = 100, int mucTonMin = 10, string? maVach = null)
        {
            // Đảm bảo DanhMuc DM00 tồn tại (được tạo bởi InitUpdate_V3_1)
            EnsureDanhMucExists();
            // Idempotent: xóa nếu đã tồn tại
            DeleteSanPhamSafe(maSP);

            string query = @"INSERT INTO SanPham (MaSanPham, TenSanPham, DonGia, TonKhoBanDau, MucTonToiThieu, MaVach, MaDanhMuc)
                             VALUES (@MaSanPham, @TenSanPham, @DonGia, @TonKhoBanDau, @MucTonToiThieu, @MaVach, 'DM00')";
            SqlParameter[] parameters =
            {
                new SqlParameter("@MaSanPham", maSP),
                new SqlParameter("@TenSanPham", tenSP),
                new SqlParameter("@DonGia", donGia),
                new SqlParameter("@TonKhoBanDau", tonKho),
                new SqlParameter("@MucTonToiThieu", mucTonMin),
                new SqlParameter("@MaVach", (object?)maVach ?? DBNull.Value)
            };
            DatabaseHelper.ExecuteNonQuery(query, parameters);
            _cleanupActions.Add(() => DeleteSanPhamSafe(maSP));
        }

        /// <summary>
        /// Tạo khách hàng test.
        /// </summary>
        public void CreateTestKhachHang(string maKH, string tenKH, string? sdt = null)
        {
            // Idempotent: xóa nếu đã tồn tại
            DeleteKhachHangSafe(maKH);

            string query = @"INSERT INTO KhachHang (MaKhachHang, TenKhachHang, SoDienThoai)
                             VALUES (@MaKH, @TenKH, @SDT)";
            SqlParameter[] parameters =
            {
                new SqlParameter("@MaKH", maKH),
                new SqlParameter("@TenKH", tenKH),
                new SqlParameter("@SDT", (object?)sdt ?? DBNull.Value)
            };
            DatabaseHelper.ExecuteNonQuery(query, parameters);
            _cleanupActions.Add(() => DeleteKhachHangSafe(maKH));
        }

        /// <summary>
        /// Tạo nhà cung cấp test.
        /// </summary>
        public void CreateTestNhaCungCap(string maNCC, string tenNCC)
        {
            // Idempotent: xóa nếu đã tồn tại
            DeleteNhaCungCapSafe(maNCC);

            string query = @"INSERT INTO NhaCungCap (MaNhaCungCap, TenNhaCungCap)
                             VALUES (@MaNCC, @TenNCC)";
            SqlParameter[] parameters =
            {
                new SqlParameter("@MaNCC", maNCC),
                new SqlParameter("@TenNCC", tenNCC)
            };
            DatabaseHelper.ExecuteNonQuery(query, parameters);
            _cleanupActions.Add(() => DeleteNhaCungCapSafe(maNCC));
        }

        /// <summary>
        /// Tạo kho test.
        /// </summary>
        public void CreateTestKho(string maKho, string tenKho)
        {
            string query = @"IF NOT EXISTS (SELECT 1 FROM Kho WHERE MaKho = @MaKho)
                             INSERT INTO Kho (MaKho, TenKho) VALUES (@MaKho, @TenKho)";
            SqlParameter[] parameters =
            {
                new SqlParameter("@MaKho", maKho),
                new SqlParameter("@TenKho", tenKho)
            };
            DatabaseHelper.ExecuteNonQuery(query, parameters);
            _cleanupActions.Add(() => DeleteKhoSafe(maKho));
        }

        /// <summary>
        /// Tạo mã giảm giá test.
        /// </summary>
        public void CreateTestMaGiamGia(string maGiam, string loaiGiam, decimal giaTri,
            DateTime? ngayHetHan = null, string trangThai = "Active")
        {
            // Idempotent: xóa nếu đã tồn tại
            DeleteMaGiamGia(maGiam);

            string query = @"INSERT INTO MaGiamGia (MaGiam, TenMa, LoaiGiam, GiaTri, NgayBatDau, NgayHetHan, TrangThai)
                             VALUES (@MaGiam, @TenMa, @LoaiGiam, @GiaTri, GETDATE(), @NgayHetHan, @TrangThai)";
            SqlParameter[] parameters =
            {
                new SqlParameter("@MaGiam", maGiam),
                new SqlParameter("@TenMa", $"Test {maGiam}"),
                new SqlParameter("@LoaiGiam", loaiGiam),
                new SqlParameter("@GiaTri", giaTri),
                new SqlParameter("@NgayHetHan", ngayHetHan ?? DateTime.Now.AddYears(1)),
                new SqlParameter("@TrangThai", trangThai)
            };
            DatabaseHelper.ExecuteNonQuery(query, parameters);
            _cleanupActions.Add(() => DeleteMaGiamGia(maGiam));
        }

        /// <summary>
        /// Thực thi truy vấn SQL trực tiếp (dùng cho verify data).
        /// </summary>
        public static DataTable ExecuteQuery(string query, SqlParameter[]? parameters = null)
            => DatabaseHelper.ExecuteQuery(query, parameters);

        public static int ExecuteNonQuery(string query, SqlParameter[]? parameters = null)
            => DatabaseHelper.ExecuteNonQuery(query, parameters);

        /// <summary>
        /// Đọc giá trị hash password từ bảng TaiKhoan.
        /// </summary>
        public static string? GetPasswordHash(string username)
        {
            string query = "SELECT Password FROM TaiKhoan WHERE Username = @Username";
            SqlParameter[] parameters = { new SqlParameter("@Username", username) };
            DataTable dt = DatabaseHelper.ExecuteQuery(query, parameters);
            return dt.Rows.Count > 0 ? dt.Rows[0]["Password"].ToString() : null;
        }


        /// <summary>
        /// Đảm bảo bảng DanhMuc và record DM00 tồn tại.
        /// DanhMuc được tạo bởi InitUpdate_V3_1 trong runtime.
        /// </summary>
        private static void EnsureDanhMucExists()
        {
            try
            {
                DatabaseHelper.InitUpdate_V3_1();
                
                // InitUpdate_V3_1 chỉ insert DM00 khi TẠO bảng. 
                // Nếu bảng đã có nhưng mất DM00 thì phải tự insert.
                string query = @"
                    IF NOT EXISTS (SELECT 1 FROM DanhMuc WHERE MaDanhMuc = 'DM00')
                    BEGIN
                        INSERT INTO DanhMuc (MaDanhMuc, TenDanhMuc) VALUES ('DM00', N'Chưa phân loại');
                    END";
                DatabaseHelper.ExecuteNonQuery(query);
            }
            catch { /* Bảng đã tồn tại */ }
        }

        #region Cleanup Helpers

        private static void DeleteTaiKhoan(string username)
        {
            try
            {
                string query = "DELETE FROM TaiKhoan WHERE Username = @Username";
                SqlParameter[] parameters = { new SqlParameter("@Username", username) };
                DatabaseHelper.ExecuteNonQuery(query, parameters);
            }
            catch { /* Ignore cleanup errors */ }
        }

        private static void DeleteSanPhamSafe(string maSP)
        {
            try
            {
                // Xóa theo thứ tự FK: ChiTietTraHang → ChiTietHoaDonXuat → ChiTietHoaDonNhap → SanPham
                var p = new SqlParameter("@MaSP", maSP);
                DatabaseHelper.ExecuteNonQuery("DELETE FROM ChiTietTraHang WHERE MaSanPham = @MaSP", new[] { new SqlParameter("@MaSP", maSP) });
                DatabaseHelper.ExecuteNonQuery("DELETE FROM ChiTietHoaDonXuat WHERE MaSanPham = @MaSP", new[] { new SqlParameter("@MaSP", maSP) });
                DatabaseHelper.ExecuteNonQuery("DELETE FROM ChiTietHoaDonNhap WHERE MaSanPham = @MaSP", new[] { new SqlParameter("@MaSP", maSP) });
                DatabaseHelper.ExecuteNonQuery("DELETE FROM SanPham WHERE MaSanPham = @MaSP", new[] { new SqlParameter("@MaSP", maSP) });
            }
            catch { }
        }

        private static void DeleteKhachHangSafe(string maKH)
        {
            try
            {
                // Xóa TraHang trước (TraHang → HoaDonXuat → KhachHang)
                DatabaseHelper.ExecuteNonQuery(@"
                    DELETE FROM ChiTietTraHang WHERE MaTraHang IN (SELECT MaTraHang FROM TraHang WHERE SoPhieuXuat IN (SELECT SoPhieuXuat FROM HoaDonXuat WHERE MaKhachHang = @MaKH));
                    DELETE FROM TraHang WHERE SoPhieuXuat IN (SELECT SoPhieuXuat FROM HoaDonXuat WHERE MaKhachHang = @MaKH);
                    DELETE FROM ChiTietHoaDonXuat WHERE SoPhieuXuat IN (SELECT SoPhieuXuat FROM HoaDonXuat WHERE MaKhachHang = @MaKH);
                    DELETE FROM HoaDonXuat WHERE MaKhachHang = @MaKH;
                    DELETE FROM KhachHang WHERE MaKhachHang = @MaKH;
                ", new[] { new SqlParameter("@MaKH", maKH) });
            }
            catch { }
        }

        private static void DeleteNhaCungCapSafe(string maNCC)
        {
            try
            {
                DatabaseHelper.ExecuteNonQuery(@"
                    DELETE FROM ChiTietHoaDonNhap WHERE SoPhieuNhap IN (SELECT SoPhieuNhap FROM HoaDonNhap WHERE MaNhaCungCap = @MaNCC);
                    DELETE FROM HoaDonNhap WHERE MaNhaCungCap = @MaNCC;
                    DELETE FROM NhaCungCap WHERE MaNhaCungCap = @MaNCC;
                ", new[] { new SqlParameter("@MaNCC", maNCC) });
            }
            catch { }
        }

        private static void DeleteKhoSafe(string maKho)
        {
            try
            {
                // Chỉ xóa kho test, không xóa KHO01, KHO02 mặc định
                if (!maKho.StartsWith("TEST_")) return;
                DatabaseHelper.ExecuteNonQuery("DELETE FROM Kho WHERE MaKho = @MaKho", new[] { new SqlParameter("@MaKho", maKho) });
            }
            catch { }
        }

        private static void DeleteMaGiamGia(string maGiam)
        {
            try
            {
                DatabaseHelper.ExecuteNonQuery("DELETE FROM MaGiamGia WHERE MaGiam = @MaGiam", new[] { new SqlParameter("@MaGiam", maGiam) });
            }
            catch { }
        }

        /// <summary>
        /// Xóa toàn bộ hóa đơn xuất test và dữ liệu liên quan.
        /// </summary>
        public static void DeleteHoaDonXuatSafe(string soPhieu)
        {
            try
            {
                DatabaseHelper.ExecuteNonQuery(@"
                    DELETE FROM ChiTietTraHang WHERE MaTraHang IN (SELECT MaTraHang FROM TraHang WHERE SoPhieuXuat = @SP);
                    DELETE FROM TraHang WHERE SoPhieuXuat = @SP;
                    DELETE FROM ChiTietHoaDonXuat WHERE SoPhieuXuat = @SP;
                    DELETE FROM HoaDonXuat WHERE SoPhieuXuat = @SP;
                ", new[] { new SqlParameter("@SP", soPhieu) });
            }
            catch { }
        }

        /// <summary>
        /// Xóa toàn bộ hóa đơn nhập test và dữ liệu liên quan.
        /// </summary>
        public static void DeleteHoaDonNhapSafe(string soPhieu)
        {
            try
            {
                DatabaseHelper.ExecuteNonQuery("DELETE FROM ChiTietHoaDonNhap WHERE SoPhieuNhap = @SP", new[] { new SqlParameter("@SP", soPhieu) });
                DatabaseHelper.ExecuteNonQuery("DELETE FROM HoaDonNhap WHERE SoPhieuNhap = @SP", new[] { new SqlParameter("@SP", soPhieu) });
            }
            catch { }
        }

        #endregion

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;

            // Chạy cleanup theo thứ tự ngược (LIFO) để tránh FK violation
            for (int i = _cleanupActions.Count - 1; i >= 0; i--)
            {
                try { _cleanupActions[i](); } catch { }
            }
            _cleanupActions.Clear();
        }
    }
}
