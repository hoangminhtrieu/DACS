using System;
using Microsoft.Data.SqlClient;
using BCrypt.Net;

class Program
{
    static void Main()
    {
        const string connString = "Server=.\\SQLEXPRESS;Database=QuanLyBanHang;Trusted_Connection=True;TrustServerCertificate=True;";
        
        try
        {
            using var conn = new SqlConnection(connString);
            conn.Open();

            string hAdmin = BCrypt.Net.BCrypt.HashPassword("admin123");
            string hUser = BCrypt.Net.BCrypt.HashPassword("user123");

            Console.WriteLine($"[INFO] Admin Hash: {hAdmin}");
            Console.WriteLine($"[INFO] User Hash: {hUser}");

            const string sql = @"
                UPDATE TaiKhoan SET Password = @p1 WHERE Username = 'admin';
                UPDATE TaiKhoan SET Password = @p2 WHERE Username = 'user';";

            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@p1", hAdmin);
            cmd.Parameters.AddWithValue("@p2", hUser);
            
            int rows = cmd.ExecuteNonQuery();
            Console.WriteLine($"[SUCCESS] Updated {rows} rows in database.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[ERROR] {ex.Message}");
        }
    }
}
