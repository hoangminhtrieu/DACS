using QuanLyBanHang.BLL;
using QuanLyBanHang.DTO;
using Xunit;

namespace QuanLyBanHang.Tests.BLL
{
    public class NhaCungCapBLLTests
    {
        private readonly NhaCungCapBLL _bll = new NhaCungCapBLL();

        [Fact]
        public void Insert_MaNhaCungCapEmpty_ThrowsArgumentException()
        {
            var ncc = new NhaCungCapDTO { MaNhaCungCap = "", TenNhaCungCap = "Test" };
            var ex = Assert.Throws<ArgumentException>(() => _bll.Insert(ncc));
            Assert.Contains("Mã nhà cung cấp không được để trống", ex.Message);
        }

        [Fact]
        public void Insert_TenNhaCungCapEmpty_ThrowsArgumentException()
        {
            var ncc = new NhaCungCapDTO { MaNhaCungCap = "NCC999", TenNhaCungCap = "" };
            var ex = Assert.Throws<ArgumentException>(() => _bll.Insert(ncc));
            Assert.Contains("Tên nhà cung cấp không được để trống", ex.Message);
        }

        [Fact]
        public void Update_TenNhaCungCapEmpty_ThrowsArgumentException()
        {
            var ncc = new NhaCungCapDTO { MaNhaCungCap = "NCC001", TenNhaCungCap = "" };
            var ex = Assert.Throws<ArgumentException>(() => _bll.Update(ncc));
            Assert.Contains("Tên nhà cung cấp không được để trống", ex.Message);
        }
    }
}
