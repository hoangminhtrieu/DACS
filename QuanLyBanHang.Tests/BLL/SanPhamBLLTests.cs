using QuanLyBanHang.BLL;
using QuanLyBanHang.DTO;
using Xunit;

namespace QuanLyBanHang.Tests.BLL
{
    public class SanPhamBLLTests
    {
        private readonly SanPhamBLL _bll = new SanPhamBLL();

        #region Insert Validation Tests

        [Fact]
        public void Insert_MaSanPhamEmpty_ThrowsArgumentException()
        {
            var sp = new SanPhamDTO { MaSanPham = "", TenSanPham = "Test", DonGia = 100 };

            var ex = Assert.Throws<ArgumentException>(() => _bll.Insert(sp));
            Assert.Contains("Mã sản phẩm không được để trống", ex.Message);
        }

        [Fact]
        public void Insert_MaSanPhamWhitespace_ThrowsArgumentException()
        {
            var sp = new SanPhamDTO { MaSanPham = "   ", TenSanPham = "Test", DonGia = 100 };

            var ex = Assert.Throws<ArgumentException>(() => _bll.Insert(sp));
            Assert.Contains("Mã sản phẩm không được để trống", ex.Message);
        }

        [Fact]
        public void Insert_TenSanPhamEmpty_ThrowsArgumentException()
        {
            var sp = new SanPhamDTO { MaSanPham = "SP999", TenSanPham = "", DonGia = 100 };

            var ex = Assert.Throws<ArgumentException>(() => _bll.Insert(sp));
            Assert.Contains("Tên sản phẩm không được để trống", ex.Message);
        }

        [Fact]
        public void Insert_TenSanPhamWhitespace_ThrowsArgumentException()
        {
            var sp = new SanPhamDTO { MaSanPham = "SP999", TenSanPham = "   ", DonGia = 100 };

            var ex = Assert.Throws<ArgumentException>(() => _bll.Insert(sp));
            Assert.Contains("Tên sản phẩm không được để trống", ex.Message);
        }

        [Fact]
        public void Insert_DonGiaNegative_ThrowsArgumentException()
        {
            var sp = new SanPhamDTO { MaSanPham = "SP999", TenSanPham = "Test", DonGia = -1 };

            var ex = Assert.Throws<ArgumentException>(() => _bll.Insert(sp));
            Assert.Contains("Đơn giá không được âm", ex.Message);
        }

        [Fact]
        public void Insert_DonGiaZero_DoesNotThrowValidationError()
        {
            // DonGia = 0 should pass validation (not negative)
            string randomMa = "SP_" + Guid.NewGuid().ToString("N").Substring(0, 8);
            var sp = new SanPhamDTO { MaSanPham = randomMa, TenSanPham = "Free Item", DonGia = 0 };

            // This may throw due to DB connection but NOT due to validation
            try { _bll.Insert(sp); } catch (ArgumentException) { throw; } catch { /* DB error is OK */ }
        }

        #endregion

        #region Update Validation Tests

        [Fact]
        public void Update_TenSanPhamEmpty_ThrowsArgumentException()
        {
            var sp = new SanPhamDTO { MaSanPham = "SP001", TenSanPham = "", DonGia = 100 };

            var ex = Assert.Throws<ArgumentException>(() => _bll.Update(sp));
            Assert.Contains("Tên sản phẩm không được để trống", ex.Message);
        }

        [Fact]
        public void Update_DonGiaNegative_ThrowsArgumentException()
        {
            var sp = new SanPhamDTO { MaSanPham = "SP001", TenSanPham = "Test", DonGia = -500 };

            var ex = Assert.Throws<ArgumentException>(() => _bll.Update(sp));
            Assert.Contains("Đơn giá không được âm", ex.Message);
        }

        #endregion

        #region Edge Cases

        [Fact]
        public void Insert_NullMaSanPham_ThrowsArgumentException()
        {
            var sp = new SanPhamDTO { MaSanPham = null!, TenSanPham = "Test", DonGia = 100 };

            Assert.Throws<ArgumentException>(() => _bll.Insert(sp));
        }

        [Fact]
        public void Insert_NullTenSanPham_ThrowsArgumentException()
        {
            var sp = new SanPhamDTO { MaSanPham = "SP999", TenSanPham = null!, DonGia = 100 };

            Assert.Throws<ArgumentException>(() => _bll.Insert(sp));
        }

        [Fact]
        public void Insert_VeryLargeNegativePrice_ThrowsArgumentException()
        {
            var sp = new SanPhamDTO { MaSanPham = "SP999", TenSanPham = "Test", DonGia = decimal.MinValue };

            Assert.Throws<ArgumentException>(() => _bll.Insert(sp));
        }

        #endregion
    }
}
