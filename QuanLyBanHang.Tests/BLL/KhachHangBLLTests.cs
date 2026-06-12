using QuanLyBanHang.BLL;
using QuanLyBanHang.DTO;
using Xunit;

namespace QuanLyBanHang.Tests.BLL
{
    public class KhachHangBLLTests
    {
        private readonly KhachHangBLL _bll = new KhachHangBLL();

        [Fact]
        public void Insert_MaKhachHangEmpty_ThrowsArgumentException()
        {
            var kh = new KhachHangDTO { MaKhachHang = "", TenKhachHang = "Test" };
            var ex = Assert.Throws<ArgumentException>(() => _bll.Insert(kh));
            Assert.Contains("Mã khách hàng không được để trống", ex.Message);
        }

        [Fact]
        public void Insert_TenKhachHangEmpty_ThrowsArgumentException()
        {
            var kh = new KhachHangDTO { MaKhachHang = "KH999", TenKhachHang = "" };
            var ex = Assert.Throws<ArgumentException>(() => _bll.Insert(kh));
            Assert.Contains("Tên khách hàng không được để trống", ex.Message);
        }

        [Fact]
        public void Update_TenKhachHangEmpty_ThrowsArgumentException()
        {
            var kh = new KhachHangDTO { MaKhachHang = "KH001", TenKhachHang = "" };
            var ex = Assert.Throws<ArgumentException>(() => _bll.Update(kh));
            Assert.Contains("Tên khách hàng không được để trống", ex.Message);
        }
    }
}
