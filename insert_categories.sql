USE QuanLyBanHang;
IF NOT EXISTS (SELECT * FROM DanhMuc WHERE MaDanhMuc = 'DM01') INSERT INTO DanhMuc (MaDanhMuc, TenDanhMuc) VALUES ('DM01', N'Laptop & Máy tính');
IF NOT EXISTS (SELECT * FROM DanhMuc WHERE MaDanhMuc = 'DM02') INSERT INTO DanhMuc (MaDanhMuc, TenDanhMuc) VALUES ('DM02', N'Điện thoại & Máy tính bảng');
IF NOT EXISTS (SELECT * FROM DanhMuc WHERE MaDanhMuc = 'DM03') INSERT INTO DanhMuc (MaDanhMuc, TenDanhMuc) VALUES ('DM03', N'Linh kiện máy tính');
IF NOT EXISTS (SELECT * FROM DanhMuc WHERE MaDanhMuc = 'DM04') INSERT INTO DanhMuc (MaDanhMuc, TenDanhMuc) VALUES ('DM04', N'Phụ kiện Gaming');
IF NOT EXISTS (SELECT * FROM DanhMuc WHERE MaDanhMuc = 'DM05') INSERT INTO DanhMuc (MaDanhMuc, TenDanhMuc) VALUES ('DM05', N'Thiết bị mạng & Văn phòng');
GO
