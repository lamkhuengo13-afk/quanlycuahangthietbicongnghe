
USE QuanLyCuaHangThietBiCongNghe;
GO

SET XACT_ABORT ON;

BEGIN TRANSACTION;

-- NV004: Ngo Lam Khue
IF NOT EXISTS (
    SELECT 1 FROM dbo.NhanVien
    WHERE MaNhanVien = 'NV004'
)
BEGIN
    INSERT INTO dbo.NhanVien
    (
        MaNhanVien, HoTen, NgaySinh, GioiTinh,
        SoDienThoai, Email, DiaChi, NgayVaoLam, TrangThai
    )
    VALUES
    (
        'NV004', N'Ngô Lam Khuê', '2005-03-15', N'Nữ',
        '0900000004', N'khuenv004@example.com',
        N'Hà Nội', '2026-11-30', 1
    );
END;

-- NV005: Tran Nhat Dong
IF NOT EXISTS (
    SELECT 1 FROM dbo.NhanVien
    WHERE MaNhanVien = 'NV005'
)
BEGIN
    INSERT INTO dbo.NhanVien
    (
        MaNhanVien, HoTen, NgaySinh, GioiTinh,
        SoDienThoai, Email, DiaChi, NgayVaoLam, TrangThai
    )
    VALUES
    (
        'NV005', N'Trần Nhật Đông', '2005-07-20', N'Nam',
        '0900000005', N'dongnv005@example.com',
        N'Hà Nội', '2026-11-30', 1
    );
END;

-- NV006: Nguyen Thi Hong Linh
IF NOT EXISTS (
    SELECT 1 FROM dbo.NhanVien
    WHERE MaNhanVien = 'NV006'
)
BEGIN
    INSERT INTO dbo.NhanVien
    (
        MaNhanVien, HoTen, NgaySinh, GioiTinh,
        SoDienThoai, Email, DiaChi, NgayVaoLam, TrangThai
    )
    VALUES
    (
        'NV006', N'Nguyễn Thị Hồng Linh', '2005-11-10', N'Nữ',
        '0900000006', N'linhnv006@example.com',
        N'Hà Nội', '2026-11-30', 1
    );
END;

COMMIT TRANSACTION;
GO

-- Nha cung cap va san pham mau (ton kho = 0, tang khi lap phieu nhap)
SET XACT_ABORT ON;

BEGIN TRANSACTION;

-- NCC001
IF NOT EXISTS (
    SELECT 1 FROM dbo.NhaCungCap
    WHERE MaNhaCungCap = 'NCC001'
)
BEGIN
    INSERT INTO dbo.NhaCungCap
    (MaNhaCungCap, TenNhaCungCap, SoDienThoai, Email, DiaChi, TrangThai)
    VALUES
    ('NCC001', N'Công ty Thiết bị số Hà Nội', '0911000001',
     N'ncc001@example.com', N'Hà Nội', 1);
END;

-- NCC002
IF NOT EXISTS (
    SELECT 1 FROM dbo.NhaCungCap
    WHERE MaNhaCungCap = 'NCC002'
)
BEGIN
    INSERT INTO dbo.NhaCungCap
    (MaNhaCungCap, TenNhaCungCap, SoDienThoai, Email, DiaChi, TrangThai)
    VALUES
    ('NCC002', N'Công ty Phụ kiện máy tính Miền Bắc', '0911000002',
     N'ncc002@example.com', N'Bắc Ninh', 1);
END;

-- SP001
IF NOT EXISTS (
    SELECT 1 FROM dbo.SanPham
    WHERE MaSanPham = 'SP001'
)
BEGIN
    INSERT INTO dbo.SanPham
    (MaSanPham, TenSanPham, LoaiSanPham, ThuongHieu, DonViTinh, GiaBan, SoLuongTon, TrangThai)
    VALUES
    ('SP001', N'Chuột không dây M185', N'Chuột máy tính', N'Logitech',
     N'Chiếc', 300000, 0, 1);
END;

-- SP002
IF NOT EXISTS (
    SELECT 1 FROM dbo.SanPham
    WHERE MaSanPham = 'SP002'
)
BEGIN
    INSERT INTO dbo.SanPham
    (MaSanPham, TenSanPham, LoaiSanPham, ThuongHieu, DonViTinh, GiaBan, SoLuongTon, TrangThai)
    VALUES
    ('SP002', N'Màn hình 24 inch', N'Màn hình', N'Dell',
     N'Chiếc', 2500000, 0, 1);
END;

COMMIT TRANSACTION;
GO
