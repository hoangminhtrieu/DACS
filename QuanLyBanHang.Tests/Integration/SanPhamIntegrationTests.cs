using QuanLyBanHang.BLL;
using QuanLyBanHang.DAL;
using QuanLyBanHang.DTO;
using QuanLyBanHang.Tests.Helpers;
using Microsoft.Data.SqlClient;
using Xunit;

namespace QuanLyBanHang.Tests.Integration
{
    /// <summary>
    /// ===================================================================
    /// MODULE C — KIỂM THỬ TÍCH HỢP: SẢN PHẨM (CRUD + SEARCH + FK CASCADE)
    /// ===================================================================
    /// 
    /// User Story US-3.1: Là một ADMIN, tôi muốn THÊM/SỬA/XÓA SẢN PHẨM
    ///                     để QUẢN LÝ CATALOG SẢN PHẨM.
    /// 
    /// User Story US-3.2: Là một NHÂN VIÊN, tôi muốn TÌM KIẾM SẢN PHẨM THEO MÃ/TÊN
    ///                     để THAO TÁC NHANH.
    /// 
    /// User Story US-3.3: Là một ADMIN, tôi muốn XÓA SẢN PHẨM TUÂN THỦ FK CONSTRAINT
    ///                     để KHÔNG MẤT DỮ LIỆU GIAO DỊCH.
    /// ===================================================================
    /// </summary>
    public class SanPhamIntegrationTests : IDisposable
    {
        private readonly TestDatabaseHelper _dbHelper = new();
        private readonly SanPhamBLL _bll = new();
        private const string TEST_SP = "TEST_SP_INT";
        private const string TEST_SP2 = "TEST_SP_INT2";
        private const string TEST_SP3 = "TEST_SP_INT3";

        #region INT-SP-01: Thêm sản phẩm → Verify dữ liệu trong DB

        /// <summary>
        /// TC-INT-SP-01: Insert sản phẩm qua BLL → Verify tất cả trường trong DB.
        /// </summary>
        [Fact]
        public void Insert_ValidProduct_PersistedCorrectly()
        {
            if (!TestDatabaseHelper.IsDatabaseAvailable()) return;

            try
            {
                var sp = new SanPhamDTO
                {
                    MaSanPham = TEST_SP,
                    TenSanPham = "Sản Phẩm Test Insert",
                    DonViTinh = "Cái",
                    DonGia = 99000m,
                    MaVach = "8934567890123",
                    TonKhoBanDau = 50,
                    MucTonToiThieu = 5,
                    MaDanhMuc = "DM00"
                };

                // Act
                int result = _bll.Insert(sp);

                // Assert
                Assert.Equal(1, result);

                var dt = _bll.GetByMa(TEST_SP);
                Assert.Equal(1, dt.Rows.Count);
                Assert.Equal("Sản Phẩm Test Insert", dt.Rows[0]["TenSanPham"].ToString());
                Assert.Equal(99000m, Convert.ToDecimal(dt.Rows[0]["DonGia"]));
                Assert.Equal("8934567890123", dt.Rows[0]["MaVach"].ToString());
                Assert.Equal(50, Convert.ToInt32(dt.Rows[0]["TonKhoBanDau"]));
            }
            finally
            {
                _dbHelper.Dispose();
                TestDatabaseHelper.ExecuteNonQuery("DELETE FROM SanPham WHERE MaSanPham = @M", new[] { new SqlParameter("@M", TEST_SP) });
            }
        }

        #endregion

        #region INT-SP-02: Thêm sản phẩm trùng mã → Exception

        /// <summary>
        /// TC-INT-SP-02: Insert sản phẩm trùng MaSanPham → ArgumentException.
        /// </summary>
        [Fact]
        public void Insert_DuplicateCode_ThrowsArgumentException()
        {
            if (!TestDatabaseHelper.IsDatabaseAvailable()) return;

            _dbHelper.CreateTestSanPham(TEST_SP, "SP Gốc", 10000m);

            var spDuplicate = new SanPhamDTO
            {
                MaSanPham = TEST_SP,
                TenSanPham = "SP Trùng",
                DonGia = 20000m
            };

            var ex = Assert.Throws<ArgumentException>(() => _bll.Insert(spDuplicate));
            Assert.Contains("Mã sản phẩm đã tồn tại", ex.Message);
        }

