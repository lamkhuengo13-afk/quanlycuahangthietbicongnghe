
using System;
using System.Data;
using System.Windows.Forms;
using System.Collections.Generic;
using QuanLyCuaHangThietBiCongNghe.BUS;
using QuanLyCuaHangThietBiCongNghe.DTO;

namespace QuanLyCuaHangThietBiCongNghe.GUI.Forms
{
    public partial class FrmNhapHang : Form
    {
        private readonly NhaCungCapBUS nhaCungCapBUS;
        private readonly NhanVienBUS nhanVienBUS;
        private readonly SanPhamBUS sanPhamBUS;
        private readonly HoaDonNhapBUS hoaDonNhapBUS;

        public FrmNhapHang()
        {
            InitializeComponent();

            nhaCungCapBUS = new NhaCungCapBUS();
            nhanVienBUS = new NhanVienBUS();
            sanPhamBUS = new SanPhamBUS();
            hoaDonNhapBUS = new HoaDonNhapBUS();

            Load += FrmNhapHang_Load;
            btnThemSanPham.Click += btnThemSanPham_Click;
            btnLuuPhieuNhap.Click += btnLuuPhieuNhap_Click;
            btnLamMoi.Click += btnLamMoi_Click;
            btnHuy.Click += btnHuy_Click;
            txtSoLuong.TextChanged += txtSoLuong_TextChanged;
            txtGiaNhap.TextChanged += txtGiaNhap_TextChanged;
        }

        private void FrmNhapHang_Load(object sender, EventArgs e)
        {
            LoadComboBoxes();

            txtMaPhieuNhap.ReadOnly = true;
            txtMaPhieuNhap.Text = hoaDonNhapBUS.GetNextReceiptCode();

            dtpNgayNhap.Value = DateTime.Today;
            txtThanhTien.ReadOnly = true;

            UpdateTotal();
        }

        private void LoadComboBoxes()
        {
            DataTable dtNhaCungCap = nhaCungCapBUS.GetAll();
            cboNhaCungCap.DataSource = dtNhaCungCap;
            cboNhaCungCap.DisplayMember = "TenNhaCungCap";
            cboNhaCungCap.ValueMember = "MaNhaCungCap";
            cboNhaCungCap.SelectedIndex = -1;

            DataTable dtNhanVien = nhanVienBUS.GetAll();
            cboNhanVien.DataSource = dtNhanVien;
            cboNhanVien.DisplayMember = "HoTen";
            cboNhanVien.ValueMember = "MaNhanVien";
            cboNhanVien.SelectedIndex = -1;

            DataTable dtSanPham = sanPhamBUS.GetAll();
            cboSanPham.DataSource = dtSanPham;
            cboSanPham.DisplayMember = "TenSanPham";
            cboSanPham.ValueMember = "MaSanPham";
            cboSanPham.SelectedIndex = -1;
        }

        private void txtSoLuong_TextChanged(object sender, EventArgs e)
        {
            CalculateLineTotal();
        }

        private void txtGiaNhap_TextChanged(object sender, EventArgs e)
        {
            CalculateLineTotal();
        }

        private void CalculateLineTotal()
        {
            if (int.TryParse(txtSoLuong.Text, out int soLuong) &&
                decimal.TryParse(txtGiaNhap.Text, out decimal giaNhap) &&
                soLuong > 0 && giaNhap >= 0)
            {
                decimal thanhTien = soLuong * giaNhap;
                txtThanhTien.Text = thanhTien.ToString("N0");
            }
            else
            {
                txtThanhTien.Clear();
            }
        }

