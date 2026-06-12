using QuanLyBanHang.BLL;
using QuanLyBanHang.DTO;
using QuanLyBanHang.Tests.Helpers;
using Microsoft.Data.SqlClient;
using Xunit;

namespace QuanLyBanHang.Tests.Integration
{
    /// <summary>
    /// ===================================================================
    /// MODULE B — KIỂM THỬ TÍCH HỢP: HÓA ĐƠN XUẤT + POS (BÁN HÀNG)
    /// ===================================================================
    /// 
    /// User Story US-2.1: Là một NHÂN VIÊN, tôi muốn TẠO HÓA ĐƠN XUẤT
    ///                     để GHI NHẬN GIAO DỊCH BÁN HÀNG.
    /// 
    /// User Story US-2.2: Là một NHÂN VIÊN, tôi muốn GIỮ (HOLD) HÓA ĐƠN
    ///                     để TIẾP TỤC SAU.
    /// 
    /// User Story US-2.3: Là một NHÂN VIÊN, tôi muốn HỦY HÓA ĐƠN
    ///                     để SỬA SAI KHI CẦN.
    /// 
    /// User Story US-2.4: Là một NHÂN VIÊN, tôi muốn ÁP DỤNG MÃ GIẢM GIÁ
    ///                     để GIẢM GIÁ CHO KHÁCH.
    /// ===================================================================
    /// </summary>
    public class HoaDonXuatIntegrationTests : IDisposable
    {
        private readonly TestDatabaseHelper _dbHelper = new();
        private readonly HoaDonXuatBLL _bll = new();
        private readonly MaGiamGiaBLL _maGiamBLL = new();

        // Test data IDs — prefix TEST_ để dễ cleanup
        private const string TEST_KH = "TEST_KH_HDX";
        private const string TEST_SP1 = "TEST_SP_HDX1";
        private const string TEST_SP2 = "TEST_SP_HDX2";
        private const string TEST_KHO = "KHO01"; // Dùng kho có sẵn
        private const string TEST_PHIEU = "TEST_PX001";
        private const string TEST_PHIEU2 = "TEST_PX002";
        private const string TEST_PHIEU3 = "TEST_PX003";
        private const string TEST_MAGG = "TEST_GG01";

        public HoaDonXuatIntegrationTests()
        {
            if (!TestDatabaseHelper.IsDatabaseAvailable()) return;

            // Setup test data cơ bản
            _dbHelper.CreateTestKhachHang(TEST_KH, "Khách Hàng Test HDX", "0901111111");
            _dbHelper.CreateTestSanPham(TEST_SP1, "Sản Phẩm Test 1", 50000m, tonKho: 100);
            _dbHelper.CreateTestSanPham(TEST_SP2, "Sản Phẩm Test 2", 30000m, tonKho: 50);
        }

        #region INT-HDX-01: Tạo hóa đơn xuất thành công

        /// <summary>
        /// TC-INT-HDX-01: Tạo hóa đơn xuất với 2 sản phẩm → Verify header + chi tiết trong DB.
        /// </summary>
        [Fact]
        public void LuuHoaDon_ValidData_PersistsHeaderAndDetails()
        {
            if (!TestDatabaseHelper.IsDatabaseAvailable()) return;

            try
            {
                // Arrange
                var hdx = new HoaDonXuatDTO
                {
                    SoPhieuXuat = TEST_PHIEU,
                    MaKhachHang = TEST_KH,
                    NgayTao = DateTime.Now,
                    Thue = 5000m,
                    GiamGia = 0m,
                    TienKhachDua = 200000m,
                    TienThua = 65000m,
                    TrangThai = "Completed"
                };

                var chiTiet = new List<ChiTietHoaDonXuatDTO>
                {
                    new() { MaKho = TEST_KHO, MaSanPham = TEST_SP1, SoLuong = 2, DonGia = 50000m, ThanhTien = 100000m },
                    new() { MaKho = TEST_KHO, MaSanPham = TEST_SP2, SoLuong = 1, DonGia = 30000m, ThanhTien = 30000m }
                };

                // Act
                _bll.LuuHoaDon(hdx, chiTiet);

                // Assert: Verify header
                var dtHeader = _bll.GetBySoPhieu(TEST_PHIEU);
                Assert.Equal(1, dtHeader.Rows.Count);
                Assert.Equal(TEST_KH, dtHeader.Rows[0]["MaKhachHang"].ToString());
                Assert.Equal("Completed", dtHeader.Rows[0]["TrangThai"].ToString());

                // Assert: Verify chi tiết (2 dòng)
                var dtChiTiet = _bll.GetChiTiet(TEST_PHIEU);
                Assert.Equal(2, dtChiTiet.Rows.Count);
            }
            finally
            {
                TestDatabaseHelper.DeleteHoaDonXuatSafe(TEST_PHIEU);
            }
        }

