using Microsoft.Data.SqlClient;
using QuanLyBanHang.DTO;
using System.Data;

namespace QuanLyBanHang.DAL
{
    public class HoaDonNhapDAL
    {
        public DataTable GetAll()
        {
            string query = @"SELECT h.SoPhieuNhap, h.MaNhaCungCap, n.TenNhaCungCap, h.NgayTao
                             FROM HoaDonNhap h
                             INNER JOIN NhaCungCap n ON h.MaNhaCungCap = n.MaNhaCungCap
                             ORDER BY h.NgayTao DESC";
            return DatabaseHelper.ExecuteQuery(query);
        }

        public DataTable GetBySoPhieu(string soPhieu)
        {
            string query = @"SELECT h.SoPhieuNhap, h.MaNhaCungCap, n.TenNhaCungCap, h.NgayTao
                             FROM HoaDonNhap h
                             INNER JOIN NhaCungCap n ON h.MaNhaCungCap = n.MaNhaCungCap
                             WHERE h.SoPhieuNhap = @SoPhieuNhap";
            SqlParameter[] parameters = { new SqlParameter("@SoPhieuNhap", soPhieu) };
            return DatabaseHelper.ExecuteQuery(query, parameters);
        }

        public int Insert(HoaDonNhapDTO hdn)
        {
            string query = @"INSERT INTO HoaDonNhap (SoPhieuNhap, MaNhaCungCap, NgayTao)
                             VALUES (@SoPhieuNhap, @MaNhaCungCap, @NgayTao)";
            SqlParameter[] parameters =
            {
                new SqlParameter("@SoPhieuNhap", hdn.SoPhieuNhap),
                new SqlParameter("@MaNhaCungCap", hdn.MaNhaCungCap),
                new SqlParameter("@NgayTao", hdn.NgayTao)
            };
            return DatabaseHelper.ExecuteNonQuery(query, parameters);
        }

        public int Update(HoaDonNhapDTO hdn)
        {
            string query = @"UPDATE HoaDonNhap SET MaNhaCungCap = @MaNhaCungCap, NgayTao = @NgayTao
                             WHERE SoPhieuNhap = @SoPhieuNhap";
            SqlParameter[] parameters =
            {
                new SqlParameter("@SoPhieuNhap", hdn.SoPhieuNhap),
                new SqlParameter("@MaNhaCungCap", hdn.MaNhaCungCap),
                new SqlParameter("@NgayTao", hdn.NgayTao)
            };
            return DatabaseHelper.ExecuteNonQuery(query, parameters);
        }

        public int Delete(string soPhieu)
        {
            // Xóa chi tiết trước, rồi xóa hóa đơn
            string queryChiTiet = "DELETE FROM ChiTietHoaDonNhap WHERE SoPhieuNhap = @SoPhieuNhap";
            string queryHoaDon = "DELETE FROM HoaDonNhap WHERE SoPhieuNhap = @SoPhieuNhap";
            SqlParameter[] p1 = { new SqlParameter("@SoPhieuNhap", soPhieu) };
            SqlParameter[] p2 = { new SqlParameter("@SoPhieuNhap", soPhieu) };
            DatabaseHelper.ExecuteNonQuery(queryChiTiet, p1);
            return DatabaseHelper.ExecuteNonQuery(queryHoaDon, p2);
        }
    }
}
