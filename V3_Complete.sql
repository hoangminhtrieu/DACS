-- ============================================================
-- SCRIPT TẠO CƠ SỞ DỮ LIỆU: QuanLyBanHang (V3 - COMPLETE)
-- Giao diện: Antigravity Modern V3
-- ============================================================

USE master;
GO

IF EXISTS (SELECT name FROM sys.databases WHERE name = N'QuanLyBanHang')
BEGIN
    ALTER DATABASE QuanLyBanHang SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE QuanLyBanHang;
END
GO

CREATE DATABASE QuanLyBanHang;
GO

USE QuanLyBanHang;
GO

-- ============================================================
-- 1. DANH MỤC CƠ BẢN
-- ============================================================

-- Bảng Tài Khoản (Gồm phân quyền và trạng thái)
CREATE TABLE TaiKhoan (
    Username    NVARCHAR(50)    NOT NULL,
    Password    NVARCHAR(256)   NOT NULL,
    HoTen       NVARCHAR(100)   NOT NULL,
    DiaChi      NVARCHAR(200)   NULL,
    NgaySinh    DATE            NULL,
    SoDienThoai NVARCHAR(15)    NULL,
    GioiTinh    NVARCHAR(5)     NULL,
    VaiTro      NVARCHAR(20)    NOT NULL DEFAULT N'NhanVien', -- Admin / NhanVien
    TrangThai   NVARCHAR(20)    NOT NULL DEFAULT N'Active',   -- Active / Locked
    
    CONSTRAINT PK_TaiKhoan PRIMARY KEY (Username)
);

-- Bảng Khách Hàng
CREATE TABLE KhachHang (
    MaKhachHang     NVARCHAR(20)    NOT NULL,
    TenKhachHang    NVARCHAR(100)   NOT NULL,
    DiaChi          NVARCHAR(200)   NULL,
    SoDienThoai     NVARCHAR(15)    NULL,
    GioiTinh        NVARCHAR(5)     NULL,
    MaSoThue        NVARCHAR(20)    NULL,
    
    CONSTRAINT PK_KhachHang PRIMARY KEY (MaKhachHang)
);

-- Bảng Nhà Cung Cấp
CREATE TABLE NhaCungCap (
    MaNhaCungCap    NVARCHAR(20)    NOT NULL,
    TenNhaCungCap   NVARCHAR(100)   NOT NULL,
    DiaChi          NVARCHAR(200)   NULL,
    SoDienThoai     NVARCHAR(15)    NULL,
    
    CONSTRAINT PK_NhaCungCap PRIMARY KEY (MaNhaCungCap)
);

-- Bảng Kho
CREATE TABLE Kho (
    MaKho   NVARCHAR(20)    NOT NULL,
    TenKho  NVARCHAR(100)   NOT NULL,
    
    CONSTRAINT PK_Kho PRIMARY KEY (MaKho)
);

-- Bảng Sản Phẩm (Gồm mã vạch và định mức tồn kho)
CREATE TABLE SanPham (
    MaSanPham           NVARCHAR(20)    NOT NULL,
    TenSanPham          NVARCHAR(150)   NOT NULL,
    DonViTinh           NVARCHAR(20)    NULL,
    DonGia              DECIMAL(18, 2)  NOT NULL DEFAULT 0,
    MaVach              NVARCHAR(50)    NULL,
    TonKhoBanDau        INT             NOT NULL DEFAULT 0,
    MucTonToiThieu      INT             NOT NULL DEFAULT 10,
    NgayTao             DATETIME        NOT NULL DEFAULT GETDATE(),
    
    CONSTRAINT PK_SanPham PRIMARY KEY (MaSanPham)
);

-- Bảng Mã Giảm Giá
CREATE TABLE MaGiamGia (
    MaGiam          NVARCHAR(20)    NOT NULL,
    TenMa           NVARCHAR(100)   NOT NULL,
    LoaiGiam        NVARCHAR(20)    NOT NULL,   -- 'PhanTram' hoặc 'SoTien'
    GiaTri          DECIMAL(18, 2)  NOT NULL DEFAULT 0,
    NgayBatDau      DATETIME        NOT NULL DEFAULT GETDATE(),
    NgayHetHan      DATETIME        NOT NULL,
    TrangThai       NVARCHAR(20)    NOT NULL DEFAULT N'Active',
    
    CONSTRAINT PK_MaGiamGia PRIMARY KEY (MaGiam)
);