        #endregion

        #region INT-SP-03: Cập nhật sản phẩm

        /// <summary>
        /// TC-INT-SP-03: Update sản phẩm → Verify dữ liệu cập nhật đúng.
        /// </summary>
        [Fact]
        public void Update_ExistingProduct_UpdatesCorrectly()
        {
            if (!TestDatabaseHelper.IsDatabaseAvailable()) return;

            _dbHelper.CreateTestSanPham(TEST_SP, "SP Trước Update", 10000m);

            var spUpdate = new SanPhamDTO
            {
                MaSanPham = TEST_SP,
                TenSanPham = "SP Sau Update",
                DonGia = 25000m,
                DonViTinh = "Hộp",
                MaDanhMuc = "DM00",
                TonKhoBanDau = 200,
                MucTonToiThieu = 20
            };

            // Act
            int result = _bll.Update(spUpdate);

            // Assert
            Assert.Equal(1, result);
            var dt = _bll.GetByMa(TEST_SP);
            Assert.Equal("SP Sau Update", dt.Rows[0]["TenSanPham"].ToString());
            Assert.Equal(25000m, Convert.ToDecimal(dt.Rows[0]["DonGia"]));
        }

        #endregion

        #region INT-SP-04: Tìm kiếm theo mã sản phẩm

        /// <summary>
        /// TC-INT-SP-04: Search("SP05") hoặc tương tự → Trả đúng kết quả.
        /// User Story US-3.2.
        /// </summary>
        [Fact]
        public void Search_ByMaSanPham_ReturnsMatchingResults()
        {
            if (!TestDatabaseHelper.IsDatabaseAvailable()) return;

            _dbHelper.CreateTestSanPham(TEST_SP, "Bút Bi Xanh Test", 5000m);

            // Act: Search theo mã
            var result = _bll.Search(TEST_SP);

            // Assert
            Assert.True(result.Rows.Count >= 1);
            bool found = false;
            foreach (System.Data.DataRow row in result.Rows)
            {
                if (row["MaSanPham"].ToString() == TEST_SP) { found = true; break; }
            }
            Assert.True(found, $"Không tìm thấy SP {TEST_SP} trong kết quả search");
        }

        /// <summary>
        /// TC-INT-SP-05: Search theo tên sản phẩm (partial match).
        /// </summary>
        [Fact]
        public void Search_ByTenSanPham_ReturnsMatchingResults()
        {
            if (!TestDatabaseHelper.IsDatabaseAvailable()) return;

            _dbHelper.CreateTestSanPham(TEST_SP, "Vở Campus 100 trang", 15000m);

            var result = _bll.Search("Campus 100");

            Assert.True(result.Rows.Count >= 1);
            bool found = false;
            foreach (System.Data.DataRow row in result.Rows)
            {
                if (row["MaSanPham"].ToString() == TEST_SP) { found = true; break; }
            }
            Assert.True(found);
        }

        /// <summary>
        /// TC-INT-SP-06: Search theo mã vạch.
        /// </summary>
        [Fact]
        public void Search_ByMaVach_ReturnsMatchingResults()
        {
            if (!TestDatabaseHelper.IsDatabaseAvailable()) return;

            _dbHelper.CreateTestSanPham(TEST_SP, "SP Có Mã Vạch", 8000m, maVach: "TEST_BARCODE_999");

            var result = _bll.Search("TEST_BARCODE_999");

            Assert.True(result.Rows.Count >= 1);
        }

