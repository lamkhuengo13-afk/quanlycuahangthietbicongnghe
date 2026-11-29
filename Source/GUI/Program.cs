
using System;
using System.Windows.Forms;
using QuanLyCuaHangThietBiCongNghe.GUI.Forms;

namespace QuanLyCuaHangThietBiCongNghe
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Khởi chạy hệ thống từ màn hình đăng nhập.
            Application.Run(new FrmLogin());
        }
    }
}
