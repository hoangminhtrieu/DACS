using QuanLyBanHang.DAL;
using QuanLyBanHang.DTO;
using System.Data;

namespace QuanLyBanHang.BLL
{
    public class HoaDonXuatBLL
    {
        private readonly HoaDonXuatDAL _dalHD = new HoaDonXuatDAL();
        private readonly ChiTietHoaDonXuatDAL _dalCT = new ChiTietHoaDonXuatDAL();

        public DataTable GetAll() => _dalHD.GetAll();
        public string GetNextSoPhieu() => _dalHD.GetNextSoPhieu();
        public DataTable GetByTrangThai(string trangThai) => _dalHD.GetByTrangThai(trangThai);
        public DataTable GetBySoPhieu(string soPhieu) => _dalHD.GetBySoPhieu(soPhieu);
        public DataTable GetChiTiet(string soPhieu) => _dalCT.GetBySoPhieu(soPhieu);
        public DataTable Search(string keyword) => _dalHD.Search(keyword);

        public void LuuHoaDon(HoaDonXuatDTO hdx, List<ChiTietHoaDonXuatDTO> chiTietList)
        {
            if (string.IsNullOrWhiteSpace(hdx.SoPhieuXuat)) throw new ArgumentException("Số phiếu xuất không được để trống.");
            if (string.IsNullOrWhiteSpace(hdx.MaKhachHang)) throw new ArgumentException("Vui lòng chọn khách hàng.");
            if (chiTietList == null || chiTietList.Count == 0) throw new ArgumentException("Hóa đơn phải có ít nhất 1 sản phẩm.");

            DataTable existing = _dalHD.GetBySoPhieu(hdx.SoPhieuXuat);
            if (existing.Rows.Count > 0)
            {
                // Nếu đang là Hold → cập nhật
                if (existing.Rows[0]["TrangThai"].ToString() == "Hold")
                {
                    _dalCT.DeleteBySoPhieu(hdx.SoPhieuXuat);
                    _dalHD.Update(hdx);
                }
                else throw new ArgumentException("Số phiếu xuất đã tồn tại.");
            }
            else _dalHD.Insert(hdx);

            foreach (var ct in chiTietList) { ct.SoPhieuXuat = hdx.SoPhieuXuat; _dalCT.Insert(ct); }
        }

        public int HuyHoaDon(string soPhieu) => _dalHD.UpdateTrangThai(soPhieu, "Cancelled");
        public int HoldHoaDon(HoaDonXuatDTO hdx, List<ChiTietHoaDonXuatDTO> chiTietList)
        {
            hdx.TrangThai = "Hold";
            LuuHoaDon(hdx, chiTietList);
            return 1;
        }
        public int Delete(string soPhieu) => _dalHD.Delete(soPhieu);
    }
}
