using QuanLyBanHang.BLL;
using QuanLyBanHang.DTO;
using QuanLyBanHang.Tests.Helpers;
using Microsoft.Data.SqlClient;
using Xunit;

namespace QuanLyBanHang.Tests.Integration
{
    /// <summary>
    /// ===================================================================
    /// MODULE D — KIỂM THỬ E2E: LUỒNG TOÀN BỘ HỆ THỐNG
    /// (Nhập hàng → Bán hàng → Trả hàng)
    /// ===================================================================
    /// 
    /// User Story US-E2E-01: Là một QUẢN LÝ, tôi muốn LUỒNG NHẬP → BÁN → TRẢ HÀNG
    ///                        HOẠT ĐỘNG NHẤT QUÁN để ĐẢM BẢO TOÀN VẸN DỮ LIỆU.
    /// 
    /// Kịch bản: 
    ///   1. Nhập 50 SP vào kho
    ///   2. Bán 20 SP cho khách
    ///   3. Khách trả lại 5 SP
    ///   4. Verify tồn kho cuối = 100 (ban đầu) + 50 (nhập) - 20 (bán) = 130
    ///      (Trả hàng CHƯA cộng lại tồn kho trong code hiện tại)
    /// ===================================================================
    /// </summary>
    public class FullPipelineE2ETests : IDisposable
    {
        private readonly TestDatabaseHelper _dbHelper = new();
        private readonly SanPhamBLL _spBLL = new();
        private readonly HoaDonNhapBLL _hdnBLL = new();
        private readonly HoaDonXuatBLL _hdxBLL = new();
        private readonly TraHangBLL _thBLL = new();

        // Test data constants
        private const string E2E_SP = "TEST_E2E_SP";
        private const string E2E_KH = "TEST_E2E_KH";
        private const string E2E_NCC = "TEST_E2E_NCC";
        private const string E2E_KHO = "KHO01";
        private const string E2E_PN = "TEST_PN_E2E";
        private const string E2E_PX = "TEST_PX_E2E";
        private const string E2E_TH = "TEST_TH_E2E";

        #region E2E-01: Luồng hoàn chỉnh Nhập → Bán → Trả

