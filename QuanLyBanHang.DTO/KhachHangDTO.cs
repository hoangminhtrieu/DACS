namespace QuanLyBanHang.DTO
{
    public class KhachHangDTO
    {
        public string MaKhachHang { get; set; } = string.Empty;
        public string TenKhachHang { get; set; } = string.Empty;
        public string? DiaChi { get; set; }
        public string? SoDienThoai { get; set; }
        public string? GioiTinh { get; set; }
        public string? MaSoThue { get; set; }
    }
}
