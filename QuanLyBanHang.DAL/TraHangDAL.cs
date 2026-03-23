using Microsoft.Data.SqlClient;
using QuanLyBanHang.DTO;
using System.Data;

namespace QuanLyBanHang.DAL
{
    public class TraHangDAL
    {
        public DataTable GetAll()
        {
            string query = @"SELECT t.MaTraHang, t.SoPhieuXuat, t.NgayTra, t.LyDo, t.TongTienHoan
                             FROM TraHang t ORDER BY t.NgayTra DESC";
            return DatabaseHelper.ExecuteQuery(query);
        }

        public DataTable GetChiTiet(string maTraHang)
        {
            string query = @"SELECT ct.MaTraHang, ct.MaSanPham, sp.TenSanPham, ct.MaKho, ct.SoLuong, ct.DonGia, ct.ThanhTien
                             FROM ChiTietTraHang ct
                             INNER JOIN SanPham sp ON ct.MaSanPham = sp.MaSanPham
                             WHERE ct.MaTraHang = @MaTraHang";
            SqlParameter[] parameters = { new SqlParameter("@MaTraHang", maTraHang) };
            return DatabaseHelper.ExecuteQuery(query, parameters);
        }

        public int InsertTraHang(TraHangDTO th)
        {
            string query = @"INSERT INTO TraHang (MaTraHang, SoPhieuXuat, NgayTra, LyDo, TongTienHoan)
                             VALUES (@MaTraHang, @SoPhieuXuat, @NgayTra, @LyDo, @TongTienHoan)";
            SqlParameter[] parameters =
            {
                new SqlParameter("@MaTraHang", th.MaTraHang),
                new SqlParameter("@SoPhieuXuat", th.SoPhieuXuat),
                new SqlParameter("@NgayTra", th.NgayTra),
                new SqlParameter("@LyDo", (object?)th.LyDo ?? DBNull.Value),
                new SqlParameter("@TongTienHoan", th.TongTienHoan)
            };
            return DatabaseHelper.ExecuteNonQuery(query, parameters);
        }

        public int InsertChiTiet(ChiTietTraHangDTO ct)
        {
            string query = @"INSERT INTO ChiTietTraHang (MaTraHang, MaSanPham, MaKho, SoLuong, DonGia, ThanhTien)
                             VALUES (@MaTraHang, @MaSanPham, @MaKho, @SoLuong, @DonGia, @ThanhTien)";
            SqlParameter[] parameters =
            {
                new SqlParameter("@MaTraHang", ct.MaTraHang),
                new SqlParameter("@MaSanPham", ct.MaSanPham),
                new SqlParameter("@MaKho", ct.MaKho),
                new SqlParameter("@SoLuong", ct.SoLuong),
                new SqlParameter("@DonGia", ct.DonGia),
                new SqlParameter("@ThanhTien", ct.ThanhTien)
            };
            return DatabaseHelper.ExecuteNonQuery(query, parameters);
        }
    }
}
