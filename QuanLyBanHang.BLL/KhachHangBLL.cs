using QuanLyBanHang.DAL;
using QuanLyBanHang.DTO;
using System.Data;

namespace QuanLyBanHang.BLL
{
    public class KhachHangBLL
    {
        private readonly KhachHangDAL _dal = new KhachHangDAL();

        public DataTable GetAll() => _dal.GetAll();
        public DataTable GetByMa(string maKH) => _dal.GetByMa(maKH);
        public DataTable Search(string keyword) => _dal.Search(keyword);

        public int Insert(KhachHangDTO kh)
        {
            if (string.IsNullOrWhiteSpace(kh.MaKhachHang))
                throw new ArgumentException("Mã khách hàng không được để trống.");
            if (string.IsNullOrWhiteSpace(kh.TenKhachHang))
                throw new ArgumentException("Tên khách hàng không được để trống.");

            DataTable dt = _dal.GetByMa(kh.MaKhachHang);
            if (dt.Rows.Count > 0)
                throw new ArgumentException("Mã khách hàng đã tồn tại.");

            return _dal.Insert(kh);
        }

        public int Update(KhachHangDTO kh)
        {
            if (string.IsNullOrWhiteSpace(kh.TenKhachHang))
                throw new ArgumentException("Tên khách hàng không được để trống.");
            return _dal.Update(kh);
        }

        public int Delete(string maKH) => _dal.Delete(maKH);
    }
}
