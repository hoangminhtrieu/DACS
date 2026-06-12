using QuanLyBanHang.BLL;
using QuanLyBanHang.DAL;
using QuanLyBanHang.DTO;
using QuanLyBanHang.Tests.Helpers;
using Microsoft.Data.SqlClient;
using Xunit;

namespace QuanLyBanHang.Tests.Integration
{
    /// <summary>
    /// ===================================================================
    /// MODULE A — KIỂM THỬ TÍCH HỢP: TÀI KHOẢN
    /// ===================================================================
    /// 
    /// User Story US-1.1: Là một NGƯỜI DÙNG, tôi muốn ĐĂNG NHẬP BẰNG USERNAME/PASSWORD
    ///                     để TRUY CẬP HỆ THỐNG.
    /// 
    /// User Story US-1.2: Là một ADMIN, tôi muốn KHÓA/MỞ KHÓA TÀI KHOẢN
    ///                     để QUẢN LÝ TRUY CẬP.
    /// ===================================================================
    /// </summary>
    public class TaiKhoanIntegrationTests : IDisposable
    {
        private readonly TestDatabaseHelper _dbHelper = new();
        private readonly TaiKhoanBLL _bll = new();
        private const string TEST_USER = "TEST_INT_TK";
        private const string TEST_PASS = "TestP@ssw0rd!";

        #region INT-TK-01: Đăng nhập thành công với thông tin hợp lệ

        /// <summary>
        /// TC-INT-TK-01: Đăng nhập với username/password đúng.
        /// Luồng: BLL.DangNhap() → DAL.DangNhap() → BCrypt.Verify() → DataTable có dữ liệu.
        /// </summary>
        [Fact]
        public void DangNhap_ValidCredentials_ReturnsUserData()
        {
            if (!TestDatabaseHelper.IsDatabaseAvailable()) return;

            // Arrange
            _dbHelper.CreateTestTaiKhoan(TEST_USER, TEST_PASS, "Nguyen Van Test", vaiTro: "NhanVien");

            // Act
            var result = _bll.DangNhap(TEST_USER, TEST_PASS);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(1, result.Rows.Count);
            Assert.Equal(TEST_USER, result.Rows[0]["Username"].ToString());
            Assert.Equal("Nguyen Van Test", result.Rows[0]["HoTen"].ToString());
            Assert.Equal("NhanVien", result.Rows[0]["VaiTro"].ToString());
        }

        #endregion

        #region INT-TK-02: Đăng nhập thất bại với mật khẩu sai

        /// <summary>
        /// TC-INT-TK-02: Đăng nhập với mật khẩu sai → DataTable trống.
        /// </summary>
        [Fact]
        public void DangNhap_WrongPassword_ReturnsEmptyTable()
        {
            if (!TestDatabaseHelper.IsDatabaseAvailable()) return;

            _dbHelper.CreateTestTaiKhoan(TEST_USER, TEST_PASS, "Test Wrong Pass");

            var result = _bll.DangNhap(TEST_USER, "WrongPassword123");

            Assert.NotNull(result);
            Assert.Equal(0, result.Rows.Count);
        }

        #endregion

        #region INT-TK-03: Đăng nhập thất bại với username không tồn tại

        /// <summary>
        /// TC-INT-TK-03: Đăng nhập với username không tồn tại → DataTable trống.
        /// </summary>
        [Fact]
        public void DangNhap_NonExistentUser_ReturnsEmptyTable()
        {
            if (!TestDatabaseHelper.IsDatabaseAvailable()) return;

            var result = _bll.DangNhap("KHONG_TON_TAI_USER_XYZ", "anypassword");

            Assert.NotNull(result);
            Assert.Equal(0, result.Rows.Count);
        }

        #endregion

        #region INT-TK-04: Thêm tài khoản mới → Verify dữ liệu trong DB

        /// <summary>
        /// TC-INT-TK-04: Insert tài khoản qua BLL → Verify dữ liệu lưu đúng trong DB.
        /// </summary>
        [Fact]
        public void Insert_ValidAccount_DataPersistedCorrectly()
        {
            if (!TestDatabaseHelper.IsDatabaseAvailable()) return;

            var tk = new TaiKhoanDTO
            {
                Username = TEST_USER,
                Password = TEST_PASS,
                HoTen = "Nhân Viên Test Insert",
                DiaChi = "TP.HCM",
                SoDienThoai = "0901234567",
                GioiTinh = "Nam",
                VaiTro = "NhanVien",
                TrangThai = "Active"
            };

            try
            {
                // Act
                int rowsAffected = _bll.Insert(tk);

                // Assert: Verify dữ liệu trong DB
                Assert.Equal(1, rowsAffected);

                var dt = _bll.GetByUsername(TEST_USER);
                Assert.Equal(1, dt.Rows.Count);
                Assert.Equal("Nhân Viên Test Insert", dt.Rows[0]["HoTen"].ToString());
                Assert.Equal("NhanVien", dt.Rows[0]["VaiTro"].ToString());
                Assert.Equal("Active", dt.Rows[0]["TrangThai"].ToString());

                // Verify password được hash (không phải plaintext)
                string? storedPass = TestDatabaseHelper.GetPasswordHash(TEST_USER);
                Assert.NotNull(storedPass);
                Assert.NotEqual(TEST_PASS, storedPass);
                Assert.True(BCrypt.Net.BCrypt.Verify(TEST_PASS, storedPass));
            }
            finally
            {
                // Cleanup
                try { _bll.Delete(TEST_USER); } catch { }
            }
        }

