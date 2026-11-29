
using Microsoft.Data.SqlClient;
using System.Data;

namespace QuanLyCuaHangThietBiCongNghe.DAL
{
    public class NhaCungCapDAL
    {
        public DataTable GetAll()
        {
            DataTable dataTable = new DataTable();

            string query = @"
                SELECT
                    MaNhaCungCap,
                    TenNhaCungCap,
                    SoDienThoai,
                    Email,
                    DiaChi
                FROM NhaCungCap
                WHERE TrangThai = 1
                ORDER BY TenNhaCungCap;";

            using (SqlConnection connection =
                   DbConnectionFactory.CreateConnection())
            using (SqlCommand command =
                   new SqlCommand(query, connection))
            using (SqlDataAdapter adapter =
                   new SqlDataAdapter(command))
            {
                adapter.Fill(dataTable);
            }

            return dataTable;
        }
    }
}
