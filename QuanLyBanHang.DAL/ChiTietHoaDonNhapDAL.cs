using Microsoft.Data.SqlClient;
using QuanLyBanHang.DTO;
using System.Data;

namespace QuanLyBanHang.DAL
{
    public class ChiTietHoaDonNhapDAL
    {
        /// <summary>
        /// Lấy danh sách chi tiết theo Số phiếu nhập.
        /// </summary>
        public DataTable GetBySoPhieu(string soPhieu)
        {
            string query = @"SELECT ct.SoPhieuNhap, ct.MaKho, k.TenKho, ct.MaSanPham, sp.TenSanPham,
                             ct.SoLuong, ct.DonGia, ct.ChietKhau, ct.ThanhTien
                             FROM ChiTietHoaDonNhap ct
                             INNER JOIN Kho k ON ct.MaKho = k.MaKho
                             INNER JOIN SanPham sp ON ct.MaSanPham = sp.MaSanPham
                             WHERE ct.SoPhieuNhap = @SoPhieuNhap";
            SqlParameter[] parameters = { new SqlParameter("@SoPhieuNhap", soPhieu) };
            return DatabaseHelper.ExecuteQuery(query, parameters);
        }

        /// <summary>
        /// Thêm một dòng chi tiết hóa đơn nhập.
        /// </summary>
        public int Insert(ChiTietHoaDonNhapDTO ct)
        {
            string query = @"INSERT INTO ChiTietHoaDonNhap (SoPhieuNhap, MaKho, MaSanPham, SoLuong, DonGia, ChietKhau, ThanhTien)
                             VALUES (@SoPhieuNhap, @MaKho, @MaSanPham, @SoLuong, @DonGia, @ChietKhau, @ThanhTien)";
            SqlParameter[] parameters =
            {
                new SqlParameter("@SoPhieuNhap", ct.SoPhieuNhap),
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
        /// Xóa tất cả chi tiết của một phiếu nhập (dùng khi cập nhật lại hóa đơn).
        /// </summary>
        public int DeleteBySoPhieu(string soPhieu)
        {
            string query = "DELETE FROM ChiTietHoaDonNhap WHERE SoPhieuNhap = @SoPhieuNhap";
            SqlParameter[] parameters = { new SqlParameter("@SoPhieuNhap", soPhieu) };
            return DatabaseHelper.ExecuteNonQuery(query, parameters);
        }
    }
}
