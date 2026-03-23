using Microsoft.Data.SqlClient;
using QuanLyBanHang.DTO;
using System.Data;

namespace QuanLyBanHang.DAL
{
    public class ChiTietHoaDonXuatDAL
    {
        /// <summary>
        /// Lấy danh sách chi tiết theo Số phiếu xuất.
        /// </summary>
        public DataTable GetBySoPhieu(string soPhieu)
        {
            string query = @"SELECT ct.SoPhieuXuat, ct.MaKho, k.TenKho, ct.MaSanPham, sp.TenSanPham,
                             ct.SoLuong, ct.DonGia, ct.ChietKhau, ct.ThanhTien
                             FROM ChiTietHoaDonXuat ct
                             INNER JOIN Kho k ON ct.MaKho = k.MaKho
                             INNER JOIN SanPham sp ON ct.MaSanPham = sp.MaSanPham
                             WHERE ct.SoPhieuXuat = @SoPhieuXuat";
            SqlParameter[] parameters = { new SqlParameter("@SoPhieuXuat", soPhieu) };
            return DatabaseHelper.ExecuteQuery(query, parameters);
        }

        /// <summary>
        /// Thêm một dòng chi tiết hóa đơn xuất.
        /// </summary>
        public int Insert(ChiTietHoaDonXuatDTO ct)
        {
            string query = @"INSERT INTO ChiTietHoaDonXuat (SoPhieuXuat, MaKho, MaSanPham, SoLuong, DonGia, ChietKhau, ThanhTien)
                             VALUES (@SoPhieuXuat, @MaKho, @MaSanPham, @SoLuong, @DonGia, @ChietKhau, @ThanhTien)";
            SqlParameter[] parameters =
            {
                new SqlParameter("@SoPhieuXuat", ct.SoPhieuXuat),
                new SqlParameter("@MaKho", ct.MaKho),
                new SqlParameter("@MaSanPham", ct.MaSanPham),
                new SqlParameter("@SoLuong", ct.SoLuong),
                new SqlParameter("@DonGia", ct.DonGia),
                new SqlParameter("@ChietKhau", ct.ChietKhau),
                new SqlParameter("@ThanhTien", ct.ThanhTien)
            };
            return DatabaseHelper.ExecuteNonQuery(query, parameters);
        }

        /// <summary>
        /// Xóa tất cả chi tiết của một phiếu xuất.
        /// </summary>
        public int DeleteBySoPhieu(string soPhieu)
        {
            string query = "DELETE FROM ChiTietHoaDonXuat WHERE SoPhieuXuat = @SoPhieuXuat";
            SqlParameter[] parameters = { new SqlParameter("@SoPhieuXuat", soPhieu) };
            return DatabaseHelper.ExecuteNonQuery(query, parameters);
        }
    }
}
