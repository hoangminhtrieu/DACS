namespace QuanLyBanHang.DTO
{
    public class ChiTietHoaDonXuatDTO
    {
        public string SoPhieuXuat { get; set; } = string.Empty;
        public string MaKho { get; set; } = string.Empty;
        public string MaSanPham { get; set; } = string.Empty;
        public int SoLuong { get; set; }
        public decimal DonGia { get; set; }
        public decimal ChietKhau { get; set; }
        public decimal ThanhTien { get; set; }
    }
}