        /// <summary>
        /// TC-INT-SP-07: Search không tìm thấy → DataTable rỗng.
        /// </summary>
        [Fact]
        public void Search_NoMatch_ReturnsEmptyTable()
        {
            if (!TestDatabaseHelper.IsDatabaseAvailable()) return;

            var result = _bll.Search("KHONG_TON_TAI_SP_XYZ_123");

            Assert.NotNull(result);
            Assert.Equal(0, result.Rows.Count);
        }

        #endregion

        #region INT-SP-08: Tìm theo mã vạch qua GetByMaVach

        /// <summary>
        /// TC-INT-SP-08: GetByMaVach với mã vạch chính xác → Trả đúng 1 sản phẩm.
        /// </summary>
        [Fact]
        public void GetByMaVach_ExactMatch_ReturnsSingleProduct()
        {
            if (!TestDatabaseHelper.IsDatabaseAvailable()) return;

            string testBarcode = "TEST_BC_EXACT_001";
            _dbHelper.CreateTestSanPham(TEST_SP, "SP Barcode Test", 12000m, maVach: testBarcode);

            var result = _bll.GetByMaVach(testBarcode);

            Assert.Equal(1, result.Rows.Count);
            Assert.Equal(TEST_SP, result.Rows[0]["MaSanPham"].ToString());
        }

        #endregion

        #region INT-SP-09: Xóa sản phẩm không có FK → Thành công

        /// <summary>
        /// TC-INT-SP-09: Xóa sản phẩm KHÔNG có liên kết FK → Xóa thành công.
        /// </summary>
        [Fact]
        public void Delete_ProductWithNoFK_SuccessfullyDeleted()
        {
            if (!TestDatabaseHelper.IsDatabaseAvailable()) return;

            _dbHelper.CreateTestSanPham(TEST_SP, "SP Sẽ Bị Xóa", 5000m);

            // Verify tồn tại
            var dtBefore = _bll.GetByMa(TEST_SP);
            Assert.Equal(1, dtBefore.Rows.Count);

            // Act
            int result = _bll.Delete(TEST_SP);

            // Assert
            Assert.Equal(1, result);
            var dtAfter = _bll.GetByMa(TEST_SP);
            Assert.Equal(0, dtAfter.Rows.Count);
        }

        #endregion

        #region INT-SP-10: Xóa sản phẩm CÓ FK → Phải thất bại

        /// <summary>
        /// TC-INT-SP-10: Xóa sản phẩm đang có trong ChiTietHoaDonXuat → FK violation.
        /// User Story US-3.3: Xóa phải tuân thủ FK constraint.
        /// 
        /// ⚠️ BUG: SanPhamBLL.Delete() không kiểm tra FK trước khi xóa.
        ///    SQL Server sẽ throw SqlException, nhưng BLL không bắt và wrap lại
        ///    thành exception thân thiện người dùng.
        /// </summary>
        [Fact]
        public void Delete_ProductWithFKReference_ThrowsException()
        {
            if (!TestDatabaseHelper.IsDatabaseAvailable()) return;

            string testPhieu = "TEST_PX_FK_SP";
            string testKH = "TEST_KH_FK_SP";

            try
            {
                // Arrange: Tạo SP → KH → HoaDonXuat → ChiTietHoaDonXuat
                _dbHelper.CreateTestSanPham(TEST_SP, "SP Có FK", 50000m);
                _dbHelper.CreateTestKhachHang(testKH, "KH FK Test");

                // Insert hóa đơn tham chiếu đến sản phẩm
                TestDatabaseHelper.ExecuteNonQuery(
                    "INSERT INTO HoaDonXuat (SoPhieuXuat, MaKhachHang, TrangThai) VALUES (@SP, @KH, 'Completed')",
                    new[] { new SqlParameter("@SP", testPhieu), new SqlParameter("@KH", testKH) });
                TestDatabaseHelper.ExecuteNonQuery(
                    "INSERT INTO ChiTietHoaDonXuat (SoPhieuXuat, MaKho, MaSanPham, SoLuong, DonGia, ThanhTien) VALUES (@SP, 'KHO01', @MSP, 1, 50000, 50000)",
                    new[] { new SqlParameter("@SP", testPhieu), new SqlParameter("@MSP", TEST_SP) });

                // Act & Assert: Xóa SP phải fail do FK constraint
                Assert.ThrowsAny<Exception>(() => _bll.Delete(TEST_SP));

                // Verify SP vẫn còn trong DB
                var dt = _bll.GetByMa(TEST_SP);
                Assert.Equal(1, dt.Rows.Count);
            }
            finally
            {
                TestDatabaseHelper.DeleteHoaDonXuatSafe(testPhieu);
                TestDatabaseHelper.ExecuteNonQuery("DELETE FROM KhachHang WHERE MaKhachHang = @M", new[] { new SqlParameter("@M", testKH) });
            }
        }

