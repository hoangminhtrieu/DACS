using QuanLyBanHang.DAL;
using QuanLyBanHang.Tests.Helpers;
using Microsoft.Data.SqlClient;
using Xunit;

namespace QuanLyBanHang.Tests.Database
{
    /// <summary>
    /// ===================================================================
    /// MODULE E — KIỂM THỬ TOÀN VẸN CSDL (Database Integrity Testing)
    /// ===================================================================
    /// 
    /// User Story US-DB-01: Là một QUẢN TRỊ VIÊN, tôi muốn CÁC RÀNG BUỘC KHÓA NGOẠI
    ///                       HOẠT ĐỘNG CHÍNH XÁC để ĐẢM BẢO TOÀN VẸN DỮ LIỆU.
    /// 
    /// User Story US-DB-02: Là một QUẢN TRỊ VIÊN, tôi muốn KHÔNG THỂ XÓA DỮ LIỆU CHA
    ///                       KHI CÒN DỮ LIỆU CON để NGĂN MẤT DỮ LIỆU.
    /// ===================================================================
    /// </summary>
    public class ForeignKeyConstraintTests : IDisposable
    {
        private readonly TestDatabaseHelper _dbHelper = new();

        #region FK-01: Verify tất cả Foreign Key constraints tồn tại trong DB

        /// <summary>
        /// TC-FK-01: Verify danh sách FK constraints trong DB khớp với thiết kế.
        /// </summary>
        [Fact]
        public void AllForeignKeys_ExistInDatabase()
        {
            if (!TestDatabaseHelper.IsDatabaseAvailable()) return;

            string query = @"
                SELECT 
                    fk.name AS FK_Name,
                    tp.name AS ParentTable,
                    cp.name AS ParentColumn,
                    tr.name AS ReferencedTable,
                    cr.name AS ReferencedColumn
                FROM sys.foreign_keys fk
                INNER JOIN sys.foreign_key_columns fkc ON fk.object_id = fkc.constraint_object_id
                INNER JOIN sys.tables tp ON fkc.parent_object_id = tp.object_id
                INNER JOIN sys.columns cp ON fkc.parent_object_id = cp.object_id AND fkc.parent_column_id = cp.column_id
                INNER JOIN sys.tables tr ON fkc.referenced_object_id = tr.object_id
                INNER JOIN sys.columns cr ON fkc.referenced_object_id = cr.object_id AND fkc.referenced_column_id = cr.column_id
                ORDER BY tp.name, fk.name";

            var dt = TestDatabaseHelper.ExecuteQuery(query);

            // Phải có ít nhất các FK sau:
            var expectedFKs = new[]
            {
                ("ChiTietHoaDonNhap", "HoaDonNhap"),    // FK_CTHDN_HoaDonNhap
                ("ChiTietHoaDonNhap", "Kho"),            // FK_CTHDN_Kho
                ("ChiTietHoaDonNhap", "SanPham"),        // FK_CTHDN_SanPham
                ("ChiTietHoaDonXuat", "HoaDonXuat"),     // FK_CTHDX_HoaDonXuat
                ("ChiTietHoaDonXuat", "Kho"),            // FK_CTHDX_Kho
                ("ChiTietHoaDonXuat", "SanPham"),        // FK_CTHDX_SanPham
                ("ChiTietTraHang", "TraHang"),            // FK_CTTH_TraHang
                ("ChiTietTraHang", "SanPham"),            // FK_CTTH_SanPham
                ("ChiTietTraHang", "Kho"),                // FK_CTTH_Kho
                ("HoaDonNhap", "NhaCungCap"),            // FK_HoaDonNhap_NhaCungCap
                ("HoaDonXuat", "KhachHang"),             // FK_HoaDonXuat_KhachHang
                ("TraHang", "HoaDonXuat"),               // FK_TraHang_HoaDonXuat
            };

            foreach (var (parentTable, refTable) in expectedFKs)
            {
                bool found = false;
                foreach (System.Data.DataRow row in dt.Rows)
                {
                    if (row["ParentTable"].ToString() == parentTable &&
                        row["ReferencedTable"].ToString() == refTable)
                    {
                        found = true;
                        break;
                    }
                }
                Assert.True(found, $"Thiếu FK: {parentTable} → {refTable}");
            }
        }