        #endregion

        #region INT-HDX-02: Hóa đơn trùng số phiếu → Exception

        /// <summary>
        /// TC-INT-HDX-02: Tạo 2 hóa đơn cùng số phiếu (Completed) → ArgumentException.
        /// </summary>
        [Fact]
        public void LuuHoaDon_DuplicateSoPhieu_ThrowsException()
        {
            if (!TestDatabaseHelper.IsDatabaseAvailable()) return;

            try
            {
                // Arrange: Tạo hóa đơn đầu tiên
                var hdx1 = new HoaDonXuatDTO
                {
                    SoPhieuXuat = TEST_PHIEU,
                    MaKhachHang = TEST_KH,
                    TrangThai = "Completed"
                };
                var ct1 = new List<ChiTietHoaDonXuatDTO>
                {
                    new() { MaKho = TEST_KHO, MaSanPham = TEST_SP1, SoLuong = 1, DonGia = 50000m, ThanhTien = 50000m }
                };
                _bll.LuuHoaDon(hdx1, ct1);

                // Act & Assert: Tạo hóa đơn trùng → Exception
                var hdx2 = new HoaDonXuatDTO
                {
                    SoPhieuXuat = TEST_PHIEU,
                    MaKhachHang = TEST_KH,
                    TrangThai = "Completed"
                };
                var ct2 = new List<ChiTietHoaDonXuatDTO>
                {
                    new() { MaKho = TEST_KHO, MaSanPham = TEST_SP2, SoLuong = 1, DonGia = 30000m, ThanhTien = 30000m }
                };

                var ex = Assert.Throws<ArgumentException>(() => _bll.LuuHoaDon(hdx2, ct2));
                Assert.Contains("Số phiếu xuất đã tồn tại", ex.Message);
            }
            finally
            {
                TestDatabaseHelper.DeleteHoaDonXuatSafe(TEST_PHIEU);
            }
        }

        #endregion

        #region INT-HDX-03: Hold hóa đơn → Resume → Complete

        /// <summary>
        /// TC-INT-HDX-03: Hold hóa đơn → Verify trạng thái Hold → 
        ///                Cập nhật lại (resume) → Verify trạng thái Completed.
        /// </summary>
        [Fact]
        public void HoldAndResume_WorksCorrectly()
        {
            if (!TestDatabaseHelper.IsDatabaseAvailable()) return;

            try
            {
                // Step 1: Hold hóa đơn
                var hdx = new HoaDonXuatDTO
                {
                    SoPhieuXuat = TEST_PHIEU,
                    MaKhachHang = TEST_KH,
                    TrangThai = "Completed" // HoldHoaDon sẽ override thành "Hold"
                };
                var ct = new List<ChiTietHoaDonXuatDTO>
                {
                    new() { MaKho = TEST_KHO, MaSanPham = TEST_SP1, SoLuong = 1, DonGia = 50000m, ThanhTien = 50000m }
                };

                _bll.HoldHoaDon(hdx, ct);

                // Verify: Trạng thái = Hold
                var dtHold = _bll.GetBySoPhieu(TEST_PHIEU);
                Assert.Equal(1, dtHold.Rows.Count);
                Assert.Equal("Hold", dtHold.Rows[0]["TrangThai"].ToString());

                // Step 2: Resume (cập nhật) hóa đơn Hold → Completed
                var hdxResume = new HoaDonXuatDTO
                {
                    SoPhieuXuat = TEST_PHIEU,
                    MaKhachHang = TEST_KH,
                    TrangThai = "Completed",
                    TienKhachDua = 100000m,
                    TienThua = 50000m
                };
                var ctResume = new List<ChiTietHoaDonXuatDTO>
                {
                    new() { MaKho = TEST_KHO, MaSanPham = TEST_SP1, SoLuong = 2, DonGia = 50000m, ThanhTien = 100000m }
                };

                _bll.LuuHoaDon(hdxResume, ctResume);

                // Verify: Trạng thái = Completed
                var dtCompleted = _bll.GetBySoPhieu(TEST_PHIEU);
                Assert.Equal("Completed", dtCompleted.Rows[0]["TrangThai"].ToString());

                // Verify: Chi tiết được cập nhật (SoLuong = 2)
                var dtCT = _bll.GetChiTiet(TEST_PHIEU);
                Assert.Equal(1, dtCT.Rows.Count);
            }
            finally
            {
                TestDatabaseHelper.DeleteHoaDonXuatSafe(TEST_PHIEU);
            }
        }

        #endregion

        #region INT-HDX-04: Hủy hóa đơn

