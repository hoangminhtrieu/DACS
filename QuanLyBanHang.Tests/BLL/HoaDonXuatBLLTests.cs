using QuanLyBanHang.BLL;
using QuanLyBanHang.DTO;
using Xunit;

namespace QuanLyBanHang.Tests.BLL
{
    public class HoaDonXuatBLLTests
    {
        private readonly HoaDonXuatBLL _bll = new HoaDonXuatBLL();

        #region LuuHoaDon Validation Tests

        [Fact]
        public void LuuHoaDon_SoPhieuXuatEmpty_ThrowsArgumentException()
        {
            var hdx = new HoaDonXuatDTO { SoPhieuXuat = "", MaKhachHang = "KH001" };
            var chiTiet = new List<ChiTietHoaDonXuatDTO>
            {
                new ChiTietHoaDonXuatDTO { MaSanPham = "SP001", SoLuong = 1, DonGia = 100, ThanhTien = 100 }
            };

            var ex = Assert.Throws<ArgumentException>(() => _bll.LuuHoaDon(hdx, chiTiet));
            Assert.Contains("Số phiếu xuất không được để trống", ex.Message);
        }

        [Fact]
        public void LuuHoaDon_MaKhachHangEmpty_ThrowsArgumentException()
        {
            var hdx = new HoaDonXuatDTO { SoPhieuXuat = "PX999", MaKhachHang = "" };
            var chiTiet = new List<ChiTietHoaDonXuatDTO>
            {
                new ChiTietHoaDonXuatDTO { MaSanPham = "SP001", SoLuong = 1, DonGia = 100, ThanhTien = 100 }
            };

            var ex = Assert.Throws<ArgumentException>(() => _bll.LuuHoaDon(hdx, chiTiet));
            Assert.Contains("Vui lòng chọn khách hàng", ex.Message);
        }

        [Fact]
        public void LuuHoaDon_ChiTietNull_ThrowsArgumentException()
        {
            var hdx = new HoaDonXuatDTO { SoPhieuXuat = "PX999", MaKhachHang = "KH001" };

            var ex = Assert.Throws<ArgumentException>(() => _bll.LuuHoaDon(hdx, null!));
            Assert.Contains("Hóa đơn phải có ít nhất 1 sản phẩm", ex.Message);
        }

        [Fact]
        public void LuuHoaDon_ChiTietEmpty_ThrowsArgumentException()
        {
            var hdx = new HoaDonXuatDTO { SoPhieuXuat = "PX999", MaKhachHang = "KH001" };
            var chiTiet = new List<ChiTietHoaDonXuatDTO>();

            var ex = Assert.Throws<ArgumentException>(() => _bll.LuuHoaDon(hdx, chiTiet));
            Assert.Contains("Hóa đơn phải có ít nhất 1 sản phẩm", ex.Message);
        }

        [Fact]
        public void LuuHoaDon_SoPhieuXuatWhitespace_ThrowsArgumentException()
        {
            var hdx = new HoaDonXuatDTO { SoPhieuXuat = "   ", MaKhachHang = "KH001" };
            var chiTiet = new List<ChiTietHoaDonXuatDTO>
            {
                new ChiTietHoaDonXuatDTO { MaSanPham = "SP001", SoLuong = 1, DonGia = 100, ThanhTien = 100 }
            };

            var ex = Assert.Throws<ArgumentException>(() => _bll.LuuHoaDon(hdx, chiTiet));
            Assert.Contains("Số phiếu xuất không được để trống", ex.Message);
        }

        [Fact]
        public void LuuHoaDon_MaKhachHangWhitespace_ThrowsArgumentException()
        {
            var hdx = new HoaDonXuatDTO { SoPhieuXuat = "PX999", MaKhachHang = "   " };
            var chiTiet = new List<ChiTietHoaDonXuatDTO>
            {
                new ChiTietHoaDonXuatDTO { MaSanPham = "SP001", SoLuong = 1, DonGia = 100, ThanhTien = 100 }
            };

            var ex = Assert.Throws<ArgumentException>(() => _bll.LuuHoaDon(hdx, chiTiet));
            Assert.Contains("Vui lòng chọn khách hàng", ex.Message);
        }

        #endregion

        #region HoldHoaDon Tests

        [Fact]
        public void HoldHoaDon_SetsTrangThaiToHold()
        {
            var hdx = new HoaDonXuatDTO { SoPhieuXuat = "", MaKhachHang = "KH001", TrangThai = "Completed" };
            var chiTiet = new List<ChiTietHoaDonXuatDTO>
            {
                new ChiTietHoaDonXuatDTO { MaSanPham = "SP001", SoLuong = 1 }
            };

            // HoldHoaDon sets TrangThai to "Hold" before calling LuuHoaDon
            // It will fail validation on SoPhieuXuat, but we can verify TrangThai was set
            try { _bll.HoldHoaDon(hdx, chiTiet); } catch (ArgumentException) { }

            Assert.Equal("Hold", hdx.TrangThai);
        }

        #endregion
    }
}
