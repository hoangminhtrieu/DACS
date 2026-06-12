using QuanLyBanHang.DAL;
using QuanLyBanHang.DTO;
using System.Data;

namespace QuanLyBanHang.BLL
{
    public class SanPhamBLL
    {
        private readonly SanPhamDAL _dal = new SanPhamDAL();

        public DataTable GetAll() => _dal.GetAll();
        public DataTable GetAllVoiTon() => _dal.GetAllVoiTon();
        public DataTable GetByMa(string maSP) => _dal.GetByMa(maSP);
        public DataTable GetByMaVach(string maVach) => _dal.GetByMaVach(maVach);
        public DataTable Search(string keyword) => _dal.Search(keyword);
        public DataTable GetCanhBaoHetHang() => _dal.GetCanhBaoHetHang();

        public int Insert(SanPhamDTO sp)
        {
            if (string.IsNullOrWhiteSpace(sp.MaSanPham)) throw new ArgumentException("Mã sản phẩm không được để trống.");
            if (string.IsNullOrWhiteSpace(sp.TenSanPham)) throw new ArgumentException("Tên sản phẩm không được để trống.");
            if (sp.DonGia < 0) throw new ArgumentException("Đơn giá không được âm.");
            DataTable dt = _dal.GetByMa(sp.MaSanPham);
            if (dt.Rows.Count > 0) throw new ArgumentException("Mã sản phẩm đã tồn tại.");
            return _dal.Insert(sp);
        }

        public int Update(SanPhamDTO sp)
        {
            if (string.IsNullOrWhiteSpace(sp.TenSanPham)) throw new ArgumentException("Tên sản phẩm không được để trống.");
            if (sp.DonGia < 0) throw new ArgumentException("Đơn giá không được âm.");
            return _dal.Update(sp);
        }

        public int Delete(string maSP) => _dal.Delete(maSP);
    }
}
