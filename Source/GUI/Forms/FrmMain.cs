
using System;
using System.Drawing;
using System.Windows.Forms;
using QuanLyCuaHangThietBiCongNghe.BUS;
using QuanLyCuaHangThietBiCongNghe.DTO;

namespace QuanLyCuaHangThietBiCongNghe.GUI.Forms
{
    public partial class FrmMain : Form
    {
        private readonly TaiKhoanDTO _taiKhoan;

        private readonly Color MauNen = Color.FromArgb(246, 248, 252);
        private readonly Color MauChu = Color.FromArgb(35, 48, 68);
        private readonly Color MauPhu = Color.FromArgb(116, 128, 148);
        private readonly Color MauNavy = Color.FromArgb(24, 38, 62);

        private FlowLayoutPanel _danhSachThe;

        public FrmMain(TaiKhoanDTO taiKhoan)
        {
            InitializeComponent();

            _taiKhoan = taiKhoan
                ?? throw new ArgumentNullException(nameof(taiKhoan));

            TaoGiaoDien();
        }

        private void TaoGiaoDien()
        {
            SuspendLayout();

            Text = "Tổng quan - Quản lý cửa hàng thiết bị công nghệ";
            Size = new Size(1200, 800);
            MinimumSize = new Size(900, 650);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = MauNen;
            Font = new Font("Segoe UI", 10F);

            Panel pnlNoiDung = TaoKhuVucNoiDung();
            Panel pnlSidebar = TaoThanhBen();

            Controls.Add(pnlNoiDung);
            Controls.Add(pnlSidebar);

            ResumeLayout(true);
        }

        private Panel TaoThanhBen()
        {
            Panel sidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 238,
                BackColor = MauNavy
            };

            Panel logo = new Panel
            {
                Location = new Point(25, 30),
                Size = new Size(48, 48),
                BackColor = Color.FromArgb(48, 115, 210)
            };

            Label lblLogo = new Label
            {
                Dock = DockStyle.Fill,
                Text = "TC",
                Font = new Font("Segoe UI", 17F, FontStyle.Bold),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter
            };

            logo.Controls.Add(lblLogo);
            sidebar.Controls.Add(logo);

            Label lblTenHeThong = new Label
            {
                Location = new Point(84, 31),
                Size = new Size(140, 26),
                Text = "TECH STORE",
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = Color.White
            };

            Label lblMoTaHeThong = new Label
            {
                Location = new Point(85, 57),
                Size = new Size(140, 22),
                Text = "MANAGEMENT",
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = Color.FromArgb(151, 171, 201)
            };

            sidebar.Controls.Add(lblTenHeThong);
            sidebar.Controls.Add(lblMoTaHeThong);

            Panel line = new Panel
            {
                Location = new Point(24, 105),
                Size = new Size(190, 1),
                BackColor = Color.FromArgb(57, 73, 99)
            };

            sidebar.Controls.Add(line);

            Label lblMenu = new Label
            {
                Location = new Point(27, 130),
                Size = new Size(190, 25),
                Text = "KHÔNG GIAN LÀM VIỆC",
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = Color.FromArgb(132, 151, 180)
            };

            sidebar.Controls.Add(lblMenu);

            Panel pnlTrangChu = new Panel
            {
                Location = new Point(18, 170),
                Size = new Size(202, 48),
                BackColor = Color.FromArgb(43, 64, 96)
            };

            Label lblTrangChu = new Label
            {
                Dock = DockStyle.Fill,
                Text = "   ◈     Tổng quan",
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleLeft
            };

            pnlTrangChu.Controls.Add(lblTrangChu);
            sidebar.Controls.Add(pnlTrangChu);

            Panel pnlTaiKhoan = new Panel
            {
                Location = new Point(18, 0),
                Size = new Size(202, 82),
                BackColor = Color.FromArgb(33, 51, 78)
            };

            Label lblTenNhanVien = new Label
            {
                Location = new Point(13, 12),
                Size = new Size(176, 25),
                Text = _taiKhoan.HoTenNhanVien,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoEllipsis = true
            };

            Label lblVaiTro = new Label
            {
                Location = new Point(13, 39),
                Size = new Size(176, 22),
                Text = "Tài khoản: " + _taiKhoan.VaiTro,
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.FromArgb(164, 183, 207)
            };

            pnlTaiKhoan.Controls.Add(lblTenNhanVien);
            pnlTaiKhoan.Controls.Add(lblVaiTro);
            sidebar.Controls.Add(pnlTaiKhoan);

            Button btnDangXuat = new Button
            {
                Text = "ĐĂNG XUẤT",
                Location = new Point(18, 0),
                Size = new Size(202, 44),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(43, 60, 85),
                ForeColor = Color.FromArgb(255, 190, 190),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };

            btnDangXuat.FlatAppearance.BorderSize = 0;
            btnDangXuat.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(67, 57, 76);

            btnDangXuat.Click += btnDangXuat_Click;
            sidebar.Controls.Add(btnDangXuat);

