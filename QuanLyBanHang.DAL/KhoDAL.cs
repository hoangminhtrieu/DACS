using Microsoft.Data.SqlClient;
using QuanLyBanHang.DTO;
using System.Data;

namespace QuanLyBanHang.DAL
{
    public class KhoDAL
    {
        public DataTable GetAll()
        {
            string query = "SELECT MaKho, TenKho FROM Kho";
            return DatabaseHelper.ExecuteQuery(query);
        }

        public DataTable GetSanPhamTheoKho(string maKho)
        {
            string query = @"
                SELECT sp.MaSanPham, sp.TenSanPham, sp.DonViTinh, sp.DonGia,
                    sp.TonKhoBanDau
                    + ISNULL((SELECT SUM(ct.SoLuong) FROM ChiTietHoaDonNhap ct WHERE ct.MaSanPham = sp.MaSanPham AND ct.MaKho = @MaKho), 0)
                    - ISNULL((SELECT SUM(ct.SoLuong) FROM ChiTietHoaDonXuat ct
                              INNER JOIN HoaDonXuat h ON ct.SoPhieuXuat = h.SoPhieuXuat
                              WHERE ct.MaSanPham = sp.MaSanPham AND ct.MaKho = @MaKho AND h.TrangThai = N'Completed'), 0)
                    AS TonKho
                FROM SanPham sp
                WHERE sp.TonKhoBanDau > 0
                   OR EXISTS (SELECT 1 FROM ChiTietHoaDonNhap ct WHERE ct.MaSanPham = sp.MaSanPham AND ct.MaKho = @MaKho)
                ORDER BY sp.TenSanPham";
            SqlParameter[] parameters = { new SqlParameter("@MaKho", maKho) };
            return DatabaseHelper.ExecuteQuery(query, parameters);
        }

        public DataTable GetByMa(string maKho)
        {
            string query = "SELECT * FROM Kho WHERE MaKho = @MaKho";
            SqlParameter[] parameters = { new SqlParameter("@MaKho", maKho) };
            return DatabaseHelper.ExecuteQuery(query, parameters);
        }

        public int Insert(KhoDTO kho)
        {
            string query = "INSERT INTO Kho (MaKho, TenKho) VALUES (@MaKho, @TenKho)";
            SqlParameter[] parameters =
            {
                new SqlParameter("@MaKho", kho.MaKho),
                new SqlParameter("@TenKho", kho.TenKho)
            };
            return DatabaseHelper.ExecuteNonQuery(query, parameters);
        }

        public int Update(KhoDTO kho)
        {
            string query = "UPDATE Kho SET TenKho = @TenKho WHERE MaKho = @MaKho";
            SqlParameter[] parameters =
            {
                new SqlParameter("@MaKho", kho.MaKho),
                new SqlParameter("@TenKho", kho.TenKho)
            };
            return DatabaseHelper.ExecuteNonQuery(query, parameters);
        }

        public int Delete(string maKho)
        {
            string query = "DELETE FROM Kho WHERE MaKho = @MaKho";
            SqlParameter[] parameters = { new SqlParameter("@MaKho", maKho) };
            return DatabaseHelper.ExecuteNonQuery(query, parameters);
        }
    }
}
