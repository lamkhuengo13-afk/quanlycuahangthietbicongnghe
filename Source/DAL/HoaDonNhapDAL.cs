using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using QuanLyCuaHangThietBiCongNghe.DTO;

namespace QuanLyCuaHangThietBiCongNghe.DAL
{
    public class HoaDonNhapDAL
    {
        public DataTable GetSuppliers()
        {
            const string sql = @"
                SELECT MaNhaCungCap, TenNhaCungCap
                FROM dbo.NhaCungCap
                WHERE TrangThai = 1
                ORDER BY TenNhaCungCap;";

            return ExecuteTable(sql);
        }

        public DataTable GetEmployees()
        {
            const string sql = @"
                SELECT MaNhanVien, HoTen
                FROM dbo.NhanVien
                WHERE TrangThai = 1
                ORDER BY HoTen;";

            return ExecuteTable(sql);
        }

        public DataTable GetProducts()
        {
            const string sql = @"
                SELECT MaSanPham, TenSanPham, GiaBan, SoLuongTon
                FROM dbo.SanPham
                WHERE TrangThai = 1
                ORDER BY TenSanPham;";

            return ExecuteTable(sql);
        }

        private DataTable ExecuteTable(string sql)
        {
            using (SqlConnection connection = DbConnectionFactory.CreateConnection())
            using (SqlDataAdapter adapter = new SqlDataAdapter(sql, connection))
            {
                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        public string GetNextReceiptCode()
        {
            const string sql = @"
                SELECT ISNULL(MAX(TRY_CONVERT(INT, SUBSTRING(MaHoaDonNhap, 3, 8))), 0) + 1
                FROM dbo.HoaDonNhapHang
                WHERE MaHoaDonNhap LIKE 'PN%';";

            using (SqlConnection connection = DbConnectionFactory.CreateConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                connection.Open();
                int nextNumber = Convert.ToInt32(command.ExecuteScalar());
                return "PN" + nextNumber.ToString("D3");
            }
        }

        public bool SaveReceipt(
            HoaDonNhapDTO receipt,
            List<ChiTietHoaDonNhapDTO> details,
            out string message)
        {
            message = string.Empty;

            if (receipt == null || details == null || details.Count == 0)
            {
                message = "Thông tin phiếu nhập hoặc danh sách sản phẩm không hợp lệ.";
                return false;
            }

            using (SqlConnection connection = DbConnectionFactory.CreateConnection())
            {
                connection.Open();

                using (SqlTransaction transaction =
                    connection.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        // Khóa bảng trong transaction để tránh hai phiếu sinh trùng mã.
                        const string codeSql = @"
                            SELECT ISNULL(MAX(TRY_CONVERT(INT, SUBSTRING(MaHoaDonNhap, 3, 8))), 0) + 1
                            FROM dbo.HoaDonNhapHang WITH (UPDLOCK, HOLDLOCK)
                            WHERE MaHoaDonNhap LIKE 'PN%';";

                        int nextNumber;
                        using (SqlCommand codeCommand =
                            new SqlCommand(codeSql, connection, transaction))
                        {
                            nextNumber = Convert.ToInt32(codeCommand.ExecuteScalar());
                        }

                        string generatedCode = "PN" + nextNumber.ToString("D3");
                        receipt.MaHoaDonNhap = generatedCode;

                        decimal total = 0;
                        foreach (ChiTietHoaDonNhapDTO detail in details)
                        {
                            if (detail == null ||
                                string.IsNullOrWhiteSpace(detail.MaSanPham) ||
                                detail.SoLuong <= 0 ||
                                detail.GiaNhap < 0)
                            {
                                throw new InvalidOperationException(
                                    "Chi tiết nhập hàng có dữ liệu không hợp lệ.");
                            }

                            detail.MaHoaDonNhap = generatedCode;
                            detail.ThanhTien = detail.SoLuong * detail.GiaNhap;
                            total += detail.ThanhTien;
                        }

                        receipt.TongTien = total;
                        receipt.TrangThai = "Completed";

                        const string insertHeader = @"
                            INSERT INTO dbo.HoaDonNhapHang
                                (MaHoaDonNhap, MaNhaCungCap, MaNhanVien,
                                 NgayNhap, TongTien, TrangThai)
                            VALUES
                                (@MaHoaDonNhap, @MaNhaCungCap, @MaNhanVien,
                                 @NgayNhap, @TongTien, @TrangThai);";

                        using (SqlCommand command =
                            new SqlCommand(insertHeader, connection, transaction))
                        {
                            command.Parameters.Add("@MaHoaDonNhap", SqlDbType.VarChar, 10)
                                .Value = receipt.MaHoaDonNhap;
                            command.Parameters.Add("@MaNhaCungCap", SqlDbType.VarChar, 10)
                                .Value = receipt.MaNhaCungCap;
                            command.Parameters.Add("@MaNhanVien", SqlDbType.VarChar, 10)
                                .Value = receipt.MaNhanVien;
                            command.Parameters.Add("@NgayNhap", SqlDbType.DateTime2)
                                .Value = receipt.NgayNhap;
                            command.Parameters.Add("@TongTien", SqlDbType.Decimal).Value = total;
                            command.Parameters["@TongTien"].Precision = 18;
                            command.Parameters["@TongTien"].Scale = 2;
                            command.Parameters.Add("@TrangThai", SqlDbType.VarChar, 20)
                                .Value = receipt.TrangThai;
                            command.ExecuteNonQuery();
                        }

                        const string insertDetail = @"
                            INSERT INTO dbo.ChiTietHoaDonNhap
                                (MaHoaDonNhap, MaSanPham, SoLuong, GiaNhap, ThanhTien)
                            VALUES
                                (@MaHoaDonNhap, @MaSanPham, @SoLuong, @GiaNhap, @ThanhTien);";

                        const string updateStock = @"
                            UPDATE dbo.SanPham
                            SET SoLuongTon = SoLuongTon + @SoLuong
                            WHERE MaSanPham = @MaSanPham AND TrangThai = 1;";

                        foreach (ChiTietHoaDonNhapDTO detail in details)
                        {
                            using (SqlCommand command =
                                new SqlCommand(insertDetail, connection, transaction))
                            {
                                command.Parameters.Add("@MaHoaDonNhap", SqlDbType.VarChar, 10)
                                    .Value = generatedCode;
                                command.Parameters.Add("@MaSanPham", SqlDbType.VarChar, 10)
                                    .Value = detail.MaSanPham;
                                command.Parameters.Add("@SoLuong", SqlDbType.Int)
                                    .Value = detail.SoLuong;
                                AddMoneyParameter(command, "@GiaNhap", detail.GiaNhap);
                                AddMoneyParameter(command, "@ThanhTien", detail.ThanhTien);
                                command.ExecuteNonQuery();
                            }

                            using (SqlCommand command =
                                new SqlCommand(updateStock, connection, transaction))
                            {
                                command.Parameters.Add("@MaSanPham", SqlDbType.VarChar, 10)
                                    .Value = detail.MaSanPham;
                                command.Parameters.Add("@SoLuong", SqlDbType.Int)
                                    .Value = detail.SoLuong;

                                if (command.ExecuteNonQuery() != 1)
                                {
                                    throw new InvalidOperationException(
                                        "Không tìm thấy sản phẩm đang kinh doanh: " +
                                        detail.MaSanPham);
                                }
                            }
                        }

                        transaction.Commit();
                        message = "Lưu phiếu nhập " + generatedCode +
                                  " thành công. Tổng tiền: " + total.ToString("N0") +
                                  " VNĐ. Tồn kho đã được cập nhật.";
                        return true;
                    }
                    catch (Exception ex)
                    {
                        try { transaction.Rollback(); } catch { }
                        message = "Không thể lưu phiếu nhập: " + ex.Message;
                        return false;
                    }
                }
            }
        }

        private static void AddMoneyParameter(
            SqlCommand command, string parameterName, decimal value)
        {
            SqlParameter parameter =
                command.Parameters.Add(parameterName, SqlDbType.Decimal);
            parameter.Precision = 18;
            parameter.Scale = 2;
            parameter.Value = value;
        }
    }
}
