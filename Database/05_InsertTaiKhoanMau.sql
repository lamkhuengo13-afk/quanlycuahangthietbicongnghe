
USE QuanLyCuaHangThietBiCongNghe;
GO

SET XACT_ABORT ON;

BEGIN TRANSACTION;

-- Kiem tra tai khoan khong bi trung ma, nhan vien hoac ten dang nhap.
IF EXISTS (
    SELECT 1 FROM dbo.TaiKhoan
    WHERE MaTaiKhoan = 'TK001'
       OR MaNhanVien = 'NV004'
       OR TenDangNhap = 'khuenv'
)
AND NOT EXISTS (
    SELECT 1 FROM dbo.TaiKhoan
    WHERE MaTaiKhoan = 'TK001'
      AND MaNhanVien = 'NV004'
      AND TenDangNhap = 'khuenv'
      AND MatKhauHash = 'PBKDF2$100000$NqUPFx6z0KfBVJjgC8/vYg==$SvysjuvnQI5q7oST93OBRBCtmkCkZLG0M7mipDhP18c='
      AND VaiTro = 'Manager'
      AND TrangThai = 1
)
    THROW 50001, N'TK001 hoac NV004 hoac khuenv da ton tai voi du lieu khac.', 1;

IF EXISTS (
    SELECT 1 FROM dbo.TaiKhoan
    WHERE MaTaiKhoan = 'TK002'
       OR MaNhanVien = 'NV005'
       OR TenDangNhap = 'dongtn'
)
AND NOT EXISTS (
    SELECT 1 FROM dbo.TaiKhoan
    WHERE MaTaiKhoan = 'TK002'
      AND MaNhanVien = 'NV005'
      AND TenDangNhap = 'dongtn'
      AND MatKhauHash = 'PBKDF2$100000$6cG/aQJUKYNPMHTBTxZPsw==$kXg1TpeGWGnc0lfKVLzLE1AzkF8E/P4Nrolkfp4cSno='
      AND VaiTro = 'Employee'
      AND TrangThai = 1
)
    THROW 50002, N'TK002 hoac NV005 hoac dongtn da ton tai voi du lieu khac.', 1;

IF EXISTS (
    SELECT 1 FROM dbo.TaiKhoan
    WHERE MaTaiKhoan = 'TK003'
       OR MaNhanVien = 'NV006'
       OR TenDangNhap = 'linhnh'
)
AND NOT EXISTS (
    SELECT 1 FROM dbo.TaiKhoan
    WHERE MaTaiKhoan = 'TK003'
      AND MaNhanVien = 'NV006'
      AND TenDangNhap = 'linhnh'
      AND MatKhauHash = 'PBKDF2$100000$j2s5GBMv2apb7DeZ7mzeLw==$ZPlnhxWntcrPzdvnEhsrZpB34LgNcrIgJywRkOGVtXQ='
      AND VaiTro = 'Employee'
      AND TrangThai = 1
)
    THROW 50003, N'TK003 hoac NV006 hoac linhnh da ton tai voi du lieu khac.', 1;

-- Tai khoan Quan ly
IF NOT EXISTS (
    SELECT 1 FROM dbo.TaiKhoan
    WHERE MaTaiKhoan = 'TK001'
      AND MaNhanVien = 'NV004'
      AND TenDangNhap = 'khuenv'
)
BEGIN
    INSERT INTO dbo.TaiKhoan
    (MaTaiKhoan, MaNhanVien, TenDangNhap, MatKhauHash, VaiTro, TrangThai, NgayTao)
    VALUES
    ('TK001', 'NV004', 'khuenv',
     'PBKDF2$100000$NqUPFx6z0KfBVJjgC8/vYg==$SvysjuvnQI5q7oST93OBRBCtmkCkZLG0M7mipDhP18c=',
     'Manager', 1, '2026-11-30T01:45:53.5780103');
END;

-- Tai khoan nhan vien Dong
IF NOT EXISTS (
    SELECT 1 FROM dbo.TaiKhoan
    WHERE MaTaiKhoan = 'TK002'
      AND MaNhanVien = 'NV005'
      AND TenDangNhap = 'dongtn'
)
BEGIN
    INSERT INTO dbo.TaiKhoan
    (MaTaiKhoan, MaNhanVien, TenDangNhap, MatKhauHash, VaiTro, TrangThai, NgayTao)
    VALUES
    ('TK002', 'NV005', 'dongtn',
     'PBKDF2$100000$6cG/aQJUKYNPMHTBTxZPsw==$kXg1TpeGWGnc0lfKVLzLE1AzkF8E/P4Nrolkfp4cSno=',
     'Employee', 1, '2026-11-30T01:48:50.9775123');
END;

-- Tai khoan nhan vien Linh
IF NOT EXISTS (
    SELECT 1 FROM dbo.TaiKhoan
    WHERE MaTaiKhoan = 'TK003'
      AND MaNhanVien = 'NV006'
      AND TenDangNhap = 'linhnh'
)
BEGIN
    INSERT INTO dbo.TaiKhoan
    (MaTaiKhoan, MaNhanVien, TenDangNhap, MatKhauHash, VaiTro, TrangThai, NgayTao)
    VALUES
    ('TK003', 'NV006', 'linhnh',
     'PBKDF2$100000$j2s5GBMv2apb7DeZ7mzeLw==$ZPlnhxWntcrPzdvnEhsrZpB34LgNcrIgJywRkOGVtXQ=',
     'Employee', 1, '2026-11-30T01:49:03.8535957');
END;

COMMIT TRANSACTION;
GO

-- Kiem tra ket qua
SELECT
    MaTaiKhoan,
    MaNhanVien,
    TenDangNhap,
    VaiTro,
    TrangThai,
    NgayTao
FROM dbo.TaiKhoan
ORDER BY MaTaiKhoan;
GO
