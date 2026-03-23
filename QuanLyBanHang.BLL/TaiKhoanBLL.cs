using QuanLyBanHang.DAL;
using QuanLyBanHang.DTO;
using System.Data;

namespace QuanLyBanHang.BLL
{
    public class TaiKhoanBLL
    {
        private readonly TaiKhoanDAL _dal = new TaiKhoanDAL();

        public DataTable GetAll() => _dal.GetAll();
        public DataTable GetByUsername(string username) => _dal.GetByUsername(username);

        public DataTable DangNhap(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("Tên đăng nhập và mật khẩu không được để trống.");
            return _dal.DangNhap(username, password);
        }

        public int Insert(TaiKhoanDTO tk)
        {
            if (string.IsNullOrWhiteSpace(tk.Username))
                throw new ArgumentException("Tên đăng nhập không được để trống.");
            if (string.IsNullOrWhiteSpace(tk.Password))
                throw new ArgumentException("Mật khẩu không được để trống.");
            if (string.IsNullOrWhiteSpace(tk.HoTen))
                throw new ArgumentException("Họ tên không được để trống.");
            DataTable dt = _dal.GetByUsername(tk.Username);
            if (dt.Rows.Count > 0)
                throw new ArgumentException("Tên đăng nhập đã tồn tại.");
            return _dal.Insert(tk);
        }

        public int Update(TaiKhoanDTO tk)
        {
            if (string.IsNullOrWhiteSpace(tk.HoTen))
                throw new ArgumentException("Họ tên không được để trống.");
            return _dal.Update(tk);
        }

        public int KhoaTaiKhoan(string username) => _dal.KhoaTaiKhoan(username, "Locked");
        public int MoKhoaTaiKhoan(string username) => _dal.KhoaTaiKhoan(username, "Active");
        public int Delete(string username) => _dal.Delete(username);
    }
}
