using QuanLyBanHang.DAL;
using QuanLyBanHang.Tests.Helpers;
using Microsoft.Data.SqlClient;
using Xunit;

namespace QuanLyBanHang.Tests.Security
{
    /// <summary>
    /// ===================================================================
    /// MODULE A — KIỂM THỬ BẢO MẬT (Security Testing)
    /// ===================================================================
    /// 
    /// User Story US-1.3: Là một ADMIN, tôi muốn MẬT KHẨU ĐƯỢC LƯU DẠNG HASH BCRYPT
    ///                     để ĐẢM BẢO AN TOÀN THÔNG TIN NGƯỜI DÙNG.
    /// 
    /// User Story US-1.4: Là một NHANVIEN, tôi muốn HỆ THỐNG NGĂN CHẶN TRUY CẬP TRÁI PHÉP
    ///                     để ĐẢM BẢO AN TOÀN HỆ THỐNG.
    /// ===================================================================
    /// </summary>
    public class BCryptSecurityTests : IDisposable
    {
        private readonly TestDatabaseHelper _dbHelper = new();
        private const string TEST_USERNAME = "TEST_SEC_USER";
        private const string TEST_PASSWORD = "MySecureP@ss123";

        #region SEC-01: Mật khẩu phải được hash, không lưu plaintext

        /// <summary>
        /// TC-SEC-01: Verify mật khẩu trong DB KHÔNG BAO GIỜ là plaintext.
        /// Acceptance Criteria: Password trong bảng TaiKhoan phải là chuỗi BCrypt hash.
        /// </summary>
        [Fact]
        public void SEC01_Password_MustBeHashedInDatabase_NotPlaintext()
        {
            if (!TestDatabaseHelper.IsDatabaseAvailable()) return;

            // Arrange: Tạo tài khoản với mật khẩu plaintext
            _dbHelper.CreateTestTaiKhoan(TEST_USERNAME, TEST_PASSWORD, "Test Security User");

            // Act: Đọc password hash từ DB
            string? storedPassword = TestDatabaseHelper.GetPasswordHash(TEST_USERNAME);

            // Assert: Password trong DB KHÔNG được trùng với plaintext
            Assert.NotNull(storedPassword);
            Assert.NotEqual(TEST_PASSWORD, storedPassword);
        }

        #endregion

        #region SEC-02: Hash phải đúng format BCrypt

        /// <summary>
        /// TC-SEC-02: Verify chuỗi hash tuân theo format BCrypt chuẩn ($2b$xx$ hoặc $2a$xx$).
        /// BCrypt hash luôn bắt đầu bằng $2b$ hoặc $2a$ và có độ dài 60 ký tự.
        /// </summary>
        [Fact]
        public void SEC02_PasswordHash_MustFollowBCryptFormat()
        {
            if (!TestDatabaseHelper.IsDatabaseAvailable()) return;

            _dbHelper.CreateTestTaiKhoan(TEST_USERNAME, TEST_PASSWORD, "Test BCrypt Format");

            string? storedHash = TestDatabaseHelper.GetPasswordHash(TEST_USERNAME);

            Assert.NotNull(storedHash);
            // BCrypt hash: $2a$, $2b$ hoặc $2y$ + 2 digit cost + $ + 53 chars
            Assert.Matches(@"^\$2[aby]\$\d{2}\$.{53}$", storedHash);
            Assert.Equal(60, storedHash.Length);
        }

        #endregion

        #region SEC-03: BCrypt.Verify phải xác thực đúng password

        /// <summary>
        /// TC-SEC-03: Verify BCrypt.Verify() có thể xác thực đúng mật khẩu gốc.
        /// </summary>
        [Fact]
        public void SEC03_BCryptVerify_CorrectPassword_ReturnsTrue()
        {
            if (!TestDatabaseHelper.IsDatabaseAvailable()) return;

            _dbHelper.CreateTestTaiKhoan(TEST_USERNAME, TEST_PASSWORD, "Test Verify");

            string? storedHash = TestDatabaseHelper.GetPasswordHash(TEST_USERNAME);

            Assert.NotNull(storedHash);
            Assert.True(BCrypt.Net.BCrypt.Verify(TEST_PASSWORD, storedHash));
        }

