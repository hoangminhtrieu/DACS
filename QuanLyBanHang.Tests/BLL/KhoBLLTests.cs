using QuanLyBanHang.BLL;
using QuanLyBanHang.DTO;
using Xunit;

namespace QuanLyBanHang.Tests.BLL
{
    public class KhoBLLTests
    {
        private readonly KhoBLL _bll = new KhoBLL();

        #region Insert Validation Tests

        [Fact]
        public void Insert_MaKhoEmpty_ThrowsArgumentException()
        {
            var kho = new KhoDTO { MaKho = "", TenKho = "Kho Test" };

            var ex = Assert.Throws<ArgumentException>(() => _bll.Insert(kho));
            Assert.Contains("Mã kho không được để trống", ex.Message);
        }

        [Fact]
        public void Insert_MaKhoWhitespace_ThrowsArgumentException()
        {
            var kho = new KhoDTO { MaKho = "   ", TenKho = "Kho Test" };

            var ex = Assert.Throws<ArgumentException>(() => _bll.Insert(kho));
            Assert.Contains("Mã kho không được để trống", ex.Message);
        }

        [Fact]
        public void Insert_TenKhoEmpty_ThrowsArgumentException()
        {
            var kho = new KhoDTO { MaKho = "KH999", TenKho = "" };

            var ex = Assert.Throws<ArgumentException>(() => _bll.Insert(kho));
            Assert.Contains("Tên kho không được để trống", ex.Message);
        }

        [Fact]
        public void Insert_TenKhoWhitespace_ThrowsArgumentException()
        {
            var kho = new KhoDTO { MaKho = "KH999", TenKho = "   " };

            var ex = Assert.Throws<ArgumentException>(() => _bll.Insert(kho));
            Assert.Contains("Tên kho không được để trống", ex.Message);
        }

        [Fact]
        public void Insert_NullMaKho_ThrowsArgumentException()
        {
            var kho = new KhoDTO { MaKho = null!, TenKho = "Kho Test" };

            Assert.Throws<ArgumentException>(() => _bll.Insert(kho));
        }

        [Fact]
        public void Insert_NullTenKho_ThrowsArgumentException()
        {
            var kho = new KhoDTO { MaKho = "KH999", TenKho = null! };

            Assert.Throws<ArgumentException>(() => _bll.Insert(kho));
        }

        #endregion

        #region Update Validation Tests

        [Fact]
        public void Update_TenKhoEmpty_ThrowsArgumentException()
        {
            var kho = new KhoDTO { MaKho = "KH001", TenKho = "" };

            var ex = Assert.Throws<ArgumentException>(() => _bll.Update(kho));
            Assert.Contains("Tên kho không được để trống", ex.Message);
        }

        [Fact]
        public void Update_TenKhoWhitespace_ThrowsArgumentException()
        {
            var kho = new KhoDTO { MaKho = "KH001", TenKho = "   " };

            var ex = Assert.Throws<ArgumentException>(() => _bll.Update(kho));
            Assert.Contains("Tên kho không được để trống", ex.Message);
        }

        #endregion
    }
}
