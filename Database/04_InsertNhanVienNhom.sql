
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
