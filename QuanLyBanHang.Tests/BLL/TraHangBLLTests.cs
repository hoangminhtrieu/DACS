using QuanLyBanHang.BLL;
using QuanLyBanHang.DTO;
using Xunit;

namespace QuanLyBanHang.Tests.BLL
{
    public class TraHangBLLTests
    {
        private readonly TraHangBLL _bll = new TraHangBLL();

        [Fact]
        public void LuuTraHang_MaTraHangEmpty_ThrowsArgumentException()
        {
            var th = new TraHangDTO { MaTraHang = "", SoPhieuXuat = "PX001" };
            var ct = new List<ChiTietTraHangDTO>
            {
                new ChiTietTraHangDTO { MaSanPham = "SP001", SoLuong = 1 }
            };
            var ex = Assert.Throws<ArgumentException>(() => _bll.LuuTraHang(th, ct));
            Assert.Contains("Mã trả hàng không được để trống", ex.Message);
        }

        [Fact]
        public void LuuTraHang_SoPhieuXuatEmpty_ThrowsArgumentException()
        {
            var th = new TraHangDTO { MaTraHang = "TH999", SoPhieuXuat = "" };
            var ct = new List<ChiTietTraHangDTO>
            {
                new ChiTietTraHangDTO { MaSanPham = "SP001", SoLuong = 1 }
            };
            var ex = Assert.Throws<ArgumentException>(() => _bll.LuuTraHang(th, ct));
            Assert.Contains("Số phiếu xuất không được để trống", ex.Message);
        }

        [Fact]
        public void LuuTraHang_ChiTietNull_ThrowsArgumentException()
        {
            var th = new TraHangDTO { MaTraHang = "TH999", SoPhieuXuat = "PX001" };
            var ex = Assert.Throws<ArgumentException>(() => _bll.LuuTraHang(th, null!));
            Assert.Contains("Phải có ít nhất 1 sản phẩm trả", ex.Message);
        }

        [Fact]
        public void LuuTraHang_ChiTietEmpty_ThrowsArgumentException()
        {
            var th = new TraHangDTO { MaTraHang = "TH999", SoPhieuXuat = "PX001" };
            var ct = new List<ChiTietTraHangDTO>();
            var ex = Assert.Throws<ArgumentException>(() => _bll.LuuTraHang(th, ct));
            Assert.Contains("Phải có ít nhất 1 sản phẩm trả", ex.Message);
        }
    }
}
