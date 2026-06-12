using Microsoft.Data.SqlClient;
using System.Data;

namespace QuanLyBanHang.DAL
{
    /// <summary>
    /// Lớp tiện ích kết nối và thao tác CSDL SQL Server.
    /// Tất cả các DAL khác sẽ gọi qua lớp này.
    /// </summary>
    public static class DatabaseHelper
    {
        // Connection string được đọc từ App.config
        private static string _connectionString = 
            System.Configuration.ConfigurationManager.ConnectionStrings["DefaultConnection"]?.ConnectionString 
            ?? @"Server=.\SQLEXPRESS;Database=QuanLyBanHang;Trusted_Connection=True;TrustServerCertificate=True;";

        public static string ConnectionString
        {
            get => _connectionString;
            set => _connectionString = value;
        }

        /// <summary>
        /// Thực thi câu lệnh SELECT, trả về DataTable.
        /// </summary>
        public static DataTable ExecuteQuery(string query, SqlParameter[]? parameters = null)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);

                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            return dt;
        }

        /// <summary>
        /// Thực thi câu lệnh INSERT, UPDATE, DELETE. Trả về số dòng bị ảnh hưởng.
        /// </summary>
        public static int ExecuteNonQuery(string query, SqlParameter[]? parameters = null)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);

                    return cmd.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// Thực thi câu lệnh và trả về giá trị đầu tiên (scalar).
        /// </summary>
        public static object? ExecuteScalar(string query, SqlParameter[]? parameters = null)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);

                    return cmd.ExecuteScalar();
                }
            }
        }

        /// <summary>
        /// Kiểm tra kết nối tới SQL Server.
        /// </summary>
        public static bool TestConnection()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Khởi tạo và cập nhật schema CSDL cho V3.1 (Thêm Danh Mục)
        /// </summary>
        public static void InitUpdate_V3_1()
        {
            try
            {
                string script = @"
                    IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'DanhMuc')
                    BEGIN
                        CREATE TABLE DanhMuc (
                            MaDanhMuc NVARCHAR(20) NOT NULL PRIMARY KEY,
                            TenDanhMuc NVARCHAR(100) NOT NULL
                        );
                        INSERT INTO DanhMuc VALUES ('DM00', N'Chưa phân loại');
                    END

                    IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('SanPham') AND name = 'MaDanhMuc')
                    BEGIN
                        ALTER TABLE SanPham ADD MaDanhMuc NVARCHAR(20) NULL;
                        EXEC('UPDATE SanPham SET MaDanhMuc = ''DM00'' WHERE MaDanhMuc IS NULL');
                        ALTER TABLE SanPham ADD CONSTRAINT FK_SanPham_DanhMuc FOREIGN KEY (MaDanhMuc) REFERENCES DanhMuc(MaDanhMuc);
                    END
                ";
                ExecuteNonQuery(script);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Loi cap nhat CSDL V3.1: " + ex.Message);
            }
        }
    }
}
