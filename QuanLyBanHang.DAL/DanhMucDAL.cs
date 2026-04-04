using Microsoft.Data.SqlClient;
using QuanLyBanHang.DTO;
using System.Data;

namespace QuanLyBanHang.DAL
{
    public class DanhMucDAL
    {
        public DataTable GetAll()
        {
            return DatabaseHelper.ExecuteQuery("SELECT * FROM DanhMuc");
        }

        public DataTable Search(string keyword)
        {
            return DatabaseHelper.ExecuteQuery("SELECT * FROM DanhMuc WHERE TenDanhMuc LIKE @kw OR MaDanhMuc LIKE @kw",
                new[] { new SqlParameter("@kw", "%" + keyword + "%") });
        }

        public int Insert(DanhMucDTO dm)
        {
            string query = "INSERT INTO DanhMuc (MaDanhMuc, TenDanhMuc) VALUES (@Ma, @Ten)";
            return DatabaseHelper.ExecuteNonQuery(query, new[] {
                new SqlParameter("@Ma", dm.MaDanhMuc),
                new SqlParameter("@Ten", dm.TenDanhMuc)
            });
        }

        public int Update(DanhMucDTO dm)
        {
            string query = "UPDATE DanhMuc SET TenDanhMuc=@Ten WHERE MaDanhMuc=@Ma";
            return DatabaseHelper.ExecuteNonQuery(query, new[] {
                new SqlParameter("@Ma", dm.MaDanhMuc),
                new SqlParameter("@Ten", dm.TenDanhMuc)
            });
        }

        public int Delete(string ma)
        {
            // Set MaDanhMuc to default before deleting
            DatabaseHelper.ExecuteNonQuery("UPDATE SanPham SET MaDanhMuc = 'DM00' WHERE MaDanhMuc = @Ma", 
                new[] { new SqlParameter("@Ma", ma) });
                
            return DatabaseHelper.ExecuteNonQuery("DELETE FROM DanhMuc WHERE MaDanhMuc=@Ma", 
                new[] { new SqlParameter("@Ma", ma) });
        }
    }
}