-- ============================================================
-- 2. GIAO DỊCH NHẬP - XUẤT - TRẢ
-- ============================================================

-- Hóa Đơn Nhập
CREATE TABLE HoaDonNhap (
    SoPhieuNhap     NVARCHAR(20)    NOT NULL,
    MaNhaCungCap    NVARCHAR(20)    NOT NULL,
    NgayTao         DATETIME        NOT NULL DEFAULT GETDATE(),
    
    CONSTRAINT PK_HoaDonNhap PRIMARY KEY (SoPhieuNhap),
    CONSTRAINT FK_HoaDonNhap_NhaCungCap FOREIGN KEY (MaNhaCungCap) REFERENCES NhaCungCap(MaNhaCungCap)
);

CREATE TABLE ChiTietHoaDonNhap (
    SoPhieuNhap NVARCHAR(20)    NOT NULL,
    MaKho       NVARCHAR(20)    NOT NULL,
    MaSanPham   NVARCHAR(20)    NOT NULL,
    SoLuong     INT             NOT NULL DEFAULT 0,
    DonGia      DECIMAL(18, 2)  NOT NULL DEFAULT 0,
    ChietKhau   DECIMAL(18, 2)  NOT NULL DEFAULT 0,
    ThanhTien   DECIMAL(18, 2)  NOT NULL DEFAULT 0,
    
    CONSTRAINT PK_ChiTietHoaDonNhap PRIMARY KEY (SoPhieuNhap, MaKho, MaSanPham),
    CONSTRAINT FK_CTHDN_HoaDonNhap FOREIGN KEY (SoPhieuNhap) REFERENCES HoaDonNhap(SoPhieuNhap),
    CONSTRAINT FK_CTHDN_Kho FOREIGN KEY (MaKho) REFERENCES Kho(MaKho),
    CONSTRAINT FK_CTHDN_SanPham FOREIGN KEY (MaSanPham) REFERENCES SanPham(MaSanPham)
);

-- Hóa Đơn Xuất (Gồm giảm giá và thanh toán)
CREATE TABLE HoaDonXuat (
    SoPhieuXuat     NVARCHAR(20)    NOT NULL,
    MaKhachHang     NVARCHAR(20)    NOT NULL,
    NgayTao         DATETIME        NOT NULL DEFAULT GETDATE(),
    Thue            DECIMAL(18, 2)  NOT NULL DEFAULT 0,
    GiamGia         DECIMAL(18, 2)  NOT NULL DEFAULT 0,
    TienKhachDua    DECIMAL(18, 2)  NOT NULL DEFAULT 0,
    TienThua        DECIMAL(18, 2)  NOT NULL DEFAULT 0,
    TrangThai       NVARCHAR(20)    NOT NULL DEFAULT N'Completed',
    MaGiamGia       NVARCHAR(20)    NULL,
    
    CONSTRAINT PK_HoaDonXuat PRIMARY KEY (SoPhieuXuat),
    CONSTRAINT FK_HoaDonXuat_KhachHang FOREIGN KEY (MaKhachHang) REFERENCES KhachHang(MaKhachHang)
);

CREATE TABLE ChiTietHoaDonXuat (
    SoPhieuXuat NVARCHAR(20)    NOT NULL,
    MaKho       NVARCHAR(20)    NOT NULL,
    MaSanPham   NVARCHAR(20)    NOT NULL,
    SoLuong     INT             NOT NULL DEFAULT 0,
    DonGia      DECIMAL(18, 2)  NOT NULL DEFAULT 0,
    ChietKhau   DECIMAL(18, 2)  NOT NULL DEFAULT 0,
    ThanhTien   DECIMAL(18, 2)  NOT NULL DEFAULT 0,
    
    CONSTRAINT PK_ChiTietHoaDonXuat PRIMARY KEY (SoPhieuXuat, MaKho, MaSanPham),
    CONSTRAINT FK_CTHDX_HoaDonXuat FOREIGN KEY (SoPhieuXuat) REFERENCES HoaDonXuat(SoPhieuXuat),
    CONSTRAINT FK_CTHDX_Kho FOREIGN KEY (MaKho) REFERENCES Kho(MaKho),
    CONSTRAINT FK_CTHDX_SanPham FOREIGN KEY (MaSanPham) REFERENCES SanPham(MaSanPham)
);