        /// <summary>
        /// TC-SEC-04: Verify BCrypt.Verify() phải TỪ CHỐI mật khẩu sai.
        /// </summary>
        [Fact]
        public void SEC04_BCryptVerify_WrongPassword_ReturnsFalse()
        {
            if (!TestDatabaseHelper.IsDatabaseAvailable()) return;

            _dbHelper.CreateTestTaiKhoan(TEST_USERNAME, TEST_PASSWORD, "Test Wrong Pass");

            string? storedHash = TestDatabaseHelper.GetPasswordHash(TEST_USERNAME);

            Assert.NotNull(storedHash);
            Assert.False(BCrypt.Net.BCrypt.Verify("WrongPassword!!", storedHash));
        }

        #endregion

        #region SEC-05: Mỗi lần hash phải tạo ra chuỗi khác nhau (salt unique)

        /// <summary>
        /// TC-SEC-05: Verify cùng 1 password, 2 lần hash phải cho ra 2 chuỗi khác nhau.
        /// Điều này đảm bảo BCrypt sử dụng salt ngẫu nhiên.
        /// </summary>
        [Fact]
        public void SEC05_SamePassword_ProducesDifferentHashes()
        {
            string hash1 = BCrypt.Net.BCrypt.HashPassword(TEST_PASSWORD);
            string hash2 = BCrypt.Net.BCrypt.HashPassword(TEST_PASSWORD);

            // Hai hash PHẢI khác nhau (do salt random)
            Assert.NotEqual(hash1, hash2);

            // Nhưng cả hai đều phải verify đúng password gốc
            Assert.True(BCrypt.Net.BCrypt.Verify(TEST_PASSWORD, hash1));
            Assert.True(BCrypt.Net.BCrypt.Verify(TEST_PASSWORD, hash2));
        }

        #endregion

        #region SEC-06: SQL Injection resistance

        /// <summary>
        /// TC-SEC-06: Verify hệ thống chống SQL Injection.
        /// DAL sử dụng parameterized queries nên SQL Injection không thể xảy ra.
        /// </summary>
        [Fact]
        public void SEC06_SqlInjection_InUsername_DoesNotBreak()
        {
            if (!TestDatabaseHelper.IsDatabaseAvailable()) return;

            var dal = new TaiKhoanDAL();

            // Thử inject SQL qua username
            string maliciousUsername = "admin'; DROP TABLE TaiKhoan; --";
            var result = dal.GetByUsername(maliciousUsername);

            // Kết quả phải rỗng, không gây crash hay xóa bảng
            Assert.NotNull(result);
            Assert.Equal(0, result.Rows.Count);

            // Verify bảng TaiKhoan vẫn tồn tại
            var allUsers = dal.GetAll();
            Assert.True(allUsers.Rows.Count >= 0);
        }

        /// <summary>
        /// TC-SEC-07: Verify SQL Injection qua Search không hoạt động.
        /// </summary>
        [Fact]
        public void SEC07_SqlInjection_InSearch_DoesNotBreak()
        {
            if (!TestDatabaseHelper.IsDatabaseAvailable()) return;

            var dal = new SanPhamDAL();

            // Thử inject qua Search
            string maliciousKeyword = "'; DROP TABLE SanPham; --";
            var result = dal.Search(maliciousKeyword);

            // Phải trả về kết quả bình thường (rỗng hoặc có data)
            Assert.NotNull(result);

            // Verify bảng vẫn tồn tại
            var allProducts = dal.GetAll();
            Assert.True(allProducts.Rows.Count >= 0);
        }

        #endregion

        #region SEC-08: Tài khoản bị khóa

