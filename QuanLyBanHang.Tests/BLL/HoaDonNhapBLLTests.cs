using QuanLyBanHang.BLL;
using QuanLyBanHang.DTO;
using Xunit;

namespace QuanLyBanHang.Tests.BLL
{
    public class HoaDonNhapBLLTests
    {
        private readonly HoaDonNhapBLL _bll = new HoaDonNhapBLL();

        #region LuuHoaDon Validation Tests

        [Fact]
        public void LuuHoaDon_SoPhieuNhapEmpty_ThrowsArgumentException()
        {
            var hdn = new HoaDonNhapDTO { SoPhieuNhap = "", MaNhaCungCap = "NCC001" };
            var chiTiet = new List<ChiTietHoaDonNhapDTO>
            {
                new ChiTietHoaDonNhapDTO { MaSanPham = "SP001", SoLuong = 10 }
            };

            var ex = Assert.Throws<ArgumentException>(() => _bll.LuuHoaDon(hdn, chiTiet));
            Assert.Contains("Số phiếu nhập không được để trống", ex.Message);
        }

        [Fact]
        public void LuuHoaDon_MaNhaCungCapEmpty_ThrowsArgumentException()
        {
            var hdn = new HoaDonNhapDTO { SoPhieuNhap = "PN999", MaNhaCungCap = "" };
            var chiTiet = new List<ChiTietHoaDonNhapDTO>
            {
                new ChiTietHoaDonNhapDTO { MaSanPham = "SP001", SoLuong = 10 }
            };

            var ex = Assert.Throws<ArgumentException>(() => _bll.LuuHoaDon(hdn, chiTiet));
            Assert.Contains("Vui lòng chọn nhà cung cấp", ex.Message);
        }

        [Fact]
        public void LuuHoaDon_ChiTietNull_ThrowsArgumentException()
        {
            var hdn = new HoaDonNhapDTO { SoPhieuNhap = "PN999", MaNhaCungCap = "NCC001" };

            var ex = Assert.Throws<ArgumentException>(() => _bll.LuuHoaDon(hdn, null!));
            Assert.Contains("Hóa đơn phải có ít nhất 1 sản phẩm", ex.Message);
        }

        [Fact]
        public void LuuHoaDon_ChiTietEmpty_ThrowsArgumentException()
        {
            var hdn = new HoaDonNhapDTO { SoPhieuNhap = "PN999", MaNhaCungCap = "NCC001" };
            var chiTiet = new List<ChiTietHoaDonNhapDTO>();

            var ex = Assert.Throws<ArgumentException>(() => _bll.LuuHoaDon(hdn, chiTiet));
            Assert.Contains("Hóa đơn phải có ít nhất 1 sản phẩm", ex.Message);
        }

        [Fact]
        public void LuuHoaDon_SoPhieuNhapWhitespace_ThrowsArgumentException()
        {
            var hdn = new HoaDonNhapDTO { SoPhieuNhap = "   ", MaNhaCungCap = "NCC001" };
            var chiTiet = new List<ChiTietHoaDonNhapDTO>
            {
                new ChiTietHoaDonNhapDTO { MaSanPham = "SP001", SoLuong = 10 }
            };

            var ex = Assert.Throws<ArgumentException>(() => _bll.LuuHoaDon(hdn, chiTiet));
            Assert.Contains("Số phiếu nhập không được để trống", ex.Message);
        }

        [Fact]
        public void LuuHoaDon_MaNhaCungCapWhitespace_ThrowsArgumentException()
        {
            var hdn = new HoaDonNhapDTO { SoPhieuNhap = "PN999", MaNhaCungCap = "   " };
            var chiTiet = new List<ChiTietHoaDonNhapDTO>
            {
                new ChiTietHoaDonNhapDTO { MaSanPham = "SP001", SoLuong = 10 }
            };

            var ex = Assert.Throws<ArgumentException>(() => _bll.LuuHoaDon(hdn, chiTiet));
            Assert.Contains("Vui lòng chọn nhà cung cấp", ex.Message);
        }

        #endregion
    }
}
