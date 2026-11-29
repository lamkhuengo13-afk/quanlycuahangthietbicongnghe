using System;

namespace QuanLyCuaHangThietBiCongNghe.DTO
{
    public class DonHangDTO
    {
        public string MaDonHang { get; set; }
        public string MaKhachHang { get; set; }
        public string MaNhanVien { get; set; }
        public DateTime NgayLap { get; set; }
        public decimal TongTien { get; set; }
        public string TrangThai { get; set; }
    }
}