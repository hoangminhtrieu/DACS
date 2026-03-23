namespace QuanLyBanHang.DTO
{
    public class MaGiamGiaDTO
    {
        public string MaGiam { get; set; } = string.Empty;
        public string TenMa { get; set; } = string.Empty;
        public string LoaiGiam { get; set; } = "PhanTram";  // PhanTram / SoTien
        public decimal GiaTri { get; set; }
        public DateTime NgayBatDau { get; set; } = DateTime.Now;
        public DateTime NgayHetHan { get; set; } = DateTime.Now.AddYears(1);
        public string TrangThai { get; set; } = "Active";
    }
}