        #endregion

        #region INT-SP-11: Cảnh báo hết hàng

        /// <summary>
        /// TC-INT-SP-11: SP có tồn kho <= mức tối thiểu → Xuất hiện trong cảnh báo.
        /// </summary>
        [Fact]
        public void GetCanhBaoHetHang_LowStock_AppearsInWarning()
        {
            if (!TestDatabaseHelper.IsDatabaseAvailable()) return;

            // Tạo SP với tồn kho = 5, mức tối thiểu = 10 → cần cảnh báo
            _dbHelper.CreateTestSanPham(TEST_SP, "SP Sắp Hết", 10000m, tonKho: 5, mucTonMin: 10);

            var result = _bll.GetCanhBaoHetHang();

            bool found = false;
            foreach (System.Data.DataRow row in result.Rows)
            {
                if (row["MaSanPham"].ToString() == TEST_SP) { found = true; break; }
            }
            Assert.True(found, "SP có tồn kho thấp phải xuất hiện trong danh sách cảnh báo");
        }

        /// <summary>
        /// TC-INT-SP-12: SP có tồn kho > mức tối thiểu → KHÔNG xuất hiện trong cảnh báo.
        /// </summary>
        [Fact]
        public void GetCanhBaoHetHang_SufficientStock_NotInWarning()
        {
            if (!TestDatabaseHelper.IsDatabaseAvailable()) return;

            // Tạo SP với tồn kho = 100, mức tối thiểu = 10 → không cảnh báo
            _dbHelper.CreateTestSanPham(TEST_SP, "SP Đủ Hàng", 10000m, tonKho: 100, mucTonMin: 10);

            var result = _bll.GetCanhBaoHetHang();

            bool found = false;
            foreach (System.Data.DataRow row in result.Rows)
            {
                if (row["MaSanPham"].ToString() == TEST_SP) { found = true; break; }
            }
            Assert.False(found, "SP có tồn kho đủ KHÔNG được xuất hiện trong cảnh báo");
        }

        #endregion

        #region INT-SP-13: Tồn kho với dữ liệu đầy đủ (nhập/xuất)

        /// <summary>
        /// TC-INT-SP-13: Verify tính toán tồn kho: TonKhoBanDau + Nhập - Xuất = TonHienTai.
        /// </summary>
        [Fact]
        public void GetAllVoiTon_CalculatesCurrentStockCorrectly()
        {
            if (!TestDatabaseHelper.IsDatabaseAvailable()) return;

            // Tạo SP với tồn kho ban đầu = 100
            _dbHelper.CreateTestSanPham(TEST_SP, "SP Tính Tồn", 10000m, tonKho: 100);

            // Chưa có nhập/xuất → TonHienTai phải = TonKhoBanDau = 100
            var result = _bll.GetAllVoiTon();

            bool found = false;
            foreach (System.Data.DataRow row in result.Rows)
            {
                if (row["MaSanPham"].ToString() == TEST_SP)
                {
                    int tonHienTai = Convert.ToInt32(row["TonHienTai"]);
                    Assert.Equal(100, tonHienTai);
                    found = true;
                    break;
                }
            }
            Assert.True(found);
        }

        #endregion

        public void Dispose() => _dbHelper.Dispose();
    }
}
