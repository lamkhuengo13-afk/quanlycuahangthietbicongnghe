using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using QuanLyCuaHangThietBiCongNghe.BUS;
using QuanLyCuaHangThietBiCongNghe.DTO;

namespace QuanLyCuaHangThietBiCongNghe.GUI.Forms
{
    public partial class FrmThemDonHang : Form
    {
        private readonly DonHangBUS _donHangBUS = new DonHangBUS();
        private readonly TaiKhoanDTO _taiKhoanHienTai;
        private DataTable _dtChiTiet;

        public FrmThemDonHang() : this(new TaiKhoanDTO { MaNhanVien = "NV001", HoTenNhanVien = "Nguyễn Thị Hồng Linh" })
        {
        }

        public FrmThemDonHang(TaiKhoanDTO taiKhoan)
        {
            InitializeComponent();
            _taiKhoanHienTai = taiKhoan;
        }

        private void FrmThemDonHang_Load(object sender, EventArgs e)
        {
            txtNhanVien.Text = $"{_taiKhoanHienTai.MaNhanVien} - {_taiKhoanHienTai.HoTenNhanVien}";
            KhoiTaoBangChiTiet();
            TaiDanhSachKhachHang();
            TaiDanhSachSanPham("");
            txtMaDonHang.Text = _donHangBUS.TaoMaDonHangMoi();
        }

        private void KhoiTaoBangChiTiet()
        {
            _dtChiTiet = new DataTable();
            _dtChiTiet.Columns.Add("Mã SP", typeof(string));
            _dtChiTiet.Columns.Add("Tên sản phẩm", typeof(string));
            _dtChiTiet.Columns.Add("Số lượng", typeof(int));
            _dtChiTiet.Columns.Add("Đơn giá bán", typeof(decimal));
            _dtChiTiet.Columns.Add("Thành tiền", typeof(decimal));

            dgvChiTiet.DataSource = _dtChiTiet;
            dgvChiTiet.Columns["Đơn giá bán"].DefaultCellStyle.Format = "N0";
            dgvChiTiet.Columns["Thành tiền"].DefaultCellStyle.Format = "N0";
        }

        private void TaiDanhSachKhachHang()
        {
            DataTable dt = _donHangBUS.LayDanhSachKhachHang();
            DataRow rowMacDinh = dt.NewRow();
            rowMacDinh["MaKhachHang"] = "";
            rowMacDinh["HienThi"] = "-- Khách mua trực tiếp (Không lưu thông tin) --";
            dt.Rows.InsertAt(rowMacDinh, 0);

            cboKhachHang.DataSource = dt;
            cboKhachHang.DisplayMember = "HienThi";
            cboKhachHang.ValueMember = "MaKhachHang";
        }

        private void TaiDanhSachSanPham(string tuKhoa)
        {
            dgvSanPham.DataSource = _donHangBUS.TimKiemSanPhamConHang(tuKhoa);
            if (dgvSanPham.Columns["Giá bán (VNĐ)"] != null)
                dgvSanPham.Columns["Giá bán (VNĐ)"].DefaultCellStyle.Format = "N0";
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            TaiDanhSachSanPham(txtTimKiem.Text.Trim());
        }

        private void btnThemVaoDon_Click(object sender, EventArgs e)
        {
            if (dgvSanPham.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần thêm vào đơn!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maSP = dgvSanPham.CurrentRow.Cells["Mã SP"].Value.ToString();
            string tenSP = dgvSanPham.CurrentRow.Cells["Tên sản phẩm"].Value.ToString();
            decimal giaBan = Convert.ToDecimal(dgvSanPham.CurrentRow.Cells["Giá bán (VNĐ)"].Value);
            int tonKho = Convert.ToInt32(dgvSanPham.CurrentRow.Cells["Tồn kho"].Value);
            int soLuongMua = (int)numSoLuong.Value;

            if (soLuongMua > tonKho)
            {
                MessageBox.Show($"Số lượng tồn kho chỉ còn {tonKho}!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            foreach (DataRow row in _dtChiTiet.Rows)
            {
                if (row["Mã SP"].ToString() == maSP)
                {
                    int tongSL = Convert.ToInt32(row["Số lượng"]) + soLuongMua;
                    if (tongSL > tonKho)
                    {
                        MessageBox.Show($"Tổng số lượng vượt quá tồn kho ({tonKho})!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    row["Số lượng"] = tongSL;
                    row["Thành tiền"] = tongSL * giaBan;
                    CapNhatTongTien();
                    return;
                }
            }

            _dtChiTiet.Rows.Add(maSP, tenSP, soLuongMua, giaBan, soLuongMua * giaBan);
            CapNhatTongTien();
        }

        private void btnXoaDong_Click(object sender, EventArgs e)
        {
            if (dgvChiTiet.CurrentRow != null)
            {
                dgvChiTiet.Rows.Remove(dgvChiTiet.CurrentRow);
                CapNhatTongTien();
            }
        }

        private decimal TinhTongTien()
        {
            decimal tong = 0;
            foreach (DataRow row in _dtChiTiet.Rows)
                tong += Convert.ToDecimal(row["Thành tiền"]);
            return tong;
        }

        private void CapNhatTongTien()
        {
            lblTongTienValue.Text = $"{TinhTongTien():N0} VNĐ";
        }

        private void btnTaoDonHang_Click(object sender, EventArgs e)
        {
            try
            {
                DonHangDTO donHang = new DonHangDTO
                {
                    MaDonHang = txtMaDonHang.Text.Trim(),
                    MaKhachHang = cboKhachHang.SelectedValue?.ToString(),
                    MaNhanVien = _taiKhoanHienTai.MaNhanVien,
                    NgayLap = dtpNgayLap.Value,
                    TongTien = TinhTongTien()
                };

                List<ChiTietDonHangDTO> danhSachChiTiet = new List<ChiTietDonHangDTO>();
                foreach (DataRow row in _dtChiTiet.Rows)
                {
                    danhSachChiTiet.Add(new ChiTietDonHangDTO
                    {
                        MaDonHang = donHang.MaDonHang,
                        MaSanPham = row["Mã SP"].ToString(),
                        TenSanPham = row["Tên sản phẩm"].ToString(),
                        SoLuong = Convert.ToInt32(row["Số lượng"]),
                        DonGiaBan = Convert.ToDecimal(row["Đơn giá bán"]),
                        ThanhTien = Convert.ToDecimal(row["Thành tiền"])
                    });
                }

                if (_donHangBUS.TaoDonHang(donHang, danhSachChiTiet))
                {
                    MessageBox.Show("Tạo đơn hàng và cập nhật tồn kho thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LamMoiForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tạo đơn hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LamMoiForm()
        {
            _dtChiTiet.Clear();
            CapNhatTongTien();
            txtTimKiem.Clear();
            numSoLuong.Value = 1;
            txtMaDonHang.Text = _donHangBUS.TaoMaDonHangMoi();
            TaiDanhSachSanPham("");
        }

        private void btnLamMoi_Click(object sender, EventArgs e) => LamMoiForm();
        private void btnDong_Click(object sender, EventArgs e) => this.Close();
    }
}
