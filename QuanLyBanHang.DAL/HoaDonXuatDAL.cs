using Microsoft.Data.SqlClient;
using QuanLyBanHang.DTO;
using System.Data;

namespace QuanLyBanHang.DAL
{
    public class HoaDonXuatDAL
    {
        public DataTable GetAll()
        {
            string query = @"SELECT h.SoPhieuXuat, h.MaKhachHang, kh.TenKhachHang, h.NgayTao, h.Thue,
                             h.GiamGia, h.TienKhachDua, h.TienThua, h.TrangThai, h.MaGiamGia
                             FROM HoaDonXuat h
                             INNER JOIN KhachHang kh ON h.MaKhachHang = kh.MaKhachHang
                             ORDER BY h.NgayTao DESC";
            return DatabaseHelper.ExecuteQuery(query);
        }

        public DataTable GetByTrangThai(string trangThai)
        {
            string query = @"SELECT h.SoPhieuXuat, h.MaKhachHang, kh.TenKhachHang, h.NgayTao, h.Thue,
                             h.GiamGia, h.TienKhachDua, h.TienThua, h.TrangThai
                             FROM HoaDonXuat h
                             INNER JOIN KhachHang kh ON h.MaKhachHang = kh.MaKhachHang
                             WHERE h.TrangThai = @TrangThai ORDER BY h.NgayTao DESC";
            SqlParameter[] parameters = { new SqlParameter("@TrangThai", trangThai) };
            return DatabaseHelper.ExecuteQuery(query, parameters);
        }

        public DataTable GetBySoPhieu(string soPhieu)
        {
            string query = @"SELECT h.*, kh.TenKhachHang
                             FROM HoaDonXuat h
                             INNER JOIN KhachHang kh ON h.MaKhachHang = kh.MaKhachHang
                             WHERE h.SoPhieuXuat = @SoPhieuXuat";
            SqlParameter[] parameters = { new SqlParameter("@SoPhieuXuat", soPhieu) };
            return DatabaseHelper.ExecuteQuery(query, parameters);
        }

        public DataTable Search(string keyword)
        {
            string query = @"SELECT h.SoPhieuXuat, h.MaKhachHang, kh.TenKhachHang, h.NgayTao, h.Thue,
                             h.GiamGia, h.TrangThai
                             FROM HoaDonXuat h
                             INNER JOIN KhachHang kh ON h.MaKhachHang = kh.MaKhachHang
                             WHERE h.SoPhieuXuat LIKE @Keyword OR kh.TenKhachHang LIKE @Keyword
                             ORDER BY h.NgayTao DESC";
            SqlParameter[] parameters = { new SqlParameter("@Keyword", $"%{keyword}%") };
            return DatabaseHelper.ExecuteQuery(query, parameters);
        }

        public int Insert(HoaDonXuatDTO hdx)
        {
            string query = @"INSERT INTO HoaDonXuat (SoPhieuXuat, MaKhachHang, NgayTao, Thue, GiamGia, TienKhachDua, TienThua, TrangThai, MaGiamGia)
                             VALUES (@SoPhieuXuat, @MaKhachHang, @NgayTao, @Thue, @GiamGia, @TienKhachDua, @TienThua, @TrangThai, @MaGiamGia)";
            SqlParameter[] parameters =
            {
                new SqlParameter("@SoPhieuXuat", hdx.SoPhieuXuat),
                new SqlParameter("@MaKhachHang", hdx.MaKhachHang),
                new SqlParameter("@NgayTao", hdx.NgayTao),
                new SqlParameter("@Thue", hdx.Thue),
                new SqlParameter("@GiamGia", hdx.GiamGia),
                new SqlParameter("@TienKhachDua", hdx.TienKhachDua),
                new SqlParameter("@TienThua", hdx.TienThua),
                new SqlParameter("@TrangThai", hdx.TrangThai),
                new SqlParameter("@MaGiamGia", (object?)hdx.MaGiamGia ?? DBNull.Value)
            };
            return DatabaseHelper.ExecuteNonQuery(query, parameters);
        }

        public int Update(HoaDonXuatDTO hdx)
        {
            string query = @"UPDATE HoaDonXuat SET MaKhachHang = @MaKhachHang, NgayTao = @NgayTao, Thue = @Thue,
                             GiamGia = @GiamGia, TienKhachDua = @TienKhachDua, TienThua = @TienThua,
                             TrangThai = @TrangThai, MaGiamGia = @MaGiamGia
                             WHERE SoPhieuXuat = @SoPhieuXuat";
            SqlParameter[] parameters =
            {
                new SqlParameter("@SoPhieuXuat", hdx.SoPhieuXuat),
                new SqlParameter("@MaKhachHang", hdx.MaKhachHang),
                new SqlParameter("@NgayTao", hdx.NgayTao),
                new SqlParameter("@Thue", hdx.Thue),
                new SqlParameter("@GiamGia", hdx.GiamGia),
                new SqlParameter("@TienKhachDua", hdx.TienKhachDua),
                new SqlParameter("@TienThua", hdx.TienThua),
                new SqlParameter("@TrangThai", hdx.TrangThai),
                new SqlParameter("@MaGiamGia", (object?)hdx.MaGiamGia ?? DBNull.Value)
            };
            return DatabaseHelper.ExecuteNonQuery(query, parameters);
        }

        public int UpdateTrangThai(string soPhieu, string trangThai)
        {
            string query = "UPDATE HoaDonXuat SET TrangThai = @TrangThai WHERE SoPhieuXuat = @SoPhieuXuat";
            SqlParameter[] parameters =
            {
                new SqlParameter("@SoPhieuXuat", soPhieu),
                new SqlParameter("@TrangThai", trangThai)
            };
            return DatabaseHelper.ExecuteNonQuery(query, parameters);
        }

        public int Delete(string soPhieu)
        {
            string queryChiTiet = "DELETE FROM ChiTietHoaDonXuat WHERE SoPhieuXuat = @SoPhieuXuat";
            string queryHoaDon = "DELETE FROM HoaDonXuat WHERE SoPhieuXuat = @SoPhieuXuat";
            SqlParameter[] p1 = { new SqlParameter("@SoPhieuXuat", soPhieu) };
            SqlParameter[] p2 = { new SqlParameter("@SoPhieuXuat", soPhieu) };
            DatabaseHelper.ExecuteNonQuery(queryChiTiet, p1);
            return DatabaseHelper.ExecuteNonQuery(queryHoaDon, p2);
        }
    }
}
