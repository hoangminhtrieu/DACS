using QuanLyBanHang.DAL;
using QuanLyBanHang.DTO;
using System.Data;

namespace QuanLyBanHang.BLL
{
    public class DanhMucBLL
    {
        private readonly DanhMucDAL _dal = new DanhMucDAL();

        public DataTable GetAll() => _dal.GetAll();
        public DataTable Search(string keyword) => _dal.Search(keyword);

        public int Insert(DanhMucDTO dm)
        {
            if (string.IsNullOrWhiteSpace(dm.MaDanhMuc) || string.IsNullOrWhiteSpace(dm.TenDanhMuc))
                throw new ArgumentException("Mã và tên danh mục không được trống.");
            return _dal.Insert(dm);
        }

        public int Update(DanhMucDTO dm)
        {
            if (string.IsNullOrWhiteSpace(dm.TenDanhMuc))
                throw new ArgumentException("Tên danh mục không được trống.");
            return _dal.Update(dm);
        }

        public int Delete(string ma)
        {
            if (ma == "DM00")
                throw new ArgumentException("Không thể xóa danh mục mặc định.");
            return _dal.Delete(ma);
        }
    }
}