        /// <summary>
        /// TC-E2E-01: Luồng end-to-end hoàn chỉnh.
        /// 
        /// Step 1: Setup — Tạo SP (tồn kho ban đầu = 100), KH, NCC
        /// Step 2: Nhập hàng — Nhập thêm 50 SP từ NCC
        /// Step 3: Bán hàng — Bán 20 SP cho KH
        /// Step 4: Verify tồn kho = 100 + 50 - 20 = 130
        /// Step 5: Trả hàng — Khách trả 5 SP
        /// Step 6: Verify dữ liệu trả hàng
        /// </summary>
        [Fact]
        public void FullPipeline_Import_Sell_Return_DataConsistent()
        {
            if (!TestDatabaseHelper.IsDatabaseAvailable()) return;

            try
            {
                // ============ SETUP ============
                _dbHelper.CreateTestSanPham(E2E_SP, "Sản Phẩm E2E", 50000m, tonKho: 100, mucTonMin: 10);
                _dbHelper.CreateTestKhachHang(E2E_KH, "Khách Hàng E2E");
                _dbHelper.CreateTestNhaCungCap(E2E_NCC, "NCC E2E");

                // ============ STEP 1: NHẬP HÀNG (50 SP) ============
                var hdn = new HoaDonNhapDTO
                {
                    SoPhieuNhap = E2E_PN,
                    MaNhaCungCap = E2E_NCC,
                    NgayTao = DateTime.Now
                };
                var ctNhap = new List<ChiTietHoaDonNhapDTO>
                {
                    new()
                    {
                        MaKho = E2E_KHO,
                        MaSanPham = E2E_SP,
                        SoLuong = 50,
                        DonGia = 40000m,
                        ThanhTien = 2000000m
                    }
                };
                _hdnBLL.LuuHoaDon(hdn, ctNhap);

                // Verify: Hóa đơn nhập tồn tại
                var dtHDN = _hdnBLL.GetBySoPhieu(E2E_PN);
                Assert.Equal(1, dtHDN.Rows.Count);

                // Verify: Chi tiết nhập tồn tại
                var dtCTN = _hdnBLL.GetChiTiet(E2E_PN);
                Assert.Equal(1, dtCTN.Rows.Count);
                Assert.Equal(50, Convert.ToInt32(dtCTN.Rows[0]["SoLuong"]));

                // ============ STEP 2: BÁN HÀNG (20 SP) ============
                var hdx = new HoaDonXuatDTO
                {
                    SoPhieuXuat = E2E_PX,
                    MaKhachHang = E2E_KH,
                    NgayTao = DateTime.Now,
                    Thue = 0m,
                    GiamGia = 0m,
                    TienKhachDua = 1000000m,
                    TienThua = 0m,
                    TrangThai = "Completed"
                };
                var ctXuat = new List<ChiTietHoaDonXuatDTO>
                {
                    new()
                    {
                        MaKho = E2E_KHO,
                        MaSanPham = E2E_SP,
                        SoLuong = 20,
                        DonGia = 50000m,
                        ThanhTien = 1000000m
                    }
                };
                _hdxBLL.LuuHoaDon(hdx, ctXuat);

                // Verify: Hóa đơn xuất tồn tại
                var dtHDX = _hdxBLL.GetBySoPhieu(E2E_PX);
                Assert.Equal(1, dtHDX.Rows.Count);
                Assert.Equal("Completed", dtHDX.Rows[0]["TrangThai"].ToString());

                // ============ STEP 3: VERIFY TỒN KHO ============
                // TonHienTai = TonKhoBanDau(100) + Nhập(50) - Xuất(20) = 130
                var dtTon = _spBLL.GetAllVoiTon();
                bool foundStock = false;
                foreach (System.Data.DataRow row in dtTon.Rows)
                {
                    if (row["MaSanPham"].ToString() == E2E_SP)
                    {
                        int tonHienTai = Convert.ToInt32(row["TonHienTai"]);
                        Assert.Equal(130, tonHienTai);
                        foundStock = true;
                        break;
                    }
                }
                Assert.True(foundStock, "Không tìm thấy SP trong danh sách tồn kho");

                // ============ STEP 4: TRẢ HÀNG (5 SP) ============
                var th = new TraHangDTO
                {
                    MaTraHang = E2E_TH,
                    SoPhieuXuat = E2E_PX,
                    NgayTra = DateTime.Now,
                    LyDo = "Sản phẩm lỗi",
                    TongTienHoan = 250000m // 5 x 50000
                };
                var ctTra = new List<ChiTietTraHangDTO>
                {
                    new()
                    {
                        MaKho = E2E_KHO,
                        MaSanPham = E2E_SP,
                        SoLuong = 5,
                        DonGia = 50000m,
                        ThanhTien = 250000m
                    }
                };
                _thBLL.LuuTraHang(th, ctTra);

                // Verify: Trả hàng tồn tại
                var dtTH = _thBLL.GetAll();
                bool foundTH = false;
                foreach (System.Data.DataRow row in dtTH.Rows)
                {
                    if (row["MaTraHang"].ToString() == E2E_TH)
                    {
                        Assert.Equal(E2E_PX, row["SoPhieuXuat"].ToString());
                        Assert.Equal(250000m, Convert.ToDecimal(row["TongTienHoan"]));
                        foundTH = true;
                        break;
                    }
                }
                Assert.True(foundTH, "Không tìm thấy phiếu trả hàng");

                // Verify: Chi tiết trả hàng
                var dtCTTH = _thBLL.GetChiTiet(E2E_TH);
                Assert.Equal(1, dtCTTH.Rows.Count);
                Assert.Equal(5, Convert.ToInt32(dtCTTH.Rows[0]["SoLuong"]));
            }
            finally
            {
                // Cleanup theo đúng thứ tự FK
                TestDatabaseHelper.ExecuteNonQuery("DELETE FROM ChiTietTraHang WHERE MaTraHang = @M", new[] { new SqlParameter("@M", E2E_TH) });
                TestDatabaseHelper.ExecuteNonQuery("DELETE FROM TraHang WHERE MaTraHang = @M", new[] { new SqlParameter("@M", E2E_TH) });
                TestDatabaseHelper.DeleteHoaDonXuatSafe(E2E_PX);
                TestDatabaseHelper.DeleteHoaDonNhapSafe(E2E_PN);
            }
        }

