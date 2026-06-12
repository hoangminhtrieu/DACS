using QuanLyBanHang.BLL;
using QuanLyBanHang.DTO;
using Xunit;

namespace QuanLyBanHang.Tests.BLL
{
    public class TaiKhoanBLLTests
    {
        private readonly TaiKhoanBLL _bll = new TaiKhoanBLL();

        #region DangNhap Validation Tests

        [Fact]
        public void DangNhap_UsernameEmpty_ThrowsArgumentException()
        {
            var ex = Assert.Throws<ArgumentException>(() => _bll.DangNhap("", "password123"));
            Assert.Contains("Tên đăng nhập và mật khẩu không được để trống", ex.Message);
        }

        [Fact]
        public void DangNhap_PasswordEmpty_ThrowsArgumentException()
        {
            var ex = Assert.Throws<ArgumentException>(() => _bll.DangNhap("admin", ""));
            Assert.Contains("Tên đăng nhập và mật khẩu không được để trống", ex.Message);
        }

        [Fact]
        public void DangNhap_BothEmpty_ThrowsArgumentException()
        {
            var ex = Assert.Throws<ArgumentException>(() => _bll.DangNhap("", ""));
            Assert.Contains("Tên đăng nhập và mật khẩu không được để trống", ex.Message);
        }

        [Fact]
        public void DangNhap_UsernameWhitespace_ThrowsArgumentException()
        {
            var ex = Assert.Throws<ArgumentException>(() => _bll.DangNhap("   ", "password123"));
            Assert.Contains("Tên đăng nhập và mật khẩu không được để trống", ex.Message);
        }

        [Fact]
        public void DangNhap_PasswordWhitespace_ThrowsArgumentException()
        {
            var ex = Assert.Throws<ArgumentException>(() => _bll.DangNhap("admin", "   "));
            Assert.Contains("Tên đăng nhập và mật khẩu không được để trống", ex.Message);
        }

        [Fact]
        public void DangNhap_NullUsername_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(() => _bll.DangNhap(null!, "password123"));
        }

        [Fact]
        public void DangNhap_NullPassword_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(() => _bll.DangNhap("admin", null!));
        }

        #endregion

        #region Insert Validation Tests

        [Fact]
        public void Insert_UsernameEmpty_ThrowsArgumentException()
        {
            var tk = new TaiKhoanDTO { Username = "", Password = "pass", HoTen = "Test" };

            var ex = Assert.Throws<ArgumentException>(() => _bll.Insert(tk));
            Assert.Contains("Tên đăng nhập không được để trống", ex.Message);
        }

        [Fact]
        public void Insert_PasswordEmpty_ThrowsArgumentException()
        {
            var tk = new TaiKhoanDTO { Username = "user", Password = "", HoTen = "Test" };

            var ex = Assert.Throws<ArgumentException>(() => _bll.Insert(tk));
            Assert.Contains("Mật khẩu không được để trống", ex.Message);
        }

        [Fact]
        public void Insert_HoTenEmpty_ThrowsArgumentException()
        {
            var tk = new TaiKhoanDTO { Username = "user", Password = "pass", HoTen = "" };

            var ex = Assert.Throws<ArgumentException>(() => _bll.Insert(tk));
            Assert.Contains("Họ tên không được để trống", ex.Message);
        }

        [Fact]
        public void Insert_UsernameWhitespace_ThrowsArgumentException()
        {
            var tk = new TaiKhoanDTO { Username = "   ", Password = "pass", HoTen = "Test" };

            var ex = Assert.Throws<ArgumentException>(() => _bll.Insert(tk));
            Assert.Contains("Tên đăng nhập không được để trống", ex.Message);
        }

        [Fact]
        public void Insert_PasswordWhitespace_ThrowsArgumentException()
        {
            var tk = new TaiKhoanDTO { Username = "user", Password = "   ", HoTen = "Test" };

            var ex = Assert.Throws<ArgumentException>(() => _bll.Insert(tk));
            Assert.Contains("Mật khẩu không được để trống", ex.Message);
        }

        [Fact]
        public void Insert_HoTenWhitespace_ThrowsArgumentException()
        {
            var tk = new TaiKhoanDTO { Username = "user", Password = "pass", HoTen = "   " };

            var ex = Assert.Throws<ArgumentException>(() => _bll.Insert(tk));
            Assert.Contains("Họ tên không được để trống", ex.Message);
        }

        #endregion

        #region Update Validation Tests

        [Fact]
        public void Update_HoTenEmpty_ThrowsArgumentException()
        {
            var tk = new TaiKhoanDTO { Username = "admin", Password = "pass", HoTen = "" };

            var ex = Assert.Throws<ArgumentException>(() => _bll.Update(tk));
            Assert.Contains("Họ tên không được để trống", ex.Message);
        }

        [Fact]
        public void Update_HoTenWhitespace_ThrowsArgumentException()
        {
            var tk = new TaiKhoanDTO { Username = "admin", Password = "pass", HoTen = "   " };

            var ex = Assert.Throws<ArgumentException>(() => _bll.Update(tk));
            Assert.Contains("Họ tên không được để trống", ex.Message);
        }

        #endregion
    }
}
