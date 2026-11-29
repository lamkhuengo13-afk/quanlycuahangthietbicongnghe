using System;
using System.Data;
using System.Security.Cryptography;
using System.Text;
using QuanLyCuaHangThietBiCongNghe.DAL;
using QuanLyCuaHangThietBiCongNghe.DTO;

namespace QuanLyCuaHangThietBiCongNghe.BUS
{
    public class TaiKhoanBUS
    {
        private readonly TaiKhoanDAL _dal = new TaiKhoanDAL();

        public static string BamMatKhauSHA256(string matKhau)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(matKhau));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                    builder.Append(b.ToString("x2"));
                return builder.ToString();
            }
        }

        public TaiKhoanDTO DangNhap(string tenDangNhap, string matKhau)
        {
            if (string.IsNullOrWhiteSpace(tenDangNhap) || string.IsNullOrWhiteSpace(matKhau))
                throw new Exception("Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu!");

            string hash = BamMatKhauSHA256(matKhau.Trim());
            return _dal.DangNhap(tenDangNhap.Trim(), hash);
        }

        public DataTable LayNhanVienChuaCoTaiKhoan() => _dal.LayNhanVienChuaCoTaiKhoan();

        public string DangKyTaiKhoan(string maNhanVien, string tenDangNhap, string matKhau, string xacNhanMatKhau)
        {
            if (string.IsNullOrWhiteSpace(maNhanVien)) return "Vui lòng chọn nhân viên!";
            if (string.IsNullOrWhiteSpace(tenDangNhap) || string.IsNullOrWhiteSpace(matKhau))
                return "Vui lòng nhập đầy đủ thông tin tài khoản!";
            if (matKhau != xacNhanMatKhau) return "Mật khẩu xác nhận không trùng khớp!";
            if (_dal.KiemTraTonTaiTenDangNhap(tenDangNhap.Trim()))
                return "Tên đăng nhập đã tồn tại, vui lòng chọn tên khác!";

            TaiKhoanDTO tk = new TaiKhoanDTO
            {
                MaNhanVien = maNhanVien,
                TenDangNhap = tenDangNhap.Trim(),
                MatKhauHash = BamMatKhauSHA256(matKhau.Trim())
            };

            return _dal.DangKyTaiKhoan(tk) ? "OK" : "Đăng ký tài khoản thất bại!";
        }
    }
}