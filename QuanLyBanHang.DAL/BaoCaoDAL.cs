using Microsoft.Data.SqlClient;
using System.Data;

namespace QuanLyBanHang.DAL
{
    public class BaoCaoDAL
    {
        public DataTable BaoCaoTonKho(DateTime tuNgay, DateTime denNgay)
        {
            string query = @"
                SELECT k.MaKho, k.TenKho, sp.MaSanPham, sp.TenSanPham,
                    sp.TonKhoBanDau +
                    ISNULL((SELECT SUM(ct.SoLuong) FROM ChiTietHoaDonNhap ct
                            INNER JOIN HoaDonNhap h ON ct.SoPhieuNhap = h.SoPhieuNhap
                            WHERE ct.MaKho = k.MaKho AND ct.MaSanPham = sp.MaSanPham AND h.NgayTao < @TuNgay), 0)
                    - ISNULL((SELECT SUM(ct.SoLuong) FROM ChiTietHoaDonXuat ct
                            INNER JOIN HoaDonXuat h ON ct.SoPhieuXuat = h.SoPhieuXuat
                            WHERE ct.MaKho = k.MaKho AND ct.MaSanPham = sp.MaSanPham AND h.NgayTao < @TuNgay AND h.TrangThai = N'Completed'), 0)
                    AS TonDauKy,
                    ISNULL((SELECT SUM(ct.SoLuong) FROM ChiTietHoaDonNhap ct
                            INNER JOIN HoaDonNhap h ON ct.SoPhieuNhap = h.SoPhieuNhap
                            WHERE ct.MaKho = k.MaKho AND ct.MaSanPham = sp.MaSanPham AND h.NgayTao BETWEEN @TuNgay AND @DenNgay), 0) AS SoLuongNhap,
                    ISNULL((SELECT SUM(ct.SoLuong) FROM ChiTietHoaDonXuat ct
                            INNER JOIN HoaDonXuat h ON ct.SoPhieuXuat = h.SoPhieuXuat
                            WHERE ct.MaKho = k.MaKho AND ct.MaSanPham = sp.MaSanPham AND h.NgayTao BETWEEN @TuNgay AND @DenNgay AND h.TrangThai = N'Completed'), 0) AS SoLuongXuat,
                    sp.TonKhoBanDau +
                    ISNULL((SELECT SUM(ct.SoLuong) FROM ChiTietHoaDonNhap ct
                            INNER JOIN HoaDonNhap h ON ct.SoPhieuNhap = h.SoPhieuNhap
                            WHERE ct.MaKho = k.MaKho AND ct.MaSanPham = sp.MaSanPham AND h.NgayTao <= @DenNgay), 0)
                    - ISNULL((SELECT SUM(ct.SoLuong) FROM ChiTietHoaDonXuat ct
                            INNER JOIN HoaDonXuat h ON ct.SoPhieuXuat = h.SoPhieuXuat
                            WHERE ct.MaKho = k.MaKho AND ct.MaSanPham = sp.MaSanPham AND h.NgayTao <= @DenNgay AND h.TrangThai = N'Completed'), 0)
                    AS TonCuoiKy,
                    sp.DonGia,
                    (sp.TonKhoBanDau +
                    ISNULL((SELECT SUM(ct.SoLuong) FROM ChiTietHoaDonNhap ct
                            INNER JOIN HoaDonNhap h ON ct.SoPhieuNhap = h.SoPhieuNhap
                            WHERE ct.MaKho = k.MaKho AND ct.MaSanPham = sp.MaSanPham AND h.NgayTao <= @DenNgay), 0)
                    - ISNULL((SELECT SUM(ct.SoLuong) FROM ChiTietHoaDonXuat ct
                            INNER JOIN HoaDonXuat h ON ct.SoPhieuXuat = h.SoPhieuXuat
                            WHERE ct.MaKho = k.MaKho AND ct.MaSanPham = sp.MaSanPham AND h.NgayTao <= @DenNgay AND h.TrangThai = N'Completed'), 0))
                    * sp.DonGia AS GiaTriTon
                FROM Kho k CROSS JOIN SanPham sp ORDER BY k.MaKho, sp.MaSanPham";
            SqlParameter[] parameters = { new SqlParameter("@TuNgay", tuNgay), new SqlParameter("@DenNgay", denNgay) };
            return DatabaseHelper.ExecuteQuery(query, parameters);
        }