        #endregion

        #region INT-TK-05: Thêm tài khoản trùng username → Exception

        /// <summary>
        /// TC-INT-TK-05: Insert tài khoản với username đã tồn tại → ArgumentException.
        /// </summary>
        [Fact]
        public void Insert_DuplicateUsername_ThrowsArgumentException()
        {
            if (!TestDatabaseHelper.IsDatabaseAvailable()) return;

            _dbHelper.CreateTestTaiKhoan(TEST_USER, TEST_PASS, "User Gốc");

            var tkDuplicate = new TaiKhoanDTO
            {
                Username = TEST_USER,
                Password = "AnotherPass",
                HoTen = "User Trùng"
            };

            var ex = Assert.Throws<ArgumentException>(() => _bll.Insert(tkDuplicate));
            Assert.Contains("Tên đăng nhập đã tồn tại", ex.Message);
        }

        #endregion

        #region INT-TK-06: Cập nhật tài khoản → Password được re-hash

        /// <summary>
        /// TC-INT-TK-06: Update tài khoản → Verify password mới được hash lại.
        /// ⚠️ BUG POTENTIAL: TaiKhoanDAL.Update() luôn re-hash tk.Password.
        ///    Nếu truyền password đã hash → sẽ double-hash!
        /// </summary>
        [Fact]
        public void Update_NewPassword_IsReHashed()
        {
            if (!TestDatabaseHelper.IsDatabaseAvailable()) return;

            _dbHelper.CreateTestTaiKhoan(TEST_USER, TEST_PASS, "User Trước Update");

            string? hashBefore = TestDatabaseHelper.GetPasswordHash(TEST_USER);

            // Update với password MỚI (plaintext)
            var tkUpdate = new TaiKhoanDTO
            {
                Username = TEST_USER,
                Password = "NewP@ssword456",
                HoTen = "User Sau Update",
                VaiTro = "NhanVien",
                TrangThai = "Active"
            };

            _bll.Update(tkUpdate);

            string? hashAfter = TestDatabaseHelper.GetPasswordHash(TEST_USER);

            // Hash mới phải khác hash cũ
            Assert.NotNull(hashAfter);
            Assert.NotEqual(hashBefore, hashAfter);

            // Password mới phải verify đúng
            Assert.True(BCrypt.Net.BCrypt.Verify("NewP@ssword456", hashAfter));

            // Password cũ phải verify sai
            Assert.False(BCrypt.Net.BCrypt.Verify(TEST_PASS, hashAfter));
        }

        #endregion

        #region INT-TK-07: Luồng khóa → đăng nhập → mở khóa

        /// <summary>
        /// TC-INT-TK-07: Luồng hoàn chỉnh: Tạo TK → Khóa → Verify khóa → Mở khóa → Verify mở.
        /// </summary>
        [Fact]
        public void LockUnlockFlow_WorksCorrectly()
        {
            if (!TestDatabaseHelper.IsDatabaseAvailable()) return;

            _dbHelper.CreateTestTaiKhoan(TEST_USER, TEST_PASS, "Test Lock Flow");

            // Step 1: Khóa tài khoản
            _bll.KhoaTaiKhoan(TEST_USER);
            var dt1 = _bll.GetByUsername(TEST_USER);
            Assert.Equal("Locked", dt1.Rows[0]["TrangThai"].ToString());

            // Step 2: Mở khóa
            _bll.MoKhoaTaiKhoan(TEST_USER);
            var dt2 = _bll.GetByUsername(TEST_USER);
            Assert.Equal("Active", dt2.Rows[0]["TrangThai"].ToString());
        }

        #endregion

        #region INT-TK-08: Xóa tài khoản

        /// <summary>
        /// TC-INT-TK-08: Xóa tài khoản → Verify không còn trong DB.
        /// </summary>
        [Fact]
        public void Delete_ExistingAccount_RemovedFromDB()
        {
            if (!TestDatabaseHelper.IsDatabaseAvailable()) return;

            _dbHelper.CreateTestTaiKhoan(TEST_USER, TEST_PASS, "To Be Deleted");

            // Verify tồn tại
            var dtBefore = _bll.GetByUsername(TEST_USER);
            Assert.Equal(1, dtBefore.Rows.Count);

            // Act
            _bll.Delete(TEST_USER);

            // Assert: Không còn trong DB
            var dtAfter = _bll.GetByUsername(TEST_USER);
            Assert.Equal(0, dtAfter.Rows.Count);
        }

        #endregion

        public void Dispose() => _dbHelper.Dispose();
    }
}
