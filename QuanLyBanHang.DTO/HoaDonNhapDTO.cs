namespace QuanLyBanHang.DTO
{
    public class HoaDonNhapDTO
    {
        public string SoPhieuNhap { get; set; } = string.Empty;
        public string MaNhaCungCap { get; set; } = string.Empty;
        public DateTime NgayTao { get; set; } = DateTime.Now;
    }
}
