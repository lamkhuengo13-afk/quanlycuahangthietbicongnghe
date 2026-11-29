using System;
using System.Collections.Generic;
using System.Data;
using QuanLyCuaHangThietBiCongNghe.DAL;
using QuanLyCuaHangThietBiCongNghe.DTO;

namespace QuanLyCuaHangThietBiCongNghe.BUS
{
    public class HoaDonNhapBUS
    {
        private readonly HoaDonNhapDAL _dal = new HoaDonNhapDAL();

        public DataTable GetSuppliers()
        {
            return _dal.GetSuppliers();
        }

        public DataTable GetEmployees()
        {
            return _dal.GetEmployees();
        }

        public DataTable GetProducts()
        {
            return _dal.GetProducts();
        }

        public string GetNextReceiptCode()
        {
            return _dal.GetNextReceiptCode();
        }

        public bool SaveReceipt(
            HoaDonNhapDTO receipt,
            List<ChiTietHoaDonNhapDTO> details,
            out string message)
        {
            if (receipt == null)
            {
                message = "Thông tin phiếu nhập không được để trống.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(receipt.MaNhaCungCap) ||
                string.IsNullOrWhiteSpace(receipt.MaNhanVien))
            {
                message = "Vui lòng chọn nhà cung cấp và nhân viên lập phiếu.";
                return false;
            }

            if (details == null || details.Count == 0)
            {
                message = "Phiếu nhập phải có ít nhất một sản phẩm.";
                return false;
            }

            foreach (ChiTietHoaDonNhapDTO detail in details)
            {
                if (detail == null ||
                    string.IsNullOrWhiteSpace(detail.MaSanPham) ||
                    detail.SoLuong <= 0 ||
                    detail.GiaNhap < 0)
                {
                    message = "Số lượng phải lớn hơn 0 và giá nhập không được âm.";
                    return false;
                }
            }

            return _dal.SaveReceipt(receipt, details, out message);
        }
    }
}
