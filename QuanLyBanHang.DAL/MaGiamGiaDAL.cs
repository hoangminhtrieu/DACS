using Microsoft.Data.SqlClient;
using QuanLyBanHang.DTO;
using System.Data;

namespace QuanLyBanHang.DAL
{
    public class MaGiamGiaDAL
    {
        public DataTable GetAll()
        {
            return DatabaseHelper.ExecuteQuery("SELECT * FROM MaGiamGia ORDER BY NgayHetHan DESC");
        }

        public DataTable GetByMa(string maGiam)
        {
            string query = "SELECT * FROM MaGiamGia WHERE MaGiam = @MaGiam AND TrangThai = N'Active' AND NgayHetHan >= GETDATE()";
            SqlParameter[] parameters = { new SqlParameter("@MaGiam", maGiam) };
            return DatabaseHelper.ExecuteQuery(query, parameters);
        }

        public int Insert(MaGiamGiaDTO mg)
        {
            string query = @"INSERT INTO MaGiamGia (MaGiam, TenMa, LoaiGiam, GiaTri, NgayBatDau, NgayHetHan, TrangThai)
                             VALUES (@MaGiam, @TenMa, @LoaiGiam, @GiaTri, @NgayBatDau, @NgayHetHan, @TrangThai)";
            SqlParameter[] parameters =
            {
                new SqlParameter("@MaGiam", mg.MaGiam),
                new SqlParameter("@TenMa", mg.TenMa),
                new SqlParameter("@LoaiGiam", mg.LoaiGiam),
                new SqlParameter("@GiaTri", mg.GiaTri),
                new SqlParameter("@NgayBatDau", mg.NgayBatDau),
                new SqlParameter("@NgayHetHan", mg.NgayHetHan),
                new SqlParameter("@TrangThai", mg.TrangThai)
            };
            return DatabaseHelper.ExecuteNonQuery(query, parameters);
        }

        public int Delete(string maGiam)
        {
            return DatabaseHelper.ExecuteNonQuery("DELETE FROM MaGiamGia WHERE MaGiam = @MaGiam",
                new SqlParameter[] { new SqlParameter("@MaGiam", maGiam) });
        }
    }
}
