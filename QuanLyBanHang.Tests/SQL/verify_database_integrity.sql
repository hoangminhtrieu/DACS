-- ============================================================
-- SQL VERIFICATION SCRIPTS — QuanLyBanHang Database
-- Module E: Database Integrity Testing
-- Sử dụng: Chạy trực tiếp trên SQL Server Management Studio
-- ============================================================

USE QuanLyBanHang;
GO

-- ============================================================
-- 1. KIỂM TRA TOÀN VẸN KHÓA NGOẠI (Foreign Key Constraints)
-- ============================================================

PRINT N'=== 1. DANH SÁCH TẤT CẢ FOREIGN KEY CONSTRAINTS ===';

SELECT 
    fk.name AS [FK Name],
    tp.name AS [Parent Table],
    cp.name AS [Parent Column],
    tr.name AS [Referenced Table],
    cr.name AS [Referenced Column],
    fk.delete_referential_action_desc AS [On Delete],
    fk.update_referential_action_desc AS [On Update]
FROM sys.foreign_keys fk
INNER JOIN sys.foreign_key_columns fkc ON fk.object_id = fkc.constraint_object_id
INNER JOIN sys.tables tp ON fkc.parent_object_id = tp.object_id
INNER JOIN sys.columns cp ON fkc.parent_object_id = cp.object_id AND fkc.parent_column_id = cp.column_id
INNER JOIN sys.tables tr ON fkc.referenced_object_id = tr.object_id
INNER JOIN sys.columns cr ON fkc.referenced_object_id = cr.object_id AND fkc.referenced_column_id = cr.column_id
ORDER BY tp.name, fk.name;

-- ============================================================
-- 2. KIỂM TRA BẢNG THIẾU PRIMARY KEY
-- ============================================================

PRINT N'=== 2. BẢNG THIẾU PRIMARY KEY (phải = 0 dòng) ===';

SELECT t.name AS [Table Without PK]
FROM sys.tables t
WHERE NOT EXISTS (
    SELECT 1 FROM sys.indexes i
    WHERE i.object_id = t.object_id AND i.is_primary_key = 1
)
AND t.name NOT IN ('sysdiagrams');

-- ============================================================
-- 3. KIỂM TRA RÀNG BUỘC NOT NULL
-- ============================================================

PRINT N'=== 3. CÁC CỘT QUAN TRỌNG PHẢI NOT NULL ===';

SELECT 
    t.name AS [Table],
    c.name AS [Column],
    CASE WHEN c.is_nullable = 0 THEN N'NOT NULL ✓' ELSE N'NULLABLE ✗' END AS [Status]
FROM sys.columns c
INNER JOIN sys.tables t ON c.object_id = t.object_id
WHERE (t.name = 'TaiKhoan' AND c.name IN ('Username', 'Password', 'HoTen', 'VaiTro', 'TrangThai'))
   OR (t.name = 'SanPham' AND c.name IN ('MaSanPham', 'TenSanPham', 'DonGia'))
   OR (t.name = 'KhachHang' AND c.name IN ('MaKhachHang', 'TenKhachHang'))
   OR (t.name = 'HoaDonXuat' AND c.name IN ('SoPhieuXuat', 'MaKhachHang', 'TrangThai'))
   OR (t.name = 'HoaDonNhap' AND c.name IN ('SoPhieuNhap', 'MaNhaCungCap'))
ORDER BY t.name, c.name;

-- ============================================================
-- 4. KIỂM TRA DEFAULT VALUES
-- ============================================================

PRINT N'=== 4. KIỂM TRA DEFAULT CONSTRAINTS ===';

SELECT 
    t.name AS [Table],
    c.name AS [Column],
    dc.definition AS [Default Value]
FROM sys.default_constraints dc
INNER JOIN sys.columns c ON dc.parent_column_id = c.column_id AND dc.parent_object_id = c.object_id
INNER JOIN sys.tables t ON dc.parent_object_id = t.object_id
ORDER BY t.name, c.name;

-- ============================================================
-- 5. KIỂM TRA MẬT KHẨU KHÔNG LƯU PLAINTEXT
-- ============================================================

PRINT N'=== 5. KIỂM TRA PASSWORD HASH (phải bắt đầu bằng $2b$ hoặc $2a$) ===';

SELECT 
    Username,
    LEFT(Password, 7) AS [Hash Prefix],
    LEN(Password) AS [Hash Length],
    CASE 
        WHEN Password LIKE '$2%$%$%' AND LEN(Password) = 60 
        THEN N'BCrypt Hash ✓'
        ELSE N'⚠️ KHÔNG PHẢI BCRYPT HASH!'
    END AS [Status]
FROM TaiKhoan;

-- ============================================================
-- 6. KIỂM TRA TOÀN VẸN DỮ LIỆU ORPHAN RECORDS
-- ============================================================