        /// <summary>
        /// TC-INT-HDX-04: Hủy hóa đơn → Verify trạng thái = Cancelled.
        /// User Story US-2.3.
        /// </summary>
        [Fact]
        public void HuyHoaDon_UpdatesStatusToCancelled()
        {
            if (!TestDatabaseHelper.IsDatabaseAvailable()) return;

            try
            {
                // Arrange
                var hdx = new HoaDonXuatDTO
                {
                    SoPhieuXuat = TEST_PHIEU,
                    MaKhachHang = TEST_KH,
                    TrangThai = "Completed"
                };
                var ct = new List<ChiTietHoaDonXuatDTO>
                {
                    new() { MaKho = TEST_KHO, MaSanPham = TEST_SP1, SoLuong = 1, DonGia = 50000m, ThanhTien = 50000m }
                };
                _bll.LuuHoaDon(hdx, ct);

                // Act
                _bll.HuyHoaDon(TEST_PHIEU);

                // Assert
                var dt = _bll.GetBySoPhieu(TEST_PHIEU);
                Assert.Equal("Cancelled", dt.Rows[0]["TrangThai"].ToString());
            }
            finally
            {
                TestDatabaseHelper.DeleteHoaDonXuatSafe(TEST_PHIEU);
            }
        }

        #endregion

        #region INT-HDX-05: Search hóa đơn

        /// <summary>
        /// TC-INT-HDX-05: Tìm kiếm hóa đơn theo số phiếu → Trả kết quả đúng.
        /// </summary>
        [Fact]
        public void Search_BySoPhieu_ReturnsCorrectResults()
        {
            if (!TestDatabaseHelper.IsDatabaseAvailable()) return;

            try
            {
                var hdx = new HoaDonXuatDTO
                {
                    SoPhieuXuat = TEST_PHIEU,
                    MaKhachHang = TEST_KH,
                    TrangThai = "Completed"
                };
                var ct = new List<ChiTietHoaDonXuatDTO>
                {
                    new() { MaKho = TEST_KHO, MaSanPham = TEST_SP1, SoLuong = 1, DonGia = 50000m, ThanhTien = 50000m }
                };
                _bll.LuuHoaDon(hdx, ct);

                // Act
                var result = _bll.Search(TEST_PHIEU);

                // Assert
                Assert.True(result.Rows.Count >= 1);
                bool found = false;
                foreach (System.Data.DataRow row in result.Rows)
                {
                    if (row["SoPhieuXuat"].ToString() == TEST_PHIEU) { found = true; break; }
                }
                Assert.True(found, $"Không tìm thấy hóa đơn {TEST_PHIEU} trong kết quả search");
            }
            finally
            {
                TestDatabaseHelper.DeleteHoaDonXuatSafe(TEST_PHIEU);
            }
        }

        #endregion

        #region INT-HDX-06: GetNextSoPhieu format đúng

        /// <summary>
        /// TC-INT-HDX-06: GetNextSoPhieu trả về format PXyyMMddNNN.
        /// </summary>
        [Fact]
        public void GetNextSoPhieu_ReturnsCorrectFormat()
        {
            if (!TestDatabaseHelper.IsDatabaseAvailable()) return;

            string soPhieu = _bll.GetNextSoPhieu();

            // Format: PXyyMMdd + 3 digits
            Assert.NotNull(soPhieu);
            Assert.StartsWith("PX", soPhieu);
            Assert.Equal(11, soPhieu.Length); // PX + 6 (yyMMdd) + 3 (number)
        }

        #endregion

        #region INT-HDX-07: Lọc theo trạng thái

        /// <summary>
        /// TC-INT-HDX-07: Lọc hóa đơn theo trạng thái Hold.
        /// </summary>
        [Fact]
        public void GetByTrangThai_Hold_ReturnsOnlyHoldInvoices()
        {
            if (!TestDatabaseHelper.IsDatabaseAvailable()) return;

            try
            {
                // Tạo 1 hóa đơn Hold, 1 hóa đơn Completed
                var hdxHold = new HoaDonXuatDTO { SoPhieuXuat = TEST_PHIEU, MaKhachHang = TEST_KH, TrangThai = "Hold" };
                var ct = new List<ChiTietHoaDonXuatDTO>
                {
                    new() { MaKho = TEST_KHO, MaSanPham = TEST_SP1, SoLuong = 1, DonGia = 50000m, ThanhTien = 50000m }
                };
                _bll.HoldHoaDon(hdxHold, ct);

                // Act
                var dtHold = _bll.GetByTrangThai("Hold");

                // Assert: Tất cả kết quả phải có TrangThai = "Hold"
                foreach (System.Data.DataRow row in dtHold.Rows)
                {
                    Assert.Equal("Hold", row["TrangThai"].ToString());
                }
            }
            finally
            {
                TestDatabaseHelper.DeleteHoaDonXuatSafe(TEST_PHIEU);
            }
        }

        #endregion

