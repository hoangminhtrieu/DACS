using Microsoft.Data.SqlClient;
using QuanLyBanHang.DTO;
using System.Data;

namespace QuanLyBanHang.DAL
{
    public class NhaCungCapDAL
    {
        public DataTable GetAll()
        {
            string query = "SELECT MaNhaCungCap, TenNhaCungCap, DiaChi, SoDienThoai FROM NhaCungCap";
            return DatabaseHelper.ExecuteQuery(query);
        }

        public DataTable GetByMa(string maNCC)
        {
            string query = "SELECT * FROM NhaCungCap WHERE MaNhaCungCap = @MaNhaCungCap";
            SqlParameter[] parameters = { new SqlParameter("@MaNhaCungCap", maNCC) };
            return DatabaseHelper.ExecuteQuery(query, parameters);
        }

        public DataTable Search(string keyword)
        {
            string query = "SELECT * FROM NhaCungCap WHERE TenNhaCungCap LIKE @Keyword OR MaNhaCungCap LIKE @Keyword";
            SqlParameter[] parameters = { new SqlParameter("@Keyword", $"%{keyword}%") };
            return DatabaseHelper.ExecuteQuery(query, parameters);
        }

        public int Insert(NhaCungCapDTO ncc)
        {
            string query = @"INSERT INTO NhaCungCap (MaNhaCungCap, TenNhaCungCap, DiaChi, SoDienThoai)
                             VALUES (@MaNhaCungCap, @TenNhaCungCap, @DiaChi, @SoDienThoai)";
            SqlParameter[] parameters =
            {
                new SqlParameter("@MaNhaCungCap", ncc.MaNhaCungCap),
                new SqlParameter("@TenNhaCungCap", ncc.TenNhaCungCap),
                new SqlParameter("@DiaChi", (object?)ncc.DiaChi ?? DBNull.Value),
                new SqlParameter("@SoDienThoai", (object?)ncc.SoDienThoai ?? DBNull.Value)
            };
            return DatabaseHelper.ExecuteNonQuery(query, parameters);
        }

        public int Update(NhaCungCapDTO ncc)
        {
            string query = @"UPDATE NhaCungCap SET TenNhaCungCap = @TenNhaCungCap, DiaChi = @DiaChi,
                             SoDienThoai = @SoDienThoai WHERE MaNhaCungCap = @MaNhaCungCap";
            SqlParameter[] parameters =
            {
                new SqlParameter("@MaNhaCungCap", ncc.MaNhaCungCap),
                new SqlParameter("@TenNhaCungCap", ncc.TenNhaCungCap),
                new SqlParameter("@DiaChi", (object?)ncc.DiaChi ?? DBNull.Value),
                new SqlParameter("@SoDienThoai", (object?)ncc.SoDienThoai ?? DBNull.Value)
            };
            return DatabaseHelper.ExecuteNonQuery(query, parameters);
        }

        public int Delete(string maNCC)
        {
            string query = "DELETE FROM NhaCungCap WHERE MaNhaCungCap = @MaNhaCungCap";
            SqlParameter[] parameters = { new SqlParameter("@MaNhaCungCap", maNCC) };
            return DatabaseHelper.ExecuteNonQuery(query, parameters);
        }
    }
}
