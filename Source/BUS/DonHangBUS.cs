using System;
using System.Collections.Generic;
using System.Data;
using QuanLyCuaHangThietBiCongNghe.DAL;
using QuanLyCuaHangThietBiCongNghe.DTO;

namespace QuanLyCuaHangThietBiCongNghe.BUS
{
    public class DonHangBUS
    {
        private readonly DonHangDAL _dal = new DonHangDAL();

        public string TaoMaDonHangMoi() => _dal.TaoMaDonHangMoi();
        public DataTable LayDanhSachKhachHang() => _dal.LayDanhSachKhachHang();
        public DataTable TimKiemSanPhamConHang(string tuKhoa) => _dal.TimKiemSanPhamConHang(tuKhoa);

        public bool TaoDonHang(DonHangDTO donHang, List<ChiTietDonHangDTO> chiTiet)
        {
            if (chiTiet == null || chiTiet.Count == 0)
                throw new Exception("Đơn hàng phải có ít nhất một sản phẩm!");
            return _dal.LuuDonHang(donHang, chiTiet);
        }
    }
}