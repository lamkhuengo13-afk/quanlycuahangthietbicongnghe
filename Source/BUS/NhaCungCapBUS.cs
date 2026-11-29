
using System.Data;
using QuanLyCuaHangThietBiCongNghe.DAL;

namespace QuanLyCuaHangThietBiCongNghe.BUS
{
    public class NhaCungCapBUS
    {
        private readonly NhaCungCapDAL nhaCungCapDAL;

        public NhaCungCapBUS()
        {
            nhaCungCapDAL = new NhaCungCapDAL();
        }

        public DataTable GetAll()
        {
            return nhaCungCapDAL.GetAll();
        }
    }
}