        #endregion

        #region FK-02: Không thể xóa SanPham khi có ChiTietHoaDonNhap

        /// <summary>
        /// TC-FK-02: Xóa SanPham có ChiTietHoaDonNhap → FK violation.
        /// </summary>
        [Fact]
        public void DeleteSanPham_WithChiTietHDN_ThrowsFKViolation()
        {
            if (!TestDatabaseHelper.IsDatabaseAvailable()) return;

            string testSP = "TEST_FK_SP02";
            string testPN = "TEST_FK_PN02";
            string testNCC = "TEST_FK_NCC02";

            try
            {
                _dbHelper.CreateTestSanPham(testSP, "SP FK Test 02", 10000m);
                _dbHelper.CreateTestNhaCungCap(testNCC, "NCC FK Test");

                // Tạo hóa đơn nhập tham chiếu SP
                TestDatabaseHelper.ExecuteNonQuery(
                    "INSERT INTO HoaDonNhap (SoPhieuNhap, MaNhaCungCap) VALUES (@PN, @NCC)",
                    new[] { new SqlParameter("@PN", testPN), new SqlParameter("@NCC", testNCC) });
                TestDatabaseHelper.ExecuteNonQuery(
                    "INSERT INTO ChiTietHoaDonNhap (SoPhieuNhap, MaKho, MaSanPham, SoLuong, DonGia, ThanhTien) VALUES (@PN, 'KHO01', @SP, 10, 10000, 100000)",
                    new[] { new SqlParameter("@PN", testPN), new SqlParameter("@SP", testSP) });

                // Act & Assert: Xóa SP phải fail
                Assert.ThrowsAny<Exception>(() =>
                    TestDatabaseHelper.ExecuteNonQuery("DELETE FROM SanPham WHERE MaSanPham = @SP",
                        new[] { new SqlParameter("@SP", testSP) })
                );
            }
            finally
            {
                TestDatabaseHelper.DeleteHoaDonNhapSafe(testPN);
            }
        }

        #endregion

        #region FK-03: Không thể xóa KhachHang khi có HoaDonXuat

        /// <summary>
        /// TC-FK-03: Xóa KhachHang có HoaDonXuat → FK violation.
        /// </summary>
        [Fact]
        public void DeleteKhachHang_WithHoaDonXuat_ThrowsFKViolation()
        {
            if (!TestDatabaseHelper.IsDatabaseAvailable()) return;

            string testKH = "TEST_FK_KH03";
            string testPX = "TEST_FK_PX03";

            try
            {
                _dbHelper.CreateTestKhachHang(testKH, "KH FK Test");

                TestDatabaseHelper.ExecuteNonQuery(
                    "INSERT INTO HoaDonXuat (SoPhieuXuat, MaKhachHang, TrangThai) VALUES (@PX, @KH, 'Completed')",
                    new[] { new SqlParameter("@PX", testPX), new SqlParameter("@KH", testKH) });

                // Act & Assert
                Assert.ThrowsAny<Exception>(() =>
                    TestDatabaseHelper.ExecuteNonQuery("DELETE FROM KhachHang WHERE MaKhachHang = @KH",
                        new[] { new SqlParameter("@KH", testKH) })
                );
            }
            finally
            {
                TestDatabaseHelper.DeleteHoaDonXuatSafe(testPX);
            }
        }

        #endregion

        #region FK-04: Không thể xóa NhaCungCap khi có HoaDonNhap

