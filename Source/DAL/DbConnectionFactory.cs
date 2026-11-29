using Microsoft.Data.SqlClient;

namespace QuanLyCuaHangThietBiCongNghe.DAL
{
    public static class DbConnectionFactory
    {
        private static readonly string ConnectionString =
            @"Data Source=DESKTOP-77LDJ9V\SQLEXPRESS;Initial Catalog=QuanLyCuaHangThietBiCongNghe;Integrated Security=True;TrustServerCertificate=True";

        public static SqlConnection CreateConnection()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}