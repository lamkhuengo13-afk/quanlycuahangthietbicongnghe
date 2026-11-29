using System;
using System.Windows.Forms;
using QuanLyCuaHangThietBiCongNghe.BUS;
using QuanLyCuaHangThietBiCongNghe.DTO;

namespace QuanLyCuaHangThietBiCongNghe.GUI.Forms
{
    public partial class FrmLogin : Form
    {
        private readonly TaiKhoanBUS _taiKhoanBUS = new TaiKhoanBUS();

        public FrmLogin()
        {
            InitializeComponent();
        }

        private void chkHienMatKhau_CheckedChanged(object sender, EventArgs e)
        {
            txtMatKhau.PasswordChar = chkHienMatKhau.Checked ? '\0' : '●';
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            try
            {
                TaiKhoanDTO tk = _taiKhoanBUS.DangNhap(txtTenDangNhap.Text, txtMatKhau.Text);
                if (tk != null)
                {
                    MessageBox.Show($"Đăng nhập thành công!\nXin chào: {tk.HoTenNhanVien} ({tk.VaiTro})",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    this.Hide();
                    FrmThemDonHang frm = new FrmThemDonHang(tk);
                    frm.ShowDialog();
                    this.Show();
                }
                else
                {
                    MessageBox.Show("Sai tên đăng nhập, mật khẩu hoặc tài khoản đã bị khóa!",
                        "Đăng nhập thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void lnkDangKy_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FrmRegister frm = new FrmRegister();
            frm.ShowDialog();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}