        /// <summary>
        /// TC-FK-04: Xóa NCC có HoaDonNhap → FK violation.
        /// </summary>
        [Fact]
        public void DeleteNhaCungCap_WithHoaDonNhap_ThrowsFKViolation()
        {
            if (!TestDatabaseHelper.IsDatabaseAvailable()) return;

            string testNCC = "TEST_FK_NCC04";
            string testPN = "TEST_FK_PN04";

            try
            {
                _dbHelper.CreateTestNhaCungCap(testNCC, "NCC FK Test 04");

                TestDatabaseHelper.ExecuteNonQuery(
                    "INSERT INTO HoaDonNhap (SoPhieuNhap, MaNhaCungCap) VALUES (@PN, @NCC)",
                    new[] { new SqlParameter("@PN", testPN), new SqlParameter("@NCC", testNCC) });

                Assert.ThrowsAny<Exception>(() =>
                    TestDatabaseHelper.ExecuteNonQuery("DELETE FROM NhaCungCap WHERE MaNhaCungCap = @NCC",
                        new[] { new SqlParameter("@NCC", testNCC) })
                );
            }
            finally
            {
                TestDatabaseHelper.DeleteHoaDonNhapSafe(testPN);
            }
        }

        #endregion

        #region FK-05: Không thể xóa Kho khi có chi tiết hóa đơn

        /// <summary>
        /// TC-FK-05: Xóa Kho khi có ChiTietHoaDonNhap → FK violation.
        /// </summary>
        [Fact]
        public void DeleteKho_WithChiTietHDN_ThrowsFKViolation()
        {
            if (!TestDatabaseHelper.IsDatabaseAvailable()) return;

            string testKho = "TEST_FK_KHO5";
            string testSP = "TEST_FK_SP05";
            string testNCC = "TEST_FK_NCC05";
            string testPN = "TEST_FK_PN05";

            try
            {
                _dbHelper.CreateTestKho(testKho, "Kho FK Test");
                _dbHelper.CreateTestSanPham(testSP, "SP FK 05", 5000m);
                _dbHelper.CreateTestNhaCungCap(testNCC, "NCC FK 05");

                TestDatabaseHelper.ExecuteNonQuery(
                    "INSERT INTO HoaDonNhap (SoPhieuNhap, MaNhaCungCap) VALUES (@PN, @NCC)",
                    new[] { new SqlParameter("@PN", testPN), new SqlParameter("@NCC", testNCC) });
                TestDatabaseHelper.ExecuteNonQuery(
                    "INSERT INTO ChiTietHoaDonNhap (SoPhieuNhap, MaKho, MaSanPham, SoLuong, DonGia, ThanhTien) VALUES (@PN, @KHO, @SP, 5, 5000, 25000)",
                    new[] { new SqlParameter("@PN", testPN), new SqlParameter("@KHO", testKho), new SqlParameter("@SP", testSP) });

                Assert.ThrowsAny<Exception>(() =>
                    TestDatabaseHelper.ExecuteNonQuery("DELETE FROM Kho WHERE MaKho = @KHO",
                        new[] { new SqlParameter("@KHO", testKho) })
                );
            }
            finally
            {
                TestDatabaseHelper.DeleteHoaDonNhapSafe(testPN);
            }
        }

        #endregion

        #region FK-06: Không thể xóa HoaDonXuat khi có TraHang

