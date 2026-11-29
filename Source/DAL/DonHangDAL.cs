using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using QuanLyCuaHangThietBiCongNghe.DTO;

namespace QuanLyCuaHangThietBiCongNghe.DAL
{
    public class DonHangDAL
    {
        public string TaoMaDonHangMoi()
        {
            using (SqlConnection conn = DbConnectionFactory.CreateConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM DonHang", conn);
                int count = (int)cmd.ExecuteScalar() + 1;
                return "DH" + count.ToString("D3");
            }
        }

        public DataTable LayDanhSachKhachHang()
        {
            using (SqlConnection conn = DbConnectionFactory.CreateConnection())
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT MaKhachHang, HoTen + ' - ' + SoDienThoai AS HienThi FROM KhachHang", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public DataTable TimKiemSanPhamConHang(string tuKhoa)
        {
            using (SqlConnection conn = DbConnectionFactory.CreateConnection())
            {
                string sql = @"SELECT MaSanPham AS [Mã SP], TenSanPham AS [Tên sản phẩm], GiaBan AS [Giá bán (VNĐ)], SoLuongTon AS [Tồn kho]
                               FROM SanPham
                               WHERE TrangThai = 1 AND SoLuongTon > 0 AND (MaSanPham LIKE @kw OR TenSanPham LIKE @kw)";
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                da.SelectCommand.Parameters.AddWithValue("@kw", "%" + tuKhoa + "%");
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public bool LuuDonHang(DonHangDTO donHang, List<ChiTietDonHangDTO> danhSachChiTiet)
        {
            using (SqlConnection conn = DbConnectionFactory.CreateConnection())
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();
                try
                {
                    string sqlDH = @"INSERT INTO DonHang (MaDonHang, MaKhachHang, MaNhanVien, NgayLap, TongTien, TrangThai)
                                     VALUES (@MaDH, @MaKH, @MaNV, @NgayLap, @TongTien, 'Completed')";
                    using (SqlCommand cmdDH = new SqlCommand(sqlDH, conn, tran))
                    {
                        cmdDH.Parameters.AddWithValue("@MaDH", donHang.MaDonHang);
                        cmdDH.Parameters.AddWithValue("@MaKH", string.IsNullOrEmpty(donHang.MaKhachHang) ? (object)DBNull.Value : donHang.MaKhachHang);
                        cmdDH.Parameters.AddWithValue("@MaNV", donHang.MaNhanVien);
                        cmdDH.Parameters.AddWithValue("@NgayLap", donHang.NgayLap);
                        cmdDH.Parameters.AddWithValue("@TongTien", donHang.TongTien);
                        cmdDH.ExecuteNonQuery();
                    }

                    foreach (var item in danhSachChiTiet)
                    {
                        string sqlCT = @"INSERT INTO ChiTietDonHang (MaDonHang, MaSanPham, SoLuong, DonGiaBan, ThanhTien)
                                         VALUES (@MaDH, @MaSP, @SL, @DonGia, @ThanhTien)";
                        using (SqlCommand cmdCT = new SqlCommand(sqlCT, conn, tran))
                        {
                            cmdCT.Parameters.AddWithValue("@MaDH", donHang.MaDonHang);
                            cmdCT.Parameters.AddWithValue("@MaSP", item.MaSanPham);
                            cmdCT.Parameters.AddWithValue("@SL", item.SoLuong);
                            cmdCT.Parameters.AddWithValue("@DonGia", item.DonGiaBan);
                            cmdCT.Parameters.AddWithValue("@ThanhTien", item.ThanhTien);
                            cmdCT.ExecuteNonQuery();
                        }

                        string sqlKho = "UPDATE SanPham SET SoLuongTon = SoLuongTon - @SL WHERE MaSanPham = @MaSP AND SoLuongTon >= @SL";
                        using (SqlCommand cmdKho = new SqlCommand(sqlKho, conn, tran))
                        {
                            cmdKho.Parameters.AddWithValue("@SL", item.SoLuong);
                            cmdKho.Parameters.AddWithValue("@MaSP", item.MaSanPham);
                            if (cmdKho.ExecuteNonQuery() == 0)
                                throw new Exception($"Sản phẩm {item.MaSanPham} không đủ số lượng tồn kho!");
                        }
                    }

                    tran.Commit();
                    return true;
                }
                catch
                {
                    tran.Rollback();
                    throw;
                }
            }
        }
    }
}