namespace QuanLyBanHang.DTO
{
    public class SanPhamDTO
    {
        public string MaSanPham { get; set; } = string.Empty;
        public string TenSanPham { get; set; } = string.Empty;
        public string MaDanhMuc { get; set; } = "DM00";
        public string? TenDanhMuc { get; set; }
        public string? DonViTinh { get; set; }
        public decimal DonGia { get; set; }
        public DateTime NgayTao { get; set; } = DateTime.Now;
        public string? MaVach { get; set; }
        public int TonKhoBanDau { get; set; }
        public int MucTonToiThieu { get; set; } = 10;
    }
}