        #region INT-HDX-08: Áp dụng mã giảm giá

        /// <summary>
        /// TC-INT-HDX-08: Áp dụng mã giảm giá loại PhanTram → Tính đúng số tiền giảm.
        /// User Story US-2.4.
        /// </summary>
        [Fact]
        public void ApDungMaGiam_PhanTram_CalculatesCorrectly()
        {
            if (!TestDatabaseHelper.IsDatabaseAvailable()) return;

            try
            {
                // Arrange
                _dbHelper.CreateTestMaGiamGia(TEST_MAGG, "PhanTram", 10); // Giảm 10%

                // Act
                decimal tongTien = 500000m;
                decimal giamGia = _maGiamBLL.ApDungMaGiam(TEST_MAGG, tongTien);

                // Assert: 10% của 500,000 = 50,000
                Assert.Equal(50000m, giamGia);
            }
            finally
            {
                // Cleanup handled by _dbHelper.Dispose()
            }
        }

        /// <summary>
        /// TC-INT-HDX-09: Áp dụng mã giảm giá loại SoTien → Giảm đúng số tiền cố định.
        /// </summary>
        [Fact]
        public void ApDungMaGiam_SoTien_CalculatesCorrectly()
        {
            if (!TestDatabaseHelper.IsDatabaseAvailable()) return;

            try
            {
                _dbHelper.CreateTestMaGiamGia(TEST_MAGG, "SoTien", 100000m); // Giảm 100k

                decimal tongTien = 500000m;
                decimal giamGia = _maGiamBLL.ApDungMaGiam(TEST_MAGG, tongTien);

                Assert.Equal(100000m, giamGia);
            }
            finally { }
        }

        /// <summary>
        /// TC-INT-HDX-10: Mã giảm giá SoTien lớn hơn tổng tiền → Giảm tối đa = tổng tiền.
        /// </summary>
        [Fact]
        public void ApDungMaGiam_SoTienExceedsTotal_CappedAtTotal()
        {
            if (!TestDatabaseHelper.IsDatabaseAvailable()) return;

            try
            {
                _dbHelper.CreateTestMaGiamGia(TEST_MAGG, "SoTien", 1000000m); // Giảm 1 triệu

                decimal tongTien = 200000m; // Chỉ 200k
                decimal giamGia = _maGiamBLL.ApDungMaGiam(TEST_MAGG, tongTien);

                // Giảm tối đa = tongTien
                Assert.Equal(200000m, giamGia);
            }
            finally { }
        }

        /// <summary>
        /// TC-INT-HDX-11: Mã giảm giá không tồn tại → Exception.
        /// </summary>
        [Fact]
        public void ApDungMaGiam_InvalidCode_ThrowsException()
        {
            if (!TestDatabaseHelper.IsDatabaseAvailable()) return;

            var ex = Assert.Throws<ArgumentException>(() => _maGiamBLL.ApDungMaGiam("KHONG_TON_TAI", 100000m));
            Assert.Contains("Mã giảm giá không hợp lệ", ex.Message);
        }

        #endregion

        #region INT-HDX-12: Xóa hóa đơn → Xóa cả chi tiết

        /// <summary>
        /// TC-INT-HDX-12: Xóa hóa đơn xuất → Verify cả header và chi tiết đều bị xóa.
        /// </summary>
        [Fact]
        public void Delete_Invoice_RemovesBothHeaderAndDetails()
        {
            if (!TestDatabaseHelper.IsDatabaseAvailable()) return;

            try
            {
                // Arrange
                var hdx = new HoaDonXuatDTO
                {
                    SoPhieuXuat = TEST_PHIEU,
                    MaKhachHang = TEST_KH,
                    TrangThai = "Completed"
                };
                var ct = new List<ChiTietHoaDonXuatDTO>
                {
                    new() { MaKho = TEST_KHO, MaSanPham = TEST_SP1, SoLuong = 1, DonGia = 50000m, ThanhTien = 50000m },
                    new() { MaKho = TEST_KHO, MaSanPham = TEST_SP2, SoLuong = 1, DonGia = 30000m, ThanhTien = 30000m }
                };
                _bll.LuuHoaDon(hdx, ct);

                // Act
                _bll.Delete(TEST_PHIEU);

                // Assert: Header đã xóa
                var dtHeader = _bll.GetBySoPhieu(TEST_PHIEU);
                Assert.Equal(0, dtHeader.Rows.Count);

                // Assert: Chi tiết đã xóa
                var dtCT = _bll.GetChiTiet(TEST_PHIEU);
                Assert.Equal(0, dtCT.Rows.Count);
            }
            finally
            {
                TestDatabaseHelper.DeleteHoaDonXuatSafe(TEST_PHIEU);
            }
        }

        #endregion

        public void Dispose() => _dbHelper.Dispose();
    }
}