        /// <summary>
        /// TC-SEC-08: Verify tài khoản bị khóa (Locked) có trạng thái đúng trong DB.
        /// User Story US-1.2: Là một ADMIN, tôi muốn KHÓA TÀI KHOẢN
        ///                     để NGĂN TRUY CẬP TRÁI PHÉP.
        /// </summary>
        [Fact]
        public void SEC08_LockedAccount_HasCorrectStatusInDB()
        {
            if (!TestDatabaseHelper.IsDatabaseAvailable()) return;

            _dbHelper.CreateTestTaiKhoan(TEST_USERNAME, TEST_PASSWORD, "Test Lock", trangThai: "Active");

            // Act: Khóa tài khoản
            var bll = new QuanLyBanHang.BLL.TaiKhoanBLL();
            bll.KhoaTaiKhoan(TEST_USERNAME);

            // Assert: Verify trạng thái trong DB
            string query = "SELECT TrangThai FROM TaiKhoan WHERE Username = @Username";
            var dt = TestDatabaseHelper.ExecuteQuery(query, new[] { new SqlParameter("@Username", TEST_USERNAME) });

            Assert.Equal(1, dt.Rows.Count);
            Assert.Equal("Locked", dt.Rows[0]["TrangThai"].ToString());
        }

        /// <summary>
        /// TC-SEC-09: Verify mở khóa tài khoản hoạt động đúng.
        /// </summary>
        [Fact]
        public void SEC09_UnlockAccount_RestoresActiveStatus()
        {
            if (!TestDatabaseHelper.IsDatabaseAvailable()) return;

            _dbHelper.CreateTestTaiKhoan(TEST_USERNAME, TEST_PASSWORD, "Test Unlock", trangThai: "Locked");

            // Act: Mở khóa
            var bll = new QuanLyBanHang.BLL.TaiKhoanBLL();
            bll.MoKhoaTaiKhoan(TEST_USERNAME);

            // Assert
            string query = "SELECT TrangThai FROM TaiKhoan WHERE Username = @Username";
            var dt = TestDatabaseHelper.ExecuteQuery(query, new[] { new SqlParameter("@Username", TEST_USERNAME) });

            Assert.Equal("Active", dt.Rows[0]["TrangThai"].ToString());
        }

        #endregion

        #region SEC-10: Phân quyền Admin / NhanVien

        /// <summary>
        /// TC-SEC-10: Verify tài khoản Admin có VaiTro = 'Admin' trong DB.
        /// </summary>
        [Fact]
        public void SEC10_AdminAccount_HasCorrectRole()
        {
            if (!TestDatabaseHelper.IsDatabaseAvailable()) return;

            _dbHelper.CreateTestTaiKhoan(TEST_USERNAME, TEST_PASSWORD, "Test Admin", vaiTro: "Admin");

            string query = "SELECT VaiTro FROM TaiKhoan WHERE Username = @Username";
            var dt = TestDatabaseHelper.ExecuteQuery(query, new[] { new SqlParameter("@Username", TEST_USERNAME) });

            Assert.Equal("Admin", dt.Rows[0]["VaiTro"].ToString());
        }

        /// <summary>
        /// TC-SEC-11: Verify tài khoản NhanVien có VaiTro đúng.
        /// </summary>
        [Fact]
        public void SEC11_EmployeeAccount_HasCorrectRole()
        {
            if (!TestDatabaseHelper.IsDatabaseAvailable()) return;

            _dbHelper.CreateTestTaiKhoan(TEST_USERNAME, TEST_PASSWORD, "Test NhanVien", vaiTro: "NhanVien");

            string query = "SELECT VaiTro FROM TaiKhoan WHERE Username = @Username";
            var dt = TestDatabaseHelper.ExecuteQuery(query, new[] { new SqlParameter("@Username", TEST_USERNAME) });

            Assert.Equal("NhanVien", dt.Rows[0]["VaiTro"].ToString());
        }

        #endregion

        public void Dispose() => _dbHelper.Dispose();
    }
}
