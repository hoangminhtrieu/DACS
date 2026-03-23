using Microsoft.Data.SqlClient;
using QuanLyBanHang.DTO;
using System.Data;

namespace QuanLyBanHang.DAL
{
    public class TaiKhoanDAL
    {
        public DataTable GetAll()
        {
            string query = "SELECT Username, Password, HoTen, DiaChi, NgaySinh, SoDienThoai, GioiTinh, VaiTro, TrangThai FROM TaiKhoan";
            return DatabaseHelper.ExecuteQuery(query);
        }

        public DataTable GetByUsername(string username)
        {
            string query = "SELECT * FROM TaiKhoan WHERE Username = @Username";
            SqlParameter[] parameters = { new SqlParameter("@Username", username) };
            return DatabaseHelper.ExecuteQuery(query, parameters);
        }

        public DataTable DangNhap(string username, string password)
        {
            // Lấy thông tin user trước, sau đó verify password bằng BCrypt
            DataTable dt = GetByUsername(username);
            if (dt.Rows.Count > 0)
            {
                string hashedPassword = dt.Rows[0]["Password"].ToString()!;
                if (BCrypt.Net.BCrypt.Verify(password, hashedPassword))
                {
                    // Nếu đúng mật khẩu, trả về toàn bộ row (nhưng nên filter lại nếu cần)
                    return dt;
                }
            }
            return new DataTable(); // Trả về table trống nếu sai
        }

        public int Insert(TaiKhoanDTO tk)
        {
            string query = @"INSERT INTO TaiKhoan (Username, Password, HoTen, DiaChi, NgaySinh, SoDienThoai, GioiTinh, VaiTro, TrangThai)
                             VALUES (@Username, @Password, @HoTen, @DiaChi, @NgaySinh, @SoDienThoai, @GioiTinh, @VaiTro, @TrangThai)";
            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(tk.Password);
            SqlParameter[] parameters =
            {
                new SqlParameter("@Username", tk.Username),
                new SqlParameter("@Password", hashedPassword),
                new SqlParameter("@HoTen", tk.HoTen),
                new SqlParameter("@DiaChi", (object?)tk.DiaChi ?? DBNull.Value),
                new SqlParameter("@NgaySinh", (object?)tk.NgaySinh ?? DBNull.Value),
                new SqlParameter("@SoDienThoai", (object?)tk.SoDienThoai ?? DBNull.Value),
                new SqlParameter("@GioiTinh", (object?)tk.GioiTinh ?? DBNull.Value),
                new SqlParameter("@VaiTro", tk.VaiTro),
                new SqlParameter("@TrangThai", tk.TrangThai)
            };
            return DatabaseHelper.ExecuteNonQuery(query, parameters);
        }

        public int Update(TaiKhoanDTO tk)
        {
            string query = @"UPDATE TaiKhoan SET Password = @Password, HoTen = @HoTen, DiaChi = @DiaChi,
                             NgaySinh = @NgaySinh, SoDienThoai = @SoDienThoai, GioiTinh = @GioiTinh,
                             VaiTro = @VaiTro, TrangThai = @TrangThai
                             WHERE Username = @Username";
            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(tk.Password);
            SqlParameter[] parameters =
            {
                new SqlParameter("@Username", tk.Username),
                new SqlParameter("@Password", hashedPassword),
                new SqlParameter("@HoTen", tk.HoTen),
                new SqlParameter("@DiaChi", (object?)tk.DiaChi ?? DBNull.Value),
                new SqlParameter("@NgaySinh", (object?)tk.NgaySinh ?? DBNull.Value),
                new SqlParameter("@SoDienThoai", (object?)tk.SoDienThoai ?? DBNull.Value),
                new SqlParameter("@GioiTinh", (object?)tk.GioiTinh ?? DBNull.Value),
                new SqlParameter("@VaiTro", tk.VaiTro),
                new SqlParameter("@TrangThai", tk.TrangThai)
            };
            return DatabaseHelper.ExecuteNonQuery(query, parameters);
        }

        public int KhoaTaiKhoan(string username, string trangThai)
        {
            string query = "UPDATE TaiKhoan SET TrangThai = @TrangThai WHERE Username = @Username";
            SqlParameter[] parameters =
            {
                new SqlParameter("@Username", username),
                new SqlParameter("@TrangThai", trangThai)
            };
            return DatabaseHelper.ExecuteNonQuery(query, parameters);
        }

        public int Delete(string username)
        {
            string query = "DELETE FROM TaiKhoan WHERE Username = @Username";
            SqlParameter[] parameters = { new SqlParameter("@Username", username) };
            return DatabaseHelper.ExecuteNonQuery(query, parameters);
        }
    }
}
