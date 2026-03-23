using QuanLyBanHang.DAL;
using QuanLyBanHang.DTO;
using System.Data;

namespace QuanLyBanHang.BLL
{
    public class NhaCungCapBLL
    {
        private readonly NhaCungCapDAL _dal = new NhaCungCapDAL();

        public DataTable GetAll() => _dal.GetAll();
        public DataTable GetByMa(string maNCC) => _dal.GetByMa(maNCC);
        public DataTable Search(string keyword) => _dal.Search(keyword);

        public int Insert(NhaCungCapDTO ncc)
        {
            if (string.IsNullOrWhiteSpace(ncc.MaNhaCungCap))
                throw new ArgumentException("Mã nhà cung cấp không được để trống.");
            if (string.IsNullOrWhiteSpace(ncc.TenNhaCungCap))
                throw new ArgumentException("Tên nhà cung cấp không được để trống.");

            DataTable dt = _dal.GetByMa(ncc.MaNhaCungCap);
            if (dt.Rows.Count > 0)
                throw new ArgumentException("Mã nhà cung cấp đã tồn tại.");

            return _dal.Insert(ncc);
        }

        public int Update(NhaCungCapDTO ncc)
        {
            if (string.IsNullOrWhiteSpace(ncc.TenNhaCungCap))
                throw new ArgumentException("Tên nhà cung cấp không được để trống.");
            return _dal.Update(ncc);
        }

        public int Delete(string maNCC) => _dal.Delete(maNCC);
    }
}