        #endregion

        #region E2E-02: Nhập hàng trùng số phiếu → Exception

        /// <summary>
        /// TC-E2E-02: Nhập hàng trùng số phiếu nhập → ArgumentException.
        /// </summary>
        [Fact]
        public void NhapHang_DuplicateSoPhieu_ThrowsException()
        {
            if (!TestDatabaseHelper.IsDatabaseAvailable()) return;

            try
            {
                _dbHelper.CreateTestSanPham(E2E_SP, "SP Nhập Trùng", 10000m);
                _dbHelper.CreateTestNhaCungCap(E2E_NCC, "NCC Trùng");

                var hdn1 = new HoaDonNhapDTO { SoPhieuNhap = E2E_PN, MaNhaCungCap = E2E_NCC };
                var ct1 = new List<ChiTietHoaDonNhapDTO>
                {
                    new() { MaKho = E2E_KHO, MaSanPham = E2E_SP, SoLuong = 10, DonGia = 10000m, ThanhTien = 100000m }
                };
                _hdnBLL.LuuHoaDon(hdn1, ct1);

                // Act: Tạo hóa đơn nhập trùng
                var hdn2 = new HoaDonNhapDTO { SoPhieuNhap = E2E_PN, MaNhaCungCap = E2E_NCC };
                var ct2 = new List<ChiTietHoaDonNhapDTO>
                {
                    new() { MaKho = E2E_KHO, MaSanPham = E2E_SP, SoLuong = 5, DonGia = 10000m, ThanhTien = 50000m }
                };

                var ex = Assert.Throws<ArgumentException>(() => _hdnBLL.LuuHoaDon(hdn2, ct2));
                Assert.Contains("Số phiếu nhập đã tồn tại", ex.Message);
            }
            finally
            {
                TestDatabaseHelper.DeleteHoaDonNhapSafe(E2E_PN);
            }
        }

        #endregion

        #region E2E-03: Trả hàng validation

        /// <summary>
        /// TC-E2E-03: Trả hàng không có chi tiết → ArgumentException.
        /// </summary>
        [Fact]
        public void TraHang_EmptyChiTiet_ThrowsException()
        {
            var th = new TraHangDTO { MaTraHang = "TH999", SoPhieuXuat = "PX999" };

            var ex = Assert.Throws<ArgumentException>(() => _thBLL.LuuTraHang(th, new List<ChiTietTraHangDTO>()));
            Assert.Contains("Phải có ít nhất 1 sản phẩm trả", ex.Message);
        }

        /// <summary>
        /// TC-E2E-04: Trả hàng thiếu mã trả hàng → ArgumentException.
        /// </summary>
        [Fact]
        public void TraHang_EmptyMaTraHang_ThrowsException()
        {
            var th = new TraHangDTO { MaTraHang = "", SoPhieuXuat = "PX999" };
            var ct = new List<ChiTietTraHangDTO>
            {
                new() { MaSanPham = "SP01", SoLuong = 1 }
            };

            var ex = Assert.Throws<ArgumentException>(() => _thBLL.LuuTraHang(th, ct));
            Assert.Contains("Mã trả hàng không được để trống", ex.Message);
        }

        /// <summary>
        /// TC-E2E-05: Trả hàng thiếu số phiếu xuất → ArgumentException.
        /// </summary>
        [Fact]
        public void TraHang_EmptySoPhieuXuat_ThrowsException()
        {
            var th = new TraHangDTO { MaTraHang = "TH999", SoPhieuXuat = "" };
            var ct = new List<ChiTietTraHangDTO>
            {
                new() { MaSanPham = "SP01", SoLuong = 1 }
            };

            var ex = Assert.Throws<ArgumentException>(() => _thBLL.LuuTraHang(th, ct));
            Assert.Contains("Số phiếu xuất không được để trống", ex.Message);
        }

        #endregion

        #region E2E-04: Nhiều hóa đơn bán từ cùng 1 sản phẩm

