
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

            Application.Run(new FrmNhapHang());
        }
    }
}