PRINT N'=== 6. KIỂM TRA ORPHAN RECORDS (phải = 0 dòng mỗi query) ===';

-- Chi tiết hóa đơn nhập mồ côi (không có header)
SELECT 'ChiTietHoaDonNhap - Orphan' AS [Check], COUNT(*) AS [Count]
FROM ChiTietHoaDonNhap ct
WHERE NOT EXISTS (SELECT 1 FROM HoaDonNhap h WHERE h.SoPhieuNhap = ct.SoPhieuNhap);

-- Chi tiết hóa đơn xuất mồ côi
SELECT 'ChiTietHoaDonXuat - Orphan' AS [Check], COUNT(*) AS [Count]
FROM ChiTietHoaDonXuat ct
WHERE NOT EXISTS (SELECT 1 FROM HoaDonXuat h WHERE h.SoPhieuXuat = ct.SoPhieuXuat);

-- Chi tiết trả hàng mồ côi
SELECT 'ChiTietTraHang - Orphan' AS [Check], COUNT(*) AS [Count]
FROM ChiTietTraHang ct
WHERE NOT EXISTS (SELECT 1 FROM TraHang t WHERE t.MaTraHang = ct.MaTraHang);

-- Trả hàng mồ côi (không có hóa đơn xuất)
SELECT 'TraHang - Orphan' AS [Check], COUNT(*) AS [Count]
FROM TraHang t
WHERE NOT EXISTS (SELECT 1 FROM HoaDonXuat h WHERE h.SoPhieuXuat = t.SoPhieuXuat);

-- Chi tiết tham chiếu SP không tồn tại
SELECT 'ChiTietHoaDonNhap - SP Missing' AS [Check], COUNT(*) AS [Count]
FROM ChiTietHoaDonNhap ct
WHERE NOT EXISTS (SELECT 1 FROM SanPham sp WHERE sp.MaSanPham = ct.MaSanPham);

SELECT 'ChiTietHoaDonXuat - SP Missing' AS [Check], COUNT(*) AS [Count]
FROM ChiTietHoaDonXuat ct
WHERE NOT EXISTS (SELECT 1 FROM SanPham sp WHERE sp.MaSanPham = ct.MaSanPham);

-- ============================================================
-- 7. THỐNG KÊ TỒN KHO — CROSS-VERIFY
-- ============================================================

PRINT N'=== 7. CROSS-VERIFY TỒN KHO ===';

SELECT 
    sp.MaSanPham,
    sp.TenSanPham,
    sp.TonKhoBanDau,
    ISNULL(nhap.TongNhap, 0) AS TongNhap,
    ISNULL(xuat.TongXuat, 0) AS TongXuat,
    sp.TonKhoBanDau + ISNULL(nhap.TongNhap, 0) - ISNULL(xuat.TongXuat, 0) AS TonHienTai,
    sp.MucTonToiThieu,
    CASE 
        WHEN sp.TonKhoBanDau + ISNULL(nhap.TongNhap, 0) - ISNULL(xuat.TongXuat, 0) <= sp.MucTonToiThieu 
        THEN N'⚠️ SẮP HẾT'
        ELSE N'✓ ĐỦ'
    END AS [TrangThai]
FROM SanPham sp
LEFT JOIN (
    SELECT MaSanPham, SUM(SoLuong) AS TongNhap
    FROM ChiTietHoaDonNhap
    GROUP BY MaSanPham
) nhap ON sp.MaSanPham = nhap.MaSanPham
LEFT JOIN (
    SELECT ct.MaSanPham, SUM(ct.SoLuong) AS TongXuat
    FROM ChiTietHoaDonXuat ct
    INNER JOIN HoaDonXuat h ON ct.SoPhieuXuat = h.SoPhieuXuat
    WHERE h.TrangThai = N'Completed'
    GROUP BY ct.MaSanPham
) xuat ON sp.MaSanPham = xuat.MaSanPham
ORDER BY sp.TenSanPham;

-- ============================================================
-- 8. THỨ TỰ XÓA ĐÚNG FK — TEMPLATE
-- ============================================================

PRINT N'=== 8. THỨ TỰ XÓA ĐÚNG FK CHO SẢN PHẨM (Template) ===';
PRINT N'-- Để xóa 1 SanPham, phải xóa theo thứ tự:';
PRINT N'-- 1. DELETE FROM ChiTietTraHang WHERE MaSanPham = @MaSP';
PRINT N'-- 2. DELETE FROM ChiTietHoaDonXuat WHERE MaSanPham = @MaSP';
PRINT N'-- 3. DELETE FROM ChiTietHoaDonNhap WHERE MaSanPham = @MaSP';
PRINT N'-- 4. DELETE FROM SanPham WHERE MaSanPham = @MaSP';

PRINT N'';
PRINT N'=== HOÀN TẤT KIỂM TRA TOÀN VẸN CSDL ===';
GO