        /// <summary>
        /// TC-FK-06: Xóa HoaDonXuat khi có TraHang → FK violation.
        /// </summary>
        [Fact]
        public void DeleteHoaDonXuat_WithTraHang_ThrowsFKViolation()
        {
            if (!TestDatabaseHelper.IsDatabaseAvailable()) return;

            string testKH = "TEST_FK_KH06";
            string testPX = "TEST_FK_PX06";
            string testTH = "TEST_FK_TH06";

            try
            {
                _dbHelper.CreateTestKhachHang(testKH, "KH FK 06");

                TestDatabaseHelper.ExecuteNonQuery(
                    "INSERT INTO HoaDonXuat (SoPhieuXuat, MaKhachHang, TrangThai) VALUES (@PX, @KH, 'Completed')",
                    new[] { new SqlParameter("@PX", testPX), new SqlParameter("@KH", testKH) });

                TestDatabaseHelper.ExecuteNonQuery(
                    "INSERT INTO TraHang (MaTraHang, SoPhieuXuat, TongTienHoan) VALUES (@TH, @PX, 50000)",
                    new[] { new SqlParameter("@TH", testTH), new SqlParameter("@PX", testPX) });

                // Xóa HoaDonXuat trực tiếp (không qua DAL) phải fail
                Assert.ThrowsAny<Exception>(() =>
                    TestDatabaseHelper.ExecuteNonQuery("DELETE FROM HoaDonXuat WHERE SoPhieuXuat = @PX",
                        new[] { new SqlParameter("@PX", testPX) })
                );
            }
            finally
            {
                TestDatabaseHelper.ExecuteNonQuery("DELETE FROM TraHang WHERE MaTraHang = @TH", new[] { new SqlParameter("@TH", testTH) });
                TestDatabaseHelper.DeleteHoaDonXuatSafe(testPX);
            }
        }

        #endregion

        #region FK-07: Xóa đúng thứ tự FK → Thành công

        /// <summary>
        /// TC-FK-07: Xóa dữ liệu đúng thứ tự FK (con trước, cha sau) → Thành công.
        /// Thứ tự đúng: ChiTietTraHang → TraHang → ChiTietHoaDonXuat → HoaDonXuat
        /// </summary>
        [Fact]
        public void DeleteInCorrectFKOrder_Succeeds()
        {
            if (!TestDatabaseHelper.IsDatabaseAvailable()) return;

            string testKH = "TEST_FK_KH07";
            string testSP = "TEST_FK_SP07";
            string testPX = "TEST_FK_PX07";
            string testTH = "TEST_FK_TH07";

            try
            {
                _dbHelper.CreateTestKhachHang(testKH, "KH FK 07");
                _dbHelper.CreateTestSanPham(testSP, "SP FK 07", 10000m);

                // Tạo chuỗi: HoaDonXuat → ChiTietHoaDonXuat → TraHang → ChiTietTraHang
                TestDatabaseHelper.ExecuteNonQuery(
                    "INSERT INTO HoaDonXuat (SoPhieuXuat, MaKhachHang, TrangThai) VALUES (@PX, @KH, 'Completed')",
                    new[] { new SqlParameter("@PX", testPX), new SqlParameter("@KH", testKH) });
                TestDatabaseHelper.ExecuteNonQuery(
                    "INSERT INTO ChiTietHoaDonXuat (SoPhieuXuat, MaKho, MaSanPham, SoLuong, DonGia, ThanhTien) VALUES (@PX, 'KHO01', @SP, 5, 10000, 50000)",
                    new[] { new SqlParameter("@PX", testPX), new SqlParameter("@SP", testSP) });
                TestDatabaseHelper.ExecuteNonQuery(
                    "INSERT INTO TraHang (MaTraHang, SoPhieuXuat, TongTienHoan) VALUES (@TH, @PX, 20000)",
                    new[] { new SqlParameter("@TH", testTH), new SqlParameter("@PX", testPX) });
                TestDatabaseHelper.ExecuteNonQuery(
                    "INSERT INTO ChiTietTraHang (MaTraHang, MaSanPham, MaKho, SoLuong, DonGia, ThanhTien) VALUES (@TH, @SP, 'KHO01', 2, 10000, 20000)",
                    new[] { new SqlParameter("@TH", testTH), new SqlParameter("@SP", testSP) });

                // Act: Xóa theo đúng thứ tự FK
                // 1. ChiTietTraHang (lá)
                int r1 = TestDatabaseHelper.ExecuteNonQuery("DELETE FROM ChiTietTraHang WHERE MaTraHang = @TH",
                    new[] { new SqlParameter("@TH", testTH) });
                Assert.Equal(1, r1);

                // 2. TraHang
                int r2 = TestDatabaseHelper.ExecuteNonQuery("DELETE FROM TraHang WHERE MaTraHang = @TH",
                    new[] { new SqlParameter("@TH", testTH) });
                Assert.Equal(1, r2);

                // 3. ChiTietHoaDonXuat
                int r3 = TestDatabaseHelper.ExecuteNonQuery("DELETE FROM ChiTietHoaDonXuat WHERE SoPhieuXuat = @PX",
                    new[] { new SqlParameter("@PX", testPX) });
                Assert.Equal(1, r3);

                // 4. HoaDonXuat
                int r4 = TestDatabaseHelper.ExecuteNonQuery("DELETE FROM HoaDonXuat WHERE SoPhieuXuat = @PX",
                    new[] { new SqlParameter("@PX", testPX) });
                Assert.Equal(1, r4);
            }
            catch
            {
                // Cleanup nếu test fail
                TestDatabaseHelper.ExecuteNonQuery("DELETE FROM ChiTietTraHang WHERE MaTraHang = @TH", new[] { new SqlParameter("@TH", testTH) });
                TestDatabaseHelper.ExecuteNonQuery("DELETE FROM TraHang WHERE MaTraHang = @TH", new[] { new SqlParameter("@TH", testTH) });
                TestDatabaseHelper.DeleteHoaDonXuatSafe(testPX);
                throw;
            }
        }

