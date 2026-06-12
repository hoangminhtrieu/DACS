using QuanLyBanHang.DAL;
using QuanLyBanHang.DTO;
using System.Data;

namespace QuanLyBanHang.BLL
{
    public class KhoBLL
    {
        private readonly KhoDAL _dal = new KhoDAL();

        public DataTable GetAll() => _dal.GetAll();
        public DataTable GetByMa(string maKho) => _dal.GetByMa(maKho);
        public DataTable GetSanPhamTheoKho(string maKho) => _dal.GetSanPhamTheoKho(maKho);

        public int Insert(KhoDTO kho)
        {
            if (string.IsNullOrWhiteSpace(kho.MaKho))
                throw new ArgumentException("Mã kho không được để trống.");
            if (string.IsNullOrWhiteSpace(kho.TenKho))
                throw new ArgumentException("Tên kho không được để trống.");

            DataTable dt = _dal.GetByMa(kho.MaKho);
            if (dt.Rows.Count > 0)
                throw new ArgumentException("Mã kho đã tồn tại.");

            return _dal.Insert(kho);
        }

        public int Update(KhoDTO kho)
        {
            if (string.IsNullOrWhiteSpace(kho.TenKho))
                throw new ArgumentException("Tên kho không được để trống.");
            return _dal.Update(kho);
        }

        public int Delete(string maKho) => _dal.Delete(maKho);
    }
}
