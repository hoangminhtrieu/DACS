using QuanLyBanHang.DTO;
using Xunit;

namespace QuanLyBanHang.Tests.DTO
{
    public class DTODefaultValueTests
    {
        [Fact]
        public void SanPhamDTO_DefaultValues_AreCorrect()
        {
            var sp = new SanPhamDTO();

            Assert.Equal(string.Empty, sp.MaSanPham);
            Assert.Equal(string.Empty, sp.TenSanPham);
            Assert.Equal("DM00", sp.MaDanhMuc);
            Assert.Equal(0m, sp.DonGia);
            Assert.Equal(10, sp.MucTonToiThieu);
            Assert.Equal(0, sp.TonKhoBanDau);
        }

        [Fact]
        public void TaiKhoanDTO_DefaultValues_AreCorrect()
        {
            var tk = new TaiKhoanDTO();

            Assert.Equal(string.Empty, tk.Username);
            Assert.Equal(string.Empty, tk.Password);
            Assert.Equal(string.Empty, tk.HoTen);
            Assert.Equal("NhanVien", tk.VaiTro);
            Assert.Equal("Active", tk.TrangThai);
        }

        [Fact]
        public void HoaDonXuatDTO_DefaultValues_AreCorrect()
        {
            var hdx = new HoaDonXuatDTO();

            Assert.Equal(string.Empty, hdx.SoPhieuXuat);
            Assert.Equal(string.Empty, hdx.MaKhachHang);
            Assert.Equal("Completed", hdx.TrangThai);
            Assert.Equal(0m, hdx.Thue);
            Assert.Equal(0m, hdx.GiamGia);
        }

        [Fact]
        public void MaGiamGiaDTO_DefaultValues_AreCorrect()
        {
            var mg = new MaGiamGiaDTO();

            Assert.Equal(string.Empty, mg.MaGiam);
            Assert.Equal("PhanTram", mg.LoaiGiam);
            Assert.Equal("Active", mg.TrangThai);
            Assert.True(mg.NgayHetHan > mg.NgayBatDau);
        }

        [Fact]
        public void KhoDTO_DefaultValues_AreCorrect()
        {
            var kho = new KhoDTO();

            Assert.Equal(string.Empty, kho.MaKho);
            Assert.Equal(string.Empty, kho.TenKho);
        }

        [Fact]
        public void KhachHangDTO_DefaultValues_AreCorrect()
        {
            var kh = new KhachHangDTO();

            Assert.Equal(string.Empty, kh.MaKhachHang);
            Assert.Equal(string.Empty, kh.TenKhachHang);
            Assert.Null(kh.DiaChi);
            Assert.Null(kh.SoDienThoai);
        }

        [Fact]
        public void NhaCungCapDTO_DefaultValues_AreCorrect()
        {
            var ncc = new NhaCungCapDTO();

            Assert.Equal(string.Empty, ncc.MaNhaCungCap);
            Assert.Equal(string.Empty, ncc.TenNhaCungCap);
            Assert.Null(ncc.DiaChi);
            Assert.Null(ncc.SoDienThoai);
        }

        [Fact]
        public void DanhMucDTO_DefaultValues_AreCorrect()
        {
            var dm = new DanhMucDTO();

            Assert.Equal(string.Empty, dm.MaDanhMuc);
            Assert.Equal(string.Empty, dm.TenDanhMuc);
        }

        [Fact]
        public void TraHangDTO_DefaultValues_AreCorrect()
        {
            var th = new TraHangDTO();

            Assert.Equal(string.Empty, th.MaTraHang);
            Assert.Equal(string.Empty, th.SoPhieuXuat);
            Assert.Equal(0m, th.TongTienHoan);
            Assert.Null(th.LyDo);
        }

        [Fact]
        public void ChiTietHoaDonXuatDTO_DefaultValues_AreCorrect()
        {
            var ct = new ChiTietHoaDonXuatDTO();

            Assert.Equal(string.Empty, ct.SoPhieuXuat);
            Assert.Equal(string.Empty, ct.MaKho);
            Assert.Equal(string.Empty, ct.MaSanPham);
            Assert.Equal(0, ct.SoLuong);
            Assert.Equal(0m, ct.DonGia);
        }

        [Fact]
        public void SanPhamDTO_SetProperties_WorkCorrectly()
        {
            var sp = new SanPhamDTO
            {
                MaSanPham = "SP001",
                TenSanPham = "Sách Toán",
                MaDanhMuc = "DM01",
                DonViTinh = "Cuốn",
                DonGia = 50000m,
                MaVach = "8938507652113",
                TonKhoBanDau = 100,
                MucTonToiThieu = 20
            };

            Assert.Equal("SP001", sp.MaSanPham);
            Assert.Equal("Sách Toán", sp.TenSanPham);
            Assert.Equal("DM01", sp.MaDanhMuc);
            Assert.Equal("Cuốn", sp.DonViTinh);
            Assert.Equal(50000m, sp.DonGia);
            Assert.Equal("8938507652113", sp.MaVach);
            Assert.Equal(100, sp.TonKhoBanDau);
            Assert.Equal(20, sp.MucTonToiThieu);
        }
    }
}
