namespace QuanLyBanHang.DTO
{
    public class HoaDonXuatDTO
    {
        public string SoPhieuXuat { get; set; } = string.Empty;
        public string MaKhachHang { get; set; } = string.Empty;
        public DateTime NgayTao { get; set; } = DateTime.Now;
        public decimal Thue { get; set; }
        public decimal GiamGia { get; set; }
        public decimal TienKhachDua { get; set; }
        public decimal TienThua { get; set; }
        public string TrangThai { get; set; } = "Completed";  // Completed / Cancelled / Hold
        public string? MaGiamGia { get; set; }
    }
}