-- Trả Hàng
CREATE TABLE TraHang (
    MaTraHang       NVARCHAR(20)    NOT NULL,
    SoPhieuXuat     NVARCHAR(20)    NOT NULL,
    NgayTra         DATETIME        NOT NULL DEFAULT GETDATE(),
    LyDo            NVARCHAR(500)   NULL,
    TongTienHoan    DECIMAL(18, 2)  NOT NULL DEFAULT 0,
    
    CONSTRAINT PK_TraHang PRIMARY KEY (MaTraHang),
    CONSTRAINT FK_TraHang_HoaDonXuat FOREIGN KEY (SoPhieuXuat) REFERENCES HoaDonXuat(SoPhieuXuat)
);

CREATE TABLE ChiTietTraHang (
    MaTraHang       NVARCHAR(20)    NOT NULL,
    MaSanPham       NVARCHAR(20)    NOT NULL,
    MaKho           NVARCHAR(20)    NOT NULL,
    SoLuong         INT             NOT NULL DEFAULT 0,
    DonGia          DECIMAL(18, 2)  NOT NULL DEFAULT 0,
    ThanhTien       DECIMAL(18, 2)  NOT NULL DEFAULT 0,
    
    CONSTRAINT PK_ChiTietTraHang PRIMARY KEY (MaTraHang, MaSanPham, MaKho),
    CONSTRAINT FK_CTTH_TraHang FOREIGN KEY (MaTraHang) REFERENCES TraHang(MaTraHang),
    CONSTRAINT FK_CTTH_SanPham FOREIGN KEY (MaSanPham) REFERENCES SanPham(MaSanPham),
    CONSTRAINT FK_CTTH_Kho FOREIGN KEY (MaKho) REFERENCES Kho(MaKho)
);

-- ============================================================
-- 3. DỮ LIỆU MẪU (Demo Data)
-- ============================================================

-- Tài khoản
INSERT INTO TaiKhoan (Username, Password, HoTen, DiaChi, NgaySinh, SoDienThoai, GioiTinh, VaiTro)
VALUES (N'admin', N'$2b$10$ob0Txs4hHwkdMwz3kCYK4.XDm6GHPbGwE3r07gjUj81k.F/iHRpQa', N'Quản trị viên', N'Hà Nội', '1990-01-01', N'0123456789', N'Nam', N'Admin');
INSERT INTO TaiKhoan (Username, Password, HoTen, DiaChi, NgaySinh, SoDienThoai, GioiTinh, VaiTro)
VALUES (N'user', N'$2b$10$oCcgf80lAHpmOUXPke2YQ.i.iVnHK4tl.pceDEeX8E74lpni8L2X2', N'Nhân viên bán hàng', N'TP.HCM', '1995-05-15', N'0987654321', N'Nữ', N'NhanVien');

-- Danh mục
INSERT INTO Kho (MaKho, TenKho) VALUES (N'KHO01', N'Kho chính'), (N'KHO02', N'Kho phụ');
INSERT INTO NhaCungCap (MaNhaCungCap, TenNhaCungCap, DiaChi, SoDienThoai) VALUES (N'NCC01', N'Công ty TNHH ABC', N'Hà Nội', N'0281234567');
INSERT INTO KhachHang (MaKhachHang, TenKhachHang, DiaChi, SoDienThoai, GioiTinh) VALUES (N'KH01', N'Nguyễn Văn A', N'TP.HCM', N'0901234567', N'Nam');
INSERT INTO SanPham (MaSanPham, TenSanPham, DonViTinh, DonGia, TonKhoBanDau)  VALUES (N'SP01', N'Bút bi Thiên Long', N'Cây', 5000, 100);
INSERT INTO SanPham (MaSanPham, TenSanPham, DonViTinh, DonGia, TonKhoBanDau)  VALUES (N'SP02', N'Vở Campus', N'Quyển', 15000, 50);

-- Mã giảm giá
INSERT INTO MaGiamGia VALUES (N'SALE10', N'Giảm 10%', N'PhanTram', 10, GETDATE(), DATEADD(YEAR, 1, GETDATE()), N'Active');

GO
PRINT N'===== TẠO CƠ SỞ DỮ LIỆU V3 THÀNH CÔNG! =====';
