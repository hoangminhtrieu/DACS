using Microsoft.Data.SqlClient;
using QuanLyBanHang.DTO;
using System.Data;

namespace QuanLyBanHang.DAL
{
    public class SanPhamDAL
    {
        public DataTable GetAll()
        {
            string query = "SELECT sp.MaSanPham, sp.TenSanPham, sp.MaDanhMuc, dm.TenDanhMuc, sp.MaVach, sp.DonViTinh, sp.DonGia, sp.TonKhoBanDau, sp.MucTonToiThieu, sp.NgayTao FROM SanPham sp LEFT JOIN DanhMuc dm ON sp.MaDanhMuc = dm.MaDanhMuc ORDER BY sp.NgayTao DESC";
            return DatabaseHelper.ExecuteQuery(query);
        }

        /// <summary>
        /// Lấy danh sách SP kèm tồn kho hiện tại (tính từ nhập/xuất thực tế).
        /// </summary>
        public DataTable GetAllVoiTon()
        {
            string query = @"
                SELECT sp.MaSanPham, sp.TenSanPham, sp.DonViTinh, sp.DonGia,
                    sp.TonKhoBanDau
                    + ISNULL((SELECT SUM(ct.SoLuong) FROM ChiTietHoaDonNhap ct WHERE ct.MaSanPham = sp.MaSanPham), 0)
                    - ISNULL((SELECT SUM(ct.SoLuong) FROM ChiTietHoaDonXuat ct
                              INNER JOIN HoaDonXuat h ON ct.SoPhieuXuat = h.SoPhieuXuat
                              WHERE ct.MaSanPham = sp.MaSanPham AND h.TrangThai = N'Completed'), 0)
                    AS TonHienTai
                FROM SanPham sp
                ORDER BY sp.TenSanPham";
            return DatabaseHelper.ExecuteQuery(query);
        }

        public DataTable GetByMa(string maSP)
        {
            string query = "SELECT * FROM SanPham WHERE MaSanPham = @MaSanPham";
            SqlParameter[] parameters = { new SqlParameter("@MaSanPham", maSP) };
            return DatabaseHelper.ExecuteQuery(query, parameters);
        }

        public DataTable GetByMaVach(string maVach)
        {
            string query = "SELECT * FROM SanPham WHERE MaVach = @MaVach";
            SqlParameter[] parameters = { new SqlParameter("@MaVach", maVach) };
            return DatabaseHelper.ExecuteQuery(query, parameters);
        }

        public DataTable Search(string keyword)
        {
            string query = "SELECT sp.MaSanPham, sp.TenSanPham, sp.MaDanhMuc, dm.TenDanhMuc, sp.MaVach, sp.DonViTinh, sp.DonGia, sp.TonKhoBanDau, sp.MucTonToiThieu, sp.NgayTao FROM SanPham sp LEFT JOIN DanhMuc dm ON sp.MaDanhMuc = dm.MaDanhMuc WHERE sp.TenSanPham LIKE @Keyword OR sp.MaSanPham LIKE @Keyword OR sp.MaVach LIKE @Keyword";
            SqlParameter[] parameters = { new SqlParameter("@Keyword", $"%{keyword}%") };
            return DatabaseHelper.ExecuteQuery(query, parameters);
        }

        /// <summary>
        /// Lấy danh sách SP sắp hết hàng (tồn kho hiện tại <= MucTonToiThieu).
        /// </summary>
        public DataTable GetCanhBaoHetHang()
        {
            string query = @"
                WITH ProductStock AS (
                    SELECT sp.MaSanPham, sp.TenSanPham, sp.MucTonToiThieu,
                        sp.TonKhoBanDau +
                        ISNULL((SELECT SUM(ct.SoLuong) FROM ChiTietHoaDonNhap ct WHERE ct.MaSanPham = sp.MaSanPham), 0) -
                        ISNULL((SELECT SUM(ct.SoLuong) FROM ChiTietHoaDonXuat ct
                                INNER JOIN HoaDonXuat h ON ct.SoPhieuXuat = h.SoPhieuXuat
                                WHERE ct.MaSanPham = sp.MaSanPham AND h.TrangThai = N'Completed'), 0)
                        AS TonHienTai
                    FROM SanPham sp
                )
                SELECT * FROM ProductStock WHERE TonHienTai <= MucTonToiThieu";
            return DatabaseHelper.ExecuteQuery(query);
        }

        public int Insert(SanPhamDTO sp)
        {
            string query = @"INSERT INTO SanPham (MaSanPham, TenSanPham, MaDanhMuc, MaVach, DonViTinh, DonGia, TonKhoBanDau, MucTonToiThieu, NgayTao)
                             VALUES (@MaSanPham, @TenSanPham, @MaDanhMuc, @MaVach, @DonViTinh, @DonGia, @TonKhoBanDau, @MucTonToiThieu, @NgayTao)";
            SqlParameter[] parameters =
            {
                new SqlParameter("@MaSanPham", sp.MaSanPham),
                new SqlParameter("@TenSanPham", sp.TenSanPham),
                new SqlParameter("@MaVach", (object?)sp.MaVach ?? DBNull.Value),
                new SqlParameter("@MaDanhMuc", (object?)sp.MaDanhMuc ?? DBNull.Value),
                new SqlParameter("@DonViTinh", (object?)sp.DonViTinh ?? DBNull.Value),
                new SqlParameter("@DonGia", sp.DonGia),
                new SqlParameter("@TonKhoBanDau", sp.TonKhoBanDau),
                new SqlParameter("@MucTonToiThieu", sp.MucTonToiThieu),
                new SqlParameter("@NgayTao", sp.NgayTao)
            };
            return DatabaseHelper.ExecuteNonQuery(query, parameters);
        }

        public int Update(SanPhamDTO sp)
        {
            string query = @"UPDATE SanPham SET TenSanPham = @TenSanPham, MaDanhMuc = @MaDanhMuc, MaVach = @MaVach, DonViTinh = @DonViTinh,
                             DonGia = @DonGia, TonKhoBanDau = @TonKhoBanDau, MucTonToiThieu = @MucTonToiThieu
                             WHERE MaSanPham = @MaSanPham";
            SqlParameter[] parameters =
            {
                new SqlParameter("@MaSanPham", sp.MaSanPham),
                new SqlParameter("@TenSanPham", sp.TenSanPham),
                new SqlParameter("@MaDanhMuc", (object?)sp.MaDanhMuc ?? DBNull.Value),
                new SqlParameter("@MaVach", (object?)sp.MaVach ?? DBNull.Value),
                new SqlParameter("@DonViTinh", (object?)sp.DonViTinh ?? DBNull.Value),
                new SqlParameter("@DonGia", sp.DonGia),
                new SqlParameter("@TonKhoBanDau", sp.TonKhoBanDau),
                new SqlParameter("@MucTonToiThieu", sp.MucTonToiThieu)
            };
            return DatabaseHelper.ExecuteNonQuery(query, parameters);
        }

        public int Delete(string maSP)
        {
            string query = "DELETE FROM SanPham WHERE MaSanPham = @MaSanPham";
            SqlParameter[] parameters = { new SqlParameter("@MaSanPham", maSP) };
            return DatabaseHelper.ExecuteNonQuery(query, parameters);
        }
    }
}
