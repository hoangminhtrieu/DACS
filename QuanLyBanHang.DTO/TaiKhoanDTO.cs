namespace QuanLyBanHang.DTO
{
    public class TaiKhoanDTO
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string HoTen { get; set; } = string.Empty;
        public string? DiaChi { get; set; }
        public DateTime? NgaySinh { get; set; }
        public string? SoDienThoai { get; set; }
        public string? GioiTinh { get; set; }
        public string VaiTro { get; set; } = "NhanVien";    // Admin / NhanVien
        public string TrangThai { get; set; } = "Active";    // Active / Locked
    }
}