            // Luôn căn tài khoản và nút đăng xuất theo chiều cao sidebar.
            Action CapNhatViTri = () =>
            {
                pnlTaiKhoan.Top = Math.Max(
                    230,
                    sidebar.ClientSize.Height - 145);

                btnDangXuat.Top = sidebar.ClientSize.Height - 55;
            };

            sidebar.Resize += (s, e) => CapNhatViTri();
            CapNhatViTri();

            return sidebar;
        }

        private Panel TaoKhuVucNoiDung()
        {
            Panel content = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = MauNen,
                Padding = new Padding(28, 22, 28, 18)
            };

            TableLayoutPanel layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 5,
                BackColor = MauNen,
                Margin = new Padding(0)
            };

            layout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 76F));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 145F));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 58F));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 30F));

            // Tiêu đề.
            Panel pnlTieuDe = new Panel
            {
                Dock = DockStyle.Fill
            };

            Label lblTieuDe = new Label
            {
                Dock = DockStyle.Top,
                Height = 40,
                Text = "Tổng quan",
                Font = new Font("Segoe UI", 19F, FontStyle.Bold),
                ForeColor = MauChu,
                TextAlign = ContentAlignment.MiddleLeft
            };

            Label lblPhuDe = new Label
            {
                Dock = DockStyle.Bottom,
                Height = 25,
                Text = "Quản lý và theo dõi hoạt động cửa hàng của bạn.",
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = MauPhu,
                TextAlign = ContentAlignment.MiddleLeft
            };

            pnlTieuDe.Controls.Add(lblPhuDe);
            pnlTieuDe.Controls.Add(lblTieuDe);

            // Banner chào mừng.
            Panel banner = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(40, 104, 190),
                Margin = new Padding(0, 5, 0, 8)
            };

            Label lblChaoMung = new Label
            {
                Location = new Point(25, 23),
                Size = new Size(650, 38),
                Text = "Xin chào, " + _taiKhoan.HoTenNhanVien + "!",
                Font = new Font("Segoe UI", 17F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoEllipsis = true
            };

            Label lblThongDiep = new Label
            {
                Location = new Point(27, 67),
                Size = new Size(650, 27),
                Text = "Chúc bạn có một ngày làm việc hiệu quả.",
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.FromArgb(220, 234, 252)
            };

            Label lblNhanVaiTro = new Label
            {
                Size = new Size(135, 30),
                Text = (_taiKhoan.VaiTro ?? "").ToUpper(),
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(67, 128, 205),
                TextAlign = ContentAlignment.MiddleCenter
            };

            banner.Controls.Add(lblChaoMung);
            banner.Controls.Add(lblThongDiep);
            banner.Controls.Add(lblNhanVaiTro);

            banner.Resize += (s, e) =>
            {
                lblNhanVaiTro.Left = Math.Max(
                    25,
                    banner.ClientSize.Width - lblNhanVaiTro.Width - 25);

                lblNhanVaiTro.Top = 25;
            };

            // Tiêu đề khu vực chức năng.
            Panel pnlTieuDeChucNang = new Panel
            {
                Dock = DockStyle.Fill
            };

            Label lblChucNang = new Label
            {
                Dock = DockStyle.Left,
                Width = 300,
                Text = "Chức năng quản lý",
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = MauChu,
                TextAlign = ContentAlignment.MiddleLeft
            };

            Label lblSoLuong = new Label
            {
                Dock = DockStyle.Right,
                Width = 180,
                Text = "CÁC CHỨC NĂNG",
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = MauPhu,
                TextAlign = ContentAlignment.MiddleRight
            };

            pnlTieuDeChucNang.Controls.Add(lblSoLuong);
            pnlTieuDeChucNang.Controls.Add(lblChucNang);

            // Danh sách thẻ tự xuống dòng khi cửa sổ hẹp.
            _danhSachThe = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                WrapContents = true,
                FlowDirection = FlowDirection.LeftToRight,
                BackColor = MauNen,
                Padding = new Padding(0, 3, 0, 3),
                Margin = new Padding(0)
            };

            if (PhienDangNhap.LaQuanLy)
            {
                _danhSachThe.Controls.Add(TaoTheChucNang(
                    "01",
                    "Quản lý nhân viên",
                    "Theo dõi thông tin và hồ sơ nhân viên.",
                    Color.FromArgb(67, 119, 220),
                    btnNhanVien_Click));
            }

            _danhSachThe.Controls.Add(TaoTheChucNang(
                "02",
                "Quản lý sản phẩm",
                "Quản lý danh mục, giá bán và tồn kho.",
                Color.FromArgb(26, 160, 145),
                btnSanPham_Click));

            _danhSachThe.Controls.Add(TaoTheChucNang(
                "03",
                "Nhập hàng",
                "Theo dõi hoạt động nhập hàng vào kho.",
                Color.FromArgb(230, 151, 55),
                btnNhapHang_Click));

            _danhSachThe.Controls.Add(TaoTheChucNang(
                "04",
                "Thêm đơn hàng",
                "Tạo và quản lý đơn hàng bán ra.",
                Color.FromArgb(145, 104, 205),
                btnDonHang_Click));

            _danhSachThe.Resize += (s, e) => CapNhatKichThuocThe();
            _danhSachThe.SizeChanged += (s, e) => CapNhatKichThuocThe();

            Label lblChanTrang = new Label
            {
                Dock = DockStyle.Fill,
                Text = "TECH STORE MANAGEMENT  •  HỆ THỐNG QUẢN LÝ CỬA HÀNG",
                Font = new Font("Segoe UI", 8F),
                ForeColor = Color.FromArgb(145, 155, 171),
                TextAlign = ContentAlignment.MiddleLeft
            };

            layout.Controls.Add(pnlTieuDe, 0, 0);
            layout.Controls.Add(banner, 0, 1);
            layout.Controls.Add(pnlTieuDeChucNang, 0, 2);
            layout.Controls.Add(_danhSachThe, 0, 3);
            layout.Controls.Add(lblChanTrang, 0, 4);

            content.Controls.Add(layout);

            return content;
        }

        private Panel TaoTheChucNang(
            string soThuTu,
            string tieuDe,
            string moTa,
            Color mauNhan,
            EventHandler hanhDong)
        {
            Panel card = new Panel
            {
                Size = new Size(280, 175),
                BackColor = Color.White,
                Margin = new Padding(7),
                Cursor = Cursors.Hand
            };

            Panel vienMau = new Panel
            {
                Location = new Point(0, 18),
                Size = new Size(4, 48),
                BackColor = mauNhan
            };

            Label lblSo = new Label
            {
                Location = new Point(20, 15),
                Size = new Size(55, 28),
                Text = soThuTu,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = mauNhan,
                BackColor = Color.Transparent
            };

            Label lblTieuDe = new Label
            {
                Location = new Point(20, 49),
                Size = new Size(240, 30),
                Text = tieuDe,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = MauChu,
                BackColor = Color.Transparent,
                AutoEllipsis = true
            };

            Label lblMoTa = new Label
            {
                Location = new Point(21, 85),
                Size = new Size(240, 40),
                Text = moTa,
                Font = new Font("Segoe UI", 9F),
                ForeColor = MauPhu,
                BackColor = Color.Transparent,
                AutoEllipsis = true
            };

            Label lblMo = new Label
            {
                Location = new Point(21, 137),
                Size = new Size(220, 22),
                Text = "MỞ CHỨC NĂNG  →",
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = mauNhan,
                BackColor = Color.Transparent
            };

            card.Controls.Add(vienMau);
            card.Controls.Add(lblSo);
            card.Controls.Add(lblTieuDe);
            card.Controls.Add(lblMoTa);
            card.Controls.Add(lblMo);

            // Tự điều chỉnh chiều rộng chữ theo chiều rộng thẻ.
            card.Resize += (s, e) =>
            {
                int rong = Math.Max(100, card.ClientSize.Width - 42);

                lblTieuDe.Width = rong;
                lblMoTa.Width = rong;
                lblMo.Width = rong;
            };

            GanSuKienClick(card, hanhDong);

            return card;
        }

        private void CapNhatKichThuocThe()
        {
            if (_danhSachThe == null || _danhSachThe.IsDisposed)
                return;

            int rongKhaDung = _danhSachThe.ClientSize.Width
                - _danhSachThe.Padding.Horizontal
                - 28;

            if (_danhSachThe.VerticalScroll.Visible)
                rongKhaDung -= SystemInformation.VerticalScrollBarWidth;

            int rongThe;

            if (rongKhaDung >= 570)
            {
                rongThe = (rongKhaDung - 28) / 2;
            }
            else
            {
                rongThe = Math.Max(240, rongKhaDung - 14);
            }

            foreach (Control control in _danhSachThe.Controls)
            {
                control.Width = rongThe;
                control.Height = 175;
            }
        }

        private void GanSuKienClick(Control control, EventHandler hanhDong)
        {
            control.Click += hanhDong;

            foreach (Control child in control.Controls)
            {
                GanSuKienClick(child, hanhDong);
            }
        }

        private void btnNhanVien_Click(object sender, EventArgs e)
        {
            using (FrmNhanVien frm = new FrmNhanVien())
            {
                frm.ShowDialog(this);
            }
        }

        private void btnSanPham_Click(object sender, EventArgs e)
        {
            using (FrmSanPham frm = new FrmSanPham())
            {
                frm.ShowDialog(this);
            }
        }

        private void btnNhapHang_Click(object sender, EventArgs e)
        {
            using (FrmNhapHang frm = new FrmNhapHang())
            {
                frm.ShowDialog(this);
            }
        }

        private void btnDonHang_Click(object sender, EventArgs e)
        {
            using (FrmThemDonHang frm = new FrmThemDonHang(_taiKhoan))
            {
                frm.ShowDialog(this);
            }
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            DialogResult xacNhan = MessageBox.Show(
                "Em có chắc chắn muốn đăng xuất không?",
                "Xác nhận đăng xuất",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (xacNhan != DialogResult.Yes)
                return;

            PhienDangNhap.DangXuat();
            Close();
        }
    }
}