        private void btnThemSanPham_Click(object sender, EventArgs e)
        {
            if (cboSanPham.SelectedIndex < 0)
            {
                MessageBox.Show(
                    "Vui lòng chọn sản phẩm.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtSoLuong.Text, out int soLuong) ||
                soLuong <= 0)
            {
                MessageBox.Show(
                    "Số lượng nhập phải là số nguyên lớn hơn 0.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtSoLuong.Focus();
                return;
            }

            if (!decimal.TryParse(txtGiaNhap.Text, out decimal giaNhap) ||
                giaNhap < 0)
            {
                MessageBox.Show(
                    "Giá nhập không hợp lệ.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtGiaNhap.Focus();
                return;
            }

            string maSanPham = cboSanPham.SelectedValue.ToString();
            string tenSanPham = cboSanPham.Text;

            foreach (DataGridViewRow row in dgvChiTietNhap.Rows)
            {
                if (row.IsNewRow)
                    continue;

                if (row.Cells["colMaSP"].Value?.ToString() == maSanPham)
                {
                    MessageBox.Show(
                        "Sản phẩm này đã có trong phiếu nhập. Vui lòng chỉnh sửa số lượng tại dòng hiện tại.",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }
            }

            decimal thanhTien = soLuong * giaNhap;

            int index = dgvChiTietNhap.Rows.Add();
            DataGridViewRow newRow = dgvChiTietNhap.Rows[index];

            newRow.Cells["colMaSP"].Value = maSanPham;
            newRow.Cells["colTenSP"].Value = tenSanPham;
            newRow.Cells["colSoLuongNhap"].Value = soLuong;
            newRow.Cells["colGiaNhap"].Value = giaNhap;
            newRow.Cells["colThanhTien"].Value = thanhTien;

            UpdateTotal();

            cboSanPham.SelectedIndex = -1;
            txtSoLuong.Clear();
            txtGiaNhap.Clear();
            txtThanhTien.Clear();
        }

        private void UpdateTotal()
        {
            decimal tongTien = 0;

            foreach (DataGridViewRow row in dgvChiTietNhap.Rows)
            {
                if (row.IsNewRow)
                    continue;

                if (row.Cells["colThanhTien"].Value != null)
                {
                    tongTien += Convert.ToDecimal(
                        row.Cells["colThanhTien"].Value);
                }
            }

            lblTongTien.Text = tongTien.ToString("N0") + " VNĐ";
        }

        private void btnLuuPhieuNhap_Click(object sender, EventArgs e)
        {
            if (cboNhaCungCap.SelectedIndex < 0)
            {
                MessageBox.Show(
                    "Vui lòng chọn nhà cung cấp.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                cboNhaCungCap.Focus();
                return;
            }

            if (cboNhanVien.SelectedIndex < 0)
            {
                MessageBox.Show(
                    "Vui lòng chọn nhân viên lập phiếu.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                cboNhanVien.Focus();
                return;
            }

            if (dgvChiTietNhap.Rows.Count == 0 ||
                (dgvChiTietNhap.Rows.Count == 1 &&
                 dgvChiTietNhap.Rows[0].IsNewRow))
            {
                MessageBox.Show(
                    "Vui lòng thêm ít nhất một sản phẩm vào phiếu nhập.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                HoaDonNhapDTO hoaDon = new HoaDonNhapDTO
                {
                    MaHoaDonNhap = txtMaPhieuNhap.Text.Trim(),
                    MaNhaCungCap = cboNhaCungCap.SelectedValue.ToString(),
                    MaNhanVien = cboNhanVien.SelectedValue.ToString(),
                    NgayNhap = dtpNgayNhap.Value,
                    TrangThai = "Completed"
                };

                List<ChiTietHoaDonNhapDTO> danhSachChiTiet =
                    new List<ChiTietHoaDonNhapDTO>();

                foreach (DataGridViewRow row in dgvChiTietNhap.Rows)
                {
                    if (row.IsNewRow)
                        continue;

                    ChiTietHoaDonNhapDTO chiTiet =
                        new ChiTietHoaDonNhapDTO
                        {
                            MaHoaDonNhap = hoaDon.MaHoaDonNhap,
                            MaSanPham = Convert.ToString(
                                row.Cells["colMaSP"].Value),
                            SoLuong = Convert.ToInt32(
                                row.Cells["colSoLuongNhap"].Value),
                            GiaNhap = Convert.ToDecimal(
                                row.Cells["colGiaNhap"].Value),
                            ThanhTien = Convert.ToDecimal(
                                row.Cells["colThanhTien"].Value)
                        };

                    danhSachChiTiet.Add(chiTiet);
                }

                bool ketQua = hoaDonNhapBUS.SaveReceipt(
                    hoaDon,
                    danhSachChiTiet,
                    out string thongBao);

                if (ketQua)
                {
                    MessageBox.Show(
                        thongBao,
                        "Thành công",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    ResetForm();
                }
                else
                {
                    MessageBox.Show(
                        thongBao,
                        "Không thể lưu phiếu nhập",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Có lỗi khi lưu phiếu nhập: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        // Đóng form, không lưu phiếu đang nhập
        private void btnHuy_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void ResetForm()
        {
            dgvChiTietNhap.Rows.Clear();

            cboNhaCungCap.SelectedIndex = -1;
            cboNhanVien.SelectedIndex = -1;
            cboSanPham.SelectedIndex = -1;

            txtSoLuong.Clear();
            txtGiaNhap.Clear();
            txtThanhTien.Clear();

            dtpNgayNhap.Value = DateTime.Today;

            lblTongTien.Text = "0 VNĐ";

            txtMaPhieuNhap.Text =
                hoaDonNhapBUS.GetNextReceiptCode();
        }
    }
}
