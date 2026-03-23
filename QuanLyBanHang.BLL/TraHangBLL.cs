using QuanLyBanHang.DAL;
using QuanLyBanHang.DTO;
using System.Data;

namespace QuanLyBanHang.BLL
{
    public class TraHangBLL
    {
        private readonly TraHangDAL _dal = new TraHangDAL();

        public DataTable GetAll() => _dal.GetAll();
        public DataTable GetChiTiet(string maTraHang) => _dal.GetChiTiet(maTraHang);

        public void LuuTraHang(TraHangDTO th, List<ChiTietTraHangDTO> chiTietList)
        {
            if (string.IsNullOrWhiteSpace(th.MaTraHang)) throw new ArgumentException("Mã trả hàng không được để trống.");
            if (string.IsNullOrWhiteSpace(th.SoPhieuXuat)) throw new ArgumentException("Số phiếu xuất không được để trống.");
            if (chiTietList == null || chiTietList.Count == 0) throw new ArgumentException("Phải có ít nhất 1 sản phẩm trả.");

            _dal.InsertTraHang(th);
            foreach (var ct in chiTietList) { ct.MaTraHang = th.MaTraHang; _dal.InsertChiTiet(ct); }
        }
    }
}
