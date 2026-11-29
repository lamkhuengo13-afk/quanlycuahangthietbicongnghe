using System;
using System.Data;
using System.Windows.Forms;
using QuanLyCuaHangThietBiCongNghe.BUS;

namespace QuanLyCuaHangThietBiCongNghe.GUI.Forms
{
    public partial class FrmRegister : Form
    {
        private readonly TaiKhoanBUS _taiKhoanBUS = new TaiKhoanBUS();

        public FrmRegister()
        {
            InitializeComponent();
        }

        private void FrmRegister_Load(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = _taiKhoanBUS.LayNhanVienChuaCoTaiKhoan();
                cboNhanVien.DataSource = dt;
                cboNhanVien.DisplayMember = "HienThi";
                cboNhanVien.ValueMember = "MaNhanVien";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách nhân viên: " + ex.Message);
            }
        }

        private void btnDangKy_Click(object sender, EventArgs e)
        {
            if (cboNhanVien.SelectedValue == null)
            {
                MessageBox.Show("Không có nhân viên nào khả dụng để đăng ký!", "Thông báo");
                return;
            }

            string maNV = cboNhanVien.SelectedValue.ToString();
            string ketQua = _taiKhoanBUS.DangKyTaiKhoan(maNV, txtTenDangNhap.Text, txtMatKhau.Text, txtXacNhanMatKhau.Text);

            if (ketQua == "OK")
            {
                MessageBox.Show("Đăng ký tài khoản thành công! Vui lòng đăng nhập.", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            else
            {
                MessageBox.Show(ketQua, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}