        #endregion

        #region FK-08: Insert với FK không hợp lệ → Exception

        /// <summary>
        /// TC-FK-08: Insert HoaDonNhap với MaNhaCungCap không tồn tại → FK violation.
        /// </summary>
        [Fact]
        public void InsertHoaDonNhap_InvalidNCC_ThrowsFKViolation()
        {
            if (!TestDatabaseHelper.IsDatabaseAvailable()) return;

            Assert.ThrowsAny<Exception>(() =>
                TestDatabaseHelper.ExecuteNonQuery(
                    "INSERT INTO HoaDonNhap (SoPhieuNhap, MaNhaCungCap) VALUES ('TEST_FK_INV', 'NCC_NOT_EXIST')")
            );
        }

        /// <summary>
        /// TC-FK-09: Insert HoaDonXuat với MaKhachHang không tồn tại → FK violation.
        /// </summary>
        [Fact]
        public void InsertHoaDonXuat_InvalidKH_ThrowsFKViolation()
        {
            if (!TestDatabaseHelper.IsDatabaseAvailable()) return;

            Assert.ThrowsAny<Exception>(() =>
                TestDatabaseHelper.ExecuteNonQuery(
                    "INSERT INTO HoaDonXuat (SoPhieuXuat, MaKhachHang, TrangThai) VALUES ('TEST_FK_INV2', 'KH_NOT_EXIST', 'Completed')")
            );
        }

        /// <summary>
        /// TC-FK-10: Insert TraHang với SoPhieuXuat không tồn tại → FK violation.
        /// </summary>
        [Fact]
        public void InsertTraHang_InvalidSoPhieuXuat_ThrowsFKViolation()
        {
            if (!TestDatabaseHelper.IsDatabaseAvailable()) return;

            Assert.ThrowsAny<Exception>(() =>
                TestDatabaseHelper.ExecuteNonQuery(
                    "INSERT INTO TraHang (MaTraHang, SoPhieuXuat, TongTienHoan) VALUES ('TEST_FK_TH_INV', 'PX_NOT_EXIST', 0)")
            );
        }

        #endregion

        #region FK-09: Verify Primary Key constraints

        /// <summary>
        /// TC-FK-11: Verify tất cả bảng có Primary Key.
        /// </summary>
        [Fact]
        public void AllTables_HavePrimaryKeys()
        {
            if (!TestDatabaseHelper.IsDatabaseAvailable()) return;

            string query = @"
                SELECT t.name AS TableName
                FROM sys.tables t
                WHERE t.name NOT IN ('sysdiagrams')
                AND NOT EXISTS (
                    SELECT 1 FROM sys.indexes i
                    WHERE i.object_id = t.object_id AND i.is_primary_key = 1
                )";

            var dt = TestDatabaseHelper.ExecuteQuery(query);

            // Không được có bảng nào thiếu PK
            Assert.Equal(0, dt.Rows.Count);
        }

        #endregion

        #region FK-10: Verify constraint NOT NULL

        /// <summary>
        /// TC-FK-12: Verify không thể insert SanPham với TenSanPham = NULL.
        /// </summary>
        [Fact]
        public void InsertSanPham_NullTenSanPham_ThrowsException()
        {
            if (!TestDatabaseHelper.IsDatabaseAvailable()) return;

            Assert.ThrowsAny<Exception>(() =>
                TestDatabaseHelper.ExecuteNonQuery(
                    "INSERT INTO SanPham (MaSanPham, TenSanPham, DonGia) VALUES ('TEST_NULL_SP', NULL, 1000)")
            );
        }

        /// <summary>
        /// TC-FK-13: Verify không thể insert TaiKhoan với HoTen = NULL.
        /// </summary>
        [Fact]
        public void InsertTaiKhoan_NullHoTen_ThrowsException()
        {
            if (!TestDatabaseHelper.IsDatabaseAvailable()) return;

            Assert.ThrowsAny<Exception>(() =>
                TestDatabaseHelper.ExecuteNonQuery(
                    "INSERT INTO TaiKhoan (Username, Password, HoTen) VALUES ('TEST_NULL_TK', 'hash', NULL)")
            );
        }

        #endregion

        #region FK-11: Verify DEFAULT values

        /// <summary>
        /// TC-FK-14: Verify default TrangThai = 'Active' cho TaiKhoan.
        /// </summary>
        [Fact]
        public void TaiKhoan_DefaultTrangThai_IsActive()
        {
            if (!TestDatabaseHelper.IsDatabaseAvailable()) return;

            string testUser = "TEST_DEF_TK";
            try
            {
                TestDatabaseHelper.ExecuteNonQuery(
                    "INSERT INTO TaiKhoan (Username, Password, HoTen) VALUES (@U, 'hash', 'Test Default')",
                    new[] { new SqlParameter("@U", testUser) });

                var dt = TestDatabaseHelper.ExecuteQuery(
                    "SELECT TrangThai FROM TaiKhoan WHERE Username = @U",
                    new[] { new SqlParameter("@U", testUser) });

                Assert.Equal("Active", dt.Rows[0]["TrangThai"].ToString());
            }
            finally
            {
                TestDatabaseHelper.ExecuteNonQuery("DELETE FROM TaiKhoan WHERE Username = @U",
                    new[] { new SqlParameter("@U", testUser) });
            }
        }

        /// <summary>
        /// TC-FK-15: Verify default VaiTro = 'NhanVien' cho TaiKhoan.
        /// </summary>
        [Fact]
        public void TaiKhoan_DefaultVaiTro_IsNhanVien()
        {
            if (!TestDatabaseHelper.IsDatabaseAvailable()) return;

            string testUser = "TEST_DEF_VT";
            try
            {
                TestDatabaseHelper.ExecuteNonQuery(
                    "INSERT INTO TaiKhoan (Username, Password, HoTen) VALUES (@U, 'hash', 'Test VaiTro')",
                    new[] { new SqlParameter("@U", testUser) });

                var dt = TestDatabaseHelper.ExecuteQuery(
                    "SELECT VaiTro FROM TaiKhoan WHERE Username = @U",
                    new[] { new SqlParameter("@U", testUser) });

                Assert.Equal("NhanVien", dt.Rows[0]["VaiTro"].ToString());
            }
            finally
            {
                TestDatabaseHelper.ExecuteNonQuery("DELETE FROM TaiKhoan WHERE Username = @U",
                    new[] { new SqlParameter("@U", testUser) });
            }
        }

        #endregion

        public void Dispose() => _dbHelper.Dispose();
    }
}