        /// <summary>
        /// TC-E2E-06: Bán 2 hóa đơn từ cùng SP → Tồn kho giảm đúng tổng.
        /// </summary>
        [Fact]
        public void MultipleInvoices_SameProduct_StockDeductedCorrectly()
        {
            if (!TestDatabaseHelper.IsDatabaseAvailable()) return;

            string px1 = "TEST_PX_MULTI1";
            string px2 = "TEST_PX_MULTI2";

            try
            {
                _dbHelper.CreateTestSanPham(E2E_SP, "SP Multi Invoice", 20000m, tonKho: 100);
                _dbHelper.CreateTestKhachHang(E2E_KH, "KH Multi");

                // Bán lần 1: 30 SP
                var hdx1 = new HoaDonXuatDTO { SoPhieuXuat = px1, MaKhachHang = E2E_KH, TrangThai = "Completed" };
                _hdxBLL.LuuHoaDon(hdx1, new List<ChiTietHoaDonXuatDTO>
                {
                    new() { MaKho = E2E_KHO, MaSanPham = E2E_SP, SoLuong = 30, DonGia = 20000m, ThanhTien = 600000m }
                });

                // Bán lần 2: 25 SP
                var hdx2 = new HoaDonXuatDTO { SoPhieuXuat = px2, MaKhachHang = E2E_KH, TrangThai = "Completed" };
                _hdxBLL.LuuHoaDon(hdx2, new List<ChiTietHoaDonXuatDTO>
                {
                    new() { MaKho = E2E_KHO, MaSanPham = E2E_SP, SoLuong = 25, DonGia = 20000m, ThanhTien = 500000m }
                });

                // Verify: TonHienTai = 100 - 30 - 25 = 45
                var dtTon = _spBLL.GetAllVoiTon();
                foreach (System.Data.DataRow row in dtTon.Rows)
                {
                    if (row["MaSanPham"].ToString() == E2E_SP)
                    {
                        Assert.Equal(45, Convert.ToInt32(row["TonHienTai"]));
                        break;
                    }
                }
            }
            finally
            {
                TestDatabaseHelper.DeleteHoaDonXuatSafe(px1);
                TestDatabaseHelper.DeleteHoaDonXuatSafe(px2);
            }
        }

        #endregion

        #region E2E-05: Hóa đơn bị hủy (Cancelled) không ảnh hưởng tồn kho

        /// <summary>
        /// TC-E2E-07: Hóa đơn Cancelled không được tính vào tồn kho xuất.
        /// Logic trong GetAllVoiTon: chỉ trừ HoaDonXuat có TrangThai = 'Completed'.
        /// </summary>
        [Fact]
        public void CancelledInvoice_DoesNotAffectStock()
        {
            if (!TestDatabaseHelper.IsDatabaseAvailable()) return;

            string pxCancelled = "TEST_PX_CANCEL";

            try
            {
                _dbHelper.CreateTestSanPham(E2E_SP, "SP Cancel Test", 10000m, tonKho: 100);
                _dbHelper.CreateTestKhachHang(E2E_KH, "KH Cancel");

                // Tạo hóa đơn rồi hủy
                var hdx = new HoaDonXuatDTO { SoPhieuXuat = pxCancelled, MaKhachHang = E2E_KH, TrangThai = "Completed" };
                _hdxBLL.LuuHoaDon(hdx, new List<ChiTietHoaDonXuatDTO>
                {
                    new() { MaKho = E2E_KHO, MaSanPham = E2E_SP, SoLuong = 30, DonGia = 10000m, ThanhTien = 300000m }
                });
                _hdxBLL.HuyHoaDon(pxCancelled);

                // Verify: Tồn kho KHÔNG bị trừ (vẫn = 100)
                var dtTon = _spBLL.GetAllVoiTon();
                foreach (System.Data.DataRow row in dtTon.Rows)
                {
                    if (row["MaSanPham"].ToString() == E2E_SP)
                    {
                        Assert.Equal(100, Convert.ToInt32(row["TonHienTai"]));
                        break;
                    }
                }
            }
            finally
            {
                TestDatabaseHelper.DeleteHoaDonXuatSafe(pxCancelled);
            }
        }

        #endregion

        public void Dispose() => _dbHelper.Dispose();
    }
}
