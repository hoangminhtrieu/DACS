using QuanLyBanHang.DAL;
using QuanLyBanHang.DTO;
using System.Data;

namespace QuanLyBanHang.BLL
{
    public class HoaDonNhapBLL
    {
        private readonly HoaDonNhapDAL _dalHD = new HoaDonNhapDAL();
        private readonly ChiTietHoaDonNhapDAL _dalCT = new ChiTietHoaDonNhapDAL();

        public DataTable GetAll() => _dalHD.GetAll();
        public DataTable GetBySoPhieu(string soPhieu) => _dalHD.GetBySoPhieu(soPhieu);
        public DataTable GetChiTiet(string soPhieu) => _dalCT.GetBySoPhieu(soPhieu);

        /// <summary>
        /// Lưu hóa đơn nhập: header + danh sách chi tiết.
        /// </summary>
        public void LuuHoaDon(HoaDonNhapDTO hdn, List<ChiTietHoaDonNhapDTO> chiTietList)
        {
            if (string.IsNullOrWhiteSpace(hdn.SoPhieuNhap))
                throw new ArgumentException("Số phiếu nhập không được để trống.");
            if (string.IsNullOrWhiteSpace(hdn.MaNhaCungCap))
                throw new ArgumentException("Vui lòng chọn nhà cung cấp.");
            if (chiTietList == null || chiTietList.Count == 0)
                throw new ArgumentException("Hóa đơn phải có ít nhất 1 sản phẩm.");

            // Kiểm tra trùng số phiếu
            DataTable existing = _dalHD.GetBySoPhieu(hdn.SoPhieuNhap);
            if (existing.Rows.Count > 0)
                throw new ArgumentException("Số phiếu nhập đã tồn tại.");

            // Lưu header
            _dalHD.Insert(hdn);

            // Lưu chi tiết
            foreach (var ct in chiTietList)
            {
                ct.SoPhieuNhap = hdn.SoPhieuNhap;
                _dalCT.Insert(ct);
            }
        }

        public int Delete(string soPhieu) => _dalHD.Delete(soPhieu);
    }
}
