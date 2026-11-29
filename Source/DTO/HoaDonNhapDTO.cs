using System;

namespace QuanLyCuaHangThietBiCongNghe.DTO
{
    public class HoaDonNhapDTO
    {
        public string MaHoaDonNhap { get; set; }
        public string MaNhaCungCap { get; set; }
        public string MaNhanVien { get; set; }
        public DateTime NgayNhap { get; set; }
        public decimal TongTien { get; set; }
        public string TrangThai { get; set; } = "Completed";
    }
}
