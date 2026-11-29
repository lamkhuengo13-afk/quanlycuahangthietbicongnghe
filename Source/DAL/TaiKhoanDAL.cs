using System;
using System.Data;
using Microsoft.Data.SqlClient;
using QuanLyCuaHangThietBiCongNghe.DTO;

namespace QuanLyCuaHangThietBiCongNghe.DAL
{
    public class TaiKhoanDAL
    {
        public TaiKhoanDTO DangNhap(string tenDangNhap, string matKhauHash)
        {
            using (SqlConnection conn = DbConnectionFactory.CreateConnection())
            {
                conn.Open();
                string sql = @"SELECT tk.MaTaiKhoan, tk.MaNhanVien, nv.HoTen, tk.TenDangNhap, tk.VaiTro, tk.TrangThai
                               FROM TaiKhoan tk
                               INNER JOIN NhanVien nv ON tk.MaNhanVien = nv.MaNhanVien
                               WHERE tk.TenDangNhap = @User AND tk.MatKhauHash = @Pass AND tk.TrangThai = 1 AND nv.TrangThai = 1";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@User", tenDangNhap);
                    cmd.Parameters.AddWithValue("@Pass", matKhauHash);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new TaiKhoanDTO
                            {
                                MaTaiKhoan = reader["MaTaiKhoan"].ToString(),
                                MaNhanVien = reader["MaNhanVien"].ToString(),
                                HoTenNhanVien = reader["HoTen"].ToString(),
                                TenDangNhap = reader["TenDangNhap"].ToString(),
                                VaiTro = reader["VaiTro"].ToString(),
                                TrangThai = Convert.ToBoolean(reader["TrangThai"])
                            };
                        }
                    }
                }
            }
            return null;
        }

        public DataTable LayNhanVienChuaCoTaiKhoan()
        {
            using (SqlConnection conn = DbConnectionFactory.CreateConnection())
            {
                string sql = @"SELECT MaNhanVien, MaNhanVien + ' - ' + HoTen AS HienThi
                               FROM NhanVien
                               WHERE TrangThai = 1 AND MaNhanVien NOT IN (SELECT MaNhanVien FROM TaiKhoan)";
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public bool KiemTraTonTaiTenDangNhap(string tenDangNhap)
        {
            using (SqlConnection conn = DbConnectionFactory.CreateConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM TaiKhoan WHERE TenDangNhap = @User", conn);
                cmd.Parameters.AddWithValue("@User", tenDangNhap);
                return (int)cmd.ExecuteScalar() > 0;
            }
        }

        public bool DangKyTaiKhoan(TaiKhoanDTO tk)
        {
            using (SqlConnection conn = DbConnectionFactory.CreateConnection())
            {
                conn.Open();
                SqlCommand cmdCount = new SqlCommand("SELECT COUNT(*) FROM TaiKhoan", conn);
                int nextId = (int)cmdCount.ExecuteScalar() + 1;
                string maTK = "TK" + nextId.ToString("D3");

                string sql = @"INSERT INTO TaiKhoan (MaTaiKhoan, MaNhanVien, TenDangNhap, MatKhauHash, VaiTro, TrangThai, NgayTao)
                               VALUES (@MaTK, @MaNV, @User, @Pass, 'Employee', 1, GETDATE())";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MaTK", maTK);
                    cmd.Parameters.AddWithValue("@MaNV", tk.MaNhanVien);
                    cmd.Parameters.AddWithValue("@User", tk.TenDangNhap);
                    cmd.Parameters.AddWithValue("@Pass", tk.MatKhauHash);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}