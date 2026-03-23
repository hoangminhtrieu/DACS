using Microsoft.Data.SqlClient;
using QuanLyBanHang.DTO;
using System.Data;

namespace QuanLyBanHang.DAL
{
    public class KhachHangDAL
    {
        public DataTable GetAll()
        {
            string query = "SELECT MaKhachHang, TenKhachHang, DiaChi, SoDienThoai, GioiTinh, MaSoThue FROM KhachHang";
            return DatabaseHelper.ExecuteQuery(query);
        }

        public DataTable GetByMa(string maKH)
        {
            string query = "SELECT * FROM KhachHang WHERE MaKhachHang = @MaKhachHang";
            SqlParameter[] parameters = { new SqlParameter("@MaKhachHang", maKH) };
            return DatabaseHelper.ExecuteQuery(query, parameters);
        }

        public DataTable Search(string keyword)
        {
            string query = "SELECT * FROM KhachHang WHERE TenKhachHang LIKE @Keyword OR MaKhachHang LIKE @Keyword";
            SqlParameter[] parameters = { new SqlParameter("@Keyword", $"%{keyword}%") };
            return DatabaseHelper.ExecuteQuery(query, parameters);
        }

        public int Insert(KhachHangDTO kh)
        {
            string query = @"INSERT INTO KhachHang (MaKhachHang, TenKhachHang, DiaChi, SoDienThoai, GioiTinh, MaSoThue)
                             VALUES (@MaKhachHang, @TenKhachHang, @DiaChi, @SoDienThoai, @GioiTinh, @MaSoThue)";
            SqlParameter[] parameters =
            {
                new SqlParameter("@MaKhachHang", kh.MaKhachHang),
                new SqlParameter("@TenKhachHang", kh.TenKhachHang),
                new SqlParameter("@DiaChi", (object?)kh.DiaChi ?? DBNull.Value),
                new SqlParameter("@SoDienThoai", (object?)kh.SoDienThoai ?? DBNull.Value),
                new SqlParameter("@GioiTinh", (object?)kh.GioiTinh ?? DBNull.Value),
                new SqlParameter("@MaSoThue", (object?)kh.MaSoThue ?? DBNull.Value)
            };
            return DatabaseHelper.ExecuteNonQuery(query, parameters);
        }

        public int Update(KhachHangDTO kh)
        {
            string query = @"UPDATE KhachHang SET TenKhachHang = @TenKhachHang, DiaChi = @DiaChi,
                             SoDienThoai = @SoDienThoai, GioiTinh = @GioiTinh, MaSoThue = @MaSoThue
                             WHERE MaKhachHang = @MaKhachHang";
            SqlParameter[] parameters =
            {
                new SqlParameter("@MaKhachHang", kh.MaKhachHang),
                new SqlParameter("@TenKhachHang", kh.TenKhachHang),
                new SqlParameter("@DiaChi", (object?)kh.DiaChi ?? DBNull.Value),
                new SqlParameter("@SoDienThoai", (object?)kh.SoDienThoai ?? DBNull.Value),
                new SqlParameter("@GioiTinh", (object?)kh.GioiTinh ?? DBNull.Value),
                new SqlParameter("@MaSoThue", (object?)kh.MaSoThue ?? DBNull.Value)
            };
            return DatabaseHelper.ExecuteNonQuery(query, parameters);
        }

        public int Delete(string maKH)
        {
            string query = "DELETE FROM KhachHang WHERE MaKhachHang = @MaKhachHang";
            SqlParameter[] parameters = { new SqlParameter("@MaKhachHang", maKH) };
            return DatabaseHelper.ExecuteNonQuery(query, parameters);
        }
    }
}