        public DataTable DoanhThuTheoNgay(DateTime tuNgay, DateTime denNgay)
        {
            string query = @"
                SELECT CAST(h.NgayTao AS DATE) AS Ngay, COUNT(DISTINCT h.SoPhieuXuat) AS SoHoaDon,
                       SUM(ct.ThanhTien) AS TongTienHang, SUM(h.Thue) AS TongThue,
                       SUM(h.GiamGia) AS TongGiamGia,
                       SUM(ct.ThanhTien) + SUM(h.Thue) - SUM(h.GiamGia) AS DoanhThu
                FROM HoaDonXuat h
                INNER JOIN ChiTietHoaDonXuat ct ON h.SoPhieuXuat = ct.SoPhieuXuat
                WHERE h.NgayTao BETWEEN @TuNgay AND @DenNgay AND h.TrangThai = N'Completed'
                GROUP BY CAST(h.NgayTao AS DATE)
                ORDER BY Ngay DESC";
            SqlParameter[] parameters = { new SqlParameter("@TuNgay", tuNgay), new SqlParameter("@DenNgay", denNgay) };
            return DatabaseHelper.ExecuteQuery(query, parameters);
        }

        public DataTable DoanhThuTheoThang(int nam)
        {
            string query = @"
                SELECT MONTH(h.NgayTao) AS Thang, COUNT(DISTINCT h.SoPhieuXuat) AS SoHoaDon,
                       SUM(ct.ThanhTien) AS TongTienHang,
                       SUM(ct.ThanhTien) + SUM(h.Thue) - SUM(h.GiamGia) AS DoanhThu
                FROM HoaDonXuat h
                INNER JOIN ChiTietHoaDonXuat ct ON h.SoPhieuXuat = ct.SoPhieuXuat
                WHERE YEAR(h.NgayTao) = @Nam AND h.TrangThai = N'Completed'
                GROUP BY MONTH(h.NgayTao)
                ORDER BY Thang";
            SqlParameter[] parameters = { new SqlParameter("@Nam", nam) };
            return DatabaseHelper.ExecuteQuery(query, parameters);
        }

        public DataTable GetDashboardStats()
        {
            string query = @"
                SELECT
                    (SELECT COUNT(*) FROM SanPham) AS TongSanPham,
                    (SELECT COUNT(*) FROM KhachHang) AS TongKhachHang,
                    (SELECT COUNT(*) FROM NhaCungCap) AS TongNhaCungCap,
                    (SELECT COUNT(*) FROM HoaDonXuat WHERE TrangThai = N'Completed') AS TongHoaDonXuat,
                    (SELECT COUNT(*) FROM HoaDonNhap) AS TongHoaDonNhap,
                    (SELECT ISNULL(SUM(ct.ThanhTien), 0) FROM ChiTietHoaDonXuat ct
                     INNER JOIN HoaDonXuat h ON ct.SoPhieuXuat = h.SoPhieuXuat WHERE h.TrangThai = N'Completed') AS TongDoanhThu";
            return DatabaseHelper.ExecuteQuery(query);
        }

        public void BackupDatabase(string backupPath)
        {
            string query = $"BACKUP DATABASE QuanLyBanHang TO DISK = @BackupPath WITH FORMAT, INIT";
            SqlParameter[] parameters = { new SqlParameter("@BackupPath", backupPath) };
            DatabaseHelper.ExecuteNonQuery(query, parameters);
        }

        public void RestoreDatabase(string backupPath)
        {
            // Phải đóng tất cả kết nối trước khi restore
            string querySingle = "ALTER DATABASE QuanLyBanHang SET SINGLE_USER WITH ROLLBACK IMMEDIATE";
            string queryRestore = $"RESTORE DATABASE QuanLyBanHang FROM DISK = @BackupPath WITH REPLACE";
            string queryMulti = "ALTER DATABASE QuanLyBanHang SET MULTI_USER";

            // Cần kết nối tới master để restore
            string masterConn = DatabaseHelper.ConnectionString.Replace("QuanLyBanHang", "master");
            using (var conn = new SqlConnection(masterConn))
            {
                conn.Open();
                using (var cmd = new SqlCommand(querySingle, conn)) cmd.ExecuteNonQuery();
                using (var cmd = new SqlCommand(queryRestore, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@BackupPath", backupPath));
                    cmd.CommandTimeout = 120;
                    cmd.ExecuteNonQuery();
                }
                using (var cmd = new SqlCommand(queryMulti, conn)) cmd.ExecuteNonQuery();
            }
        }
    }
}
