namespace QuanLyBanHang.DTO
{
    public class TraHangDTO
    {
        public string MaTraHang { get; set; } = string.Empty;
        public string SoPhieuXuat { get; set; } = string.Empty;
        public DateTime NgayTra { get; set; } = DateTime.Now;
        public string? LyDo { get; set; }
        public decimal TongTienHoan { get; set; }
    }

    public class ChiTietTraHangDTO
    {
        public string MaTraHang { get; set; } = string.Empty;
        public string MaSanPham { get; set; } = string.Empty;
        public string MaKho { get; set; } = string.Empty;
        public int SoLuong { get; set; }
        public decimal DonGia { get; set; }
        public decimal ThanhTien { get; set; }
    }
}
