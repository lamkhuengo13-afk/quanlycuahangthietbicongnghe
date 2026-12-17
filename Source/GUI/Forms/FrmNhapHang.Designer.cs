
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyCuaHangThietBiCongNghe.GUI.Forms
{
    partial class FrmNhapHang
    {
        private System.ComponentModel.IContainer components = null;

        private TableLayoutPanel mainLayout;
        private Panel pnlHeader;
        private Label lblTitle;
        private Label lblSubtitle;

        private GroupBox grpThongTin;
        private TableLayoutPanel tblThongTin;
        private Label lblMaPhieuNhap;
        private Label lblNgayNhap;
        private Label lblNhaCungCap;
        private Label lblNhanVien;
        private TextBox txtMaPhieuNhap;
        private DateTimePicker dtpNgayNhap;
        private ComboBox cboNhaCungCap;
        private ComboBox cboNhanVien;

        private GroupBox grpSanPham;
        private TableLayoutPanel tblSanPham;
        private Label lblSanPham;
        private Label lblSoLuong;
        private Label lblGiaNhap;
        private Label lblThanhTien;
        private ComboBox cboSanPham;
        private TextBox txtSoLuong;
        private TextBox txtGiaNhap;
        private TextBox txtThanhTien;
        private Button btnThemSanPham;

        private DataGridView dgvChiTietNhap;
        private DataGridViewTextBoxColumn colMaSP;
        private DataGridViewTextBoxColumn colTenSP;
        private DataGridViewTextBoxColumn colSoLuongNhap;
        private DataGridViewTextBoxColumn colGiaNhap;
        private DataGridViewTextBoxColumn colThanhTien;

        private Panel pnlFooter;
        private Label lblTong;
        private Label lblTongTien;
        private Button btnLuuPhieuNhap;
        private Button btnLamMoi;
        private Button btnHuy;
        private FlowLayoutPanel pnlNut;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            mainLayout = new TableLayoutPanel();
            pnlHeader = new Panel();
            lblTitle = new Label();
            lblSubtitle = new Label();
            grpThongTin = new GroupBox();
            tblThongTin = new TableLayoutPanel();
            lblMaPhieuNhap = new Label();
            txtMaPhieuNhap = new TextBox();
            lblNgayNhap = new Label();
            dtpNgayNhap = new DateTimePicker();
            lblNhaCungCap = new Label();
            cboNhaCungCap = new ComboBox();
            lblNhanVien = new Label();
            cboNhanVien = new ComboBox();
            grpSanPham = new GroupBox();
            tblSanPham = new TableLayoutPanel();
            lblSanPham = new Label();
            lblSoLuong = new Label();
            lblGiaNhap = new Label();
            lblThanhTien = new Label();
            cboSanPham = new ComboBox();
            txtSoLuong = new TextBox();
            txtGiaNhap = new TextBox();
            txtThanhTien = new TextBox();
            btnThemSanPham = new Button();
            dgvChiTietNhap = new DataGridView();
            colMaSP = new DataGridViewTextBoxColumn();
            colTenSP = new DataGridViewTextBoxColumn();
            colSoLuongNhap = new DataGridViewTextBoxColumn();
            colGiaNhap = new DataGridViewTextBoxColumn();
            colThanhTien = new DataGridViewTextBoxColumn();
            pnlFooter = new Panel();
            lblTong = new Label();
            lblTongTien = new Label();
            btnLuuPhieuNhap = new Button();
            btnLamMoi = new Button();
            btnHuy = new Button();
            pnlNut = new FlowLayoutPanel();
            mainLayout.SuspendLayout();
            pnlHeader.SuspendLayout();
            grpThongTin.SuspendLayout();
            tblThongTin.SuspendLayout();
            grpSanPham.SuspendLayout();
            tblSanPham.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvChiTietNhap).BeginInit();
            pnlFooter.SuspendLayout();
            pnlNut.SuspendLayout();
            SuspendLayout();
            // 
            // mainLayout
            // 
            mainLayout.BackColor = Color.White;
            mainLayout.ColumnCount = 1;
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            mainLayout.Controls.Add(pnlHeader, 0, 0);
            mainLayout.Controls.Add(grpThongTin, 0, 1);
            mainLayout.Controls.Add(grpSanPham, 0, 2);
            mainLayout.Controls.Add(dgvChiTietNhap, 0, 3);
            mainLayout.Controls.Add(pnlFooter, 0, 4);
            mainLayout.Dock = DockStyle.Fill;
            mainLayout.Location = new Point(0, 0);
            mainLayout.Name = "mainLayout";
            mainLayout.Padding = new Padding(18);
            mainLayout.RowCount = 5;
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 85F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 135F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 165F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 65F));
            mainLayout.Size = new Size(1264, 700);
            mainLayout.TabIndex = 0;
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(30, 58, 138);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Dock = DockStyle.Fill;
            pnlHeader.Location = new Point(21, 21);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1222, 79);
            pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(22, 10);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(339, 41);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "QUẢN LÝ NHẬP HÀNG";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9F);
            lblSubtitle.ForeColor = Color.FromArgb(219, 234, 254);
            lblSubtitle.Location = new Point(24, 49);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(286, 20);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Quản lý phiếu nhập và thông tin hàng hóa";
            // 
            // grpThongTin
            // 
            grpThongTin.BackColor = Color.White;
            grpThongTin.Controls.Add(tblThongTin);
            grpThongTin.Dock = DockStyle.Fill;
            grpThongTin.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpThongTin.ForeColor = Color.FromArgb(30, 58, 138);
            grpThongTin.Location = new Point(21, 106);
            grpThongTin.Name = "grpThongTin";
            grpThongTin.Size = new Size(1222, 129);
            grpThongTin.TabIndex = 1;
            grpThongTin.TabStop = false;
            grpThongTin.Text = "THÔNG TIN PHIẾU NHẬP";
            // 
            // tblThongTin
            // 
            tblThongTin.ColumnCount = 4;
            tblThongTin.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 145F));
            tblThongTin.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblThongTin.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 145F));
            tblThongTin.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblThongTin.Controls.Add(lblMaPhieuNhap, 0, 0);
            tblThongTin.Controls.Add(txtMaPhieuNhap, 1, 0);
            tblThongTin.Controls.Add(lblNgayNhap, 2, 0);
            tblThongTin.Controls.Add(dtpNgayNhap, 3, 0);
            tblThongTin.Controls.Add(lblNhaCungCap, 0, 1);
            tblThongTin.Controls.Add(cboNhaCungCap, 1, 1);
            tblThongTin.Controls.Add(lblNhanVien, 2, 1);
            tblThongTin.Controls.Add(cboNhanVien, 3, 1);
            tblThongTin.Dock = DockStyle.Fill;
            tblThongTin.Location = new Point(3, 26);
            tblThongTin.Name = "tblThongTin";
            tblThongTin.Padding = new Padding(12, 8, 12, 5);
            tblThongTin.RowCount = 2;
            tblThongTin.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblThongTin.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblThongTin.Size = new Size(1216, 100);
            tblThongTin.TabIndex = 0;
            // 
            // lblMaPhieuNhap
            // 
            lblMaPhieuNhap.Dock = DockStyle.Fill;
            lblMaPhieuNhap.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblMaPhieuNhap.ForeColor = Color.FromArgb(30, 41, 59);
            lblMaPhieuNhap.Location = new Point(15, 8);
            lblMaPhieuNhap.Name = "lblMaPhieuNhap";
            lblMaPhieuNhap.Size = new Size(139, 43);
            lblMaPhieuNhap.TabIndex = 0;
            lblMaPhieuNhap.Text = "Mã phiếu nhập:";
            lblMaPhieuNhap.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtMaPhieuNhap
            // 
            txtMaPhieuNhap.BorderStyle = BorderStyle.FixedSingle;
            txtMaPhieuNhap.Dock = DockStyle.Fill;
            txtMaPhieuNhap.Font = new Font("Segoe UI", 9F);
            txtMaPhieuNhap.Location = new Point(160, 13);
            txtMaPhieuNhap.Margin = new Padding(3, 5, 12, 5);
            txtMaPhieuNhap.Name = "txtMaPhieuNhap";
            txtMaPhieuNhap.Size = new Size(436, 27);
            txtMaPhieuNhap.TabIndex = 1;
            // 
            // lblNgayNhap
            // 
            lblNgayNhap.Dock = DockStyle.Fill;
            lblNgayNhap.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblNgayNhap.ForeColor = Color.FromArgb(30, 41, 59);
            lblNgayNhap.Location = new Point(611, 8);
            lblNgayNhap.Name = "lblNgayNhap";
            lblNgayNhap.Size = new Size(139, 43);
            lblNgayNhap.TabIndex = 2;
            lblNgayNhap.Text = "Ngày nhập:";
            lblNgayNhap.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dtpNgayNhap
            // 
            dtpNgayNhap.Dock = DockStyle.Fill;
            dtpNgayNhap.Font = new Font("Segoe UI", 9F);
            dtpNgayNhap.Format = DateTimePickerFormat.Short;
            dtpNgayNhap.Location = new Point(756, 13);
            dtpNgayNhap.Margin = new Padding(3, 5, 3, 5);
            dtpNgayNhap.Name = "dtpNgayNhap";
            dtpNgayNhap.Size = new Size(445, 27);
            dtpNgayNhap.TabIndex = 3;
            // 
            // lblNhaCungCap
            // 
            lblNhaCungCap.Dock = DockStyle.Fill;
            lblNhaCungCap.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblNhaCungCap.ForeColor = Color.FromArgb(30, 41, 59);
            lblNhaCungCap.Location = new Point(15, 51);
            lblNhaCungCap.Name = "lblNhaCungCap";
            lblNhaCungCap.Size = new Size(139, 44);
            lblNhaCungCap.TabIndex = 4;
            lblNhaCungCap.Text = "Nhà cung cấp:";
            lblNhaCungCap.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cboNhaCungCap
            // 
            cboNhaCungCap.Dock = DockStyle.Fill;
            cboNhaCungCap.DropDownStyle = ComboBoxStyle.DropDownList;
            cboNhaCungCap.Font = new Font("Segoe UI", 9F);
            cboNhaCungCap.Location = new Point(160, 56);
            cboNhaCungCap.Margin = new Padding(3, 5, 12, 5);
            cboNhaCungCap.Name = "cboNhaCungCap";
            cboNhaCungCap.Size = new Size(436, 28);
            cboNhaCungCap.TabIndex = 5;
            // 
            // lblNhanVien
            // 
            lblNhanVien.Dock = DockStyle.Fill;
            lblNhanVien.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblNhanVien.ForeColor = Color.FromArgb(30, 41, 59);
            lblNhanVien.Location = new Point(611, 51);
            lblNhanVien.Name = "lblNhanVien";
            lblNhanVien.Size = new Size(139, 44);
            lblNhanVien.TabIndex = 6;
            lblNhanVien.Text = "Nhân viên:";
            lblNhanVien.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cboNhanVien
            // 
            cboNhanVien.Dock = DockStyle.Fill;
            cboNhanVien.DropDownStyle = ComboBoxStyle.DropDownList;
            cboNhanVien.Font = new Font("Segoe UI", 9F);
            cboNhanVien.Location = new Point(756, 56);
            cboNhanVien.Margin = new Padding(3, 5, 3, 5);
            cboNhanVien.Name = "cboNhanVien";
            cboNhanVien.Size = new Size(445, 28);
            cboNhanVien.TabIndex = 7;
            // 
            // grpSanPham
            // 
            grpSanPham.BackColor = Color.White;
            grpSanPham.Controls.Add(tblSanPham);
            grpSanPham.Dock = DockStyle.Fill;
            grpSanPham.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpSanPham.ForeColor = Color.FromArgb(30, 58, 138);
            grpSanPham.Location = new Point(21, 241);
            grpSanPham.Name = "grpSanPham";
            grpSanPham.Size = new Size(1222, 159);
            grpSanPham.TabIndex = 2;
            grpSanPham.TabStop = false;
            grpSanPham.Text = "CHI TIẾT SẢN PHẨM NHẬP";
            // 
            // tblSanPham
            // 
            tblSanPham.ColumnCount = 4;
            tblSanPham.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            tblSanPham.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tblSanPham.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tblSanPham.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tblSanPham.Controls.Add(lblSanPham, 0, 0);
            tblSanPham.Controls.Add(lblSoLuong, 1, 0);
            tblSanPham.Controls.Add(lblGiaNhap, 2, 0);
            tblSanPham.Controls.Add(lblThanhTien, 3, 0);
            tblSanPham.Controls.Add(cboSanPham, 0, 1);
            tblSanPham.Controls.Add(txtSoLuong, 1, 1);
            tblSanPham.Controls.Add(txtGiaNhap, 2, 1);
            tblSanPham.Controls.Add(txtThanhTien, 3, 1);
            tblSanPham.Controls.Add(btnThemSanPham, 3, 2);
            tblSanPham.Dock = DockStyle.Fill;
            tblSanPham.Location = new Point(3, 26);
            tblSanPham.Name = "tblSanPham";
            tblSanPham.Padding = new Padding(12, 8, 12, 5);
            tblSanPham.RowCount = 3;
            tblSanPham.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tblSanPham.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            tblSanPham.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblSanPham.Size = new Size(1216, 130);
            tblSanPham.TabIndex = 0;
            // 
            // lblSanPham
            // 
            lblSanPham.Dock = DockStyle.Fill;
            lblSanPham.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSanPham.ForeColor = Color.FromArgb(30, 41, 59);
            lblSanPham.Location = new Point(15, 8);
            lblSanPham.Name = "lblSanPham";
            lblSanPham.Size = new Size(470, 30);
            lblSanPham.TabIndex = 0;
            lblSanPham.Text = "Sản phẩm:";
            lblSanPham.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblSoLuong
            // 
            lblSoLuong.Dock = DockStyle.Fill;
            lblSoLuong.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSoLuong.ForeColor = Color.FromArgb(30, 41, 59);
            lblSoLuong.Location = new Point(491, 8);
            lblSoLuong.Name = "lblSoLuong";
            lblSoLuong.Size = new Size(232, 30);
            lblSoLuong.TabIndex = 1;
            lblSoLuong.Text = "Số lượng:";
            lblSoLuong.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblGiaNhap
            // 
            lblGiaNhap.Dock = DockStyle.Fill;
            lblGiaNhap.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblGiaNhap.ForeColor = Color.FromArgb(30, 41, 59);
            lblGiaNhap.Location = new Point(729, 8);
            lblGiaNhap.Name = "lblGiaNhap";
            lblGiaNhap.Size = new Size(232, 30);
            lblGiaNhap.TabIndex = 2;
            lblGiaNhap.Text = "Giá nhập:";
            lblGiaNhap.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblThanhTien
            // 
            lblThanhTien.Dock = DockStyle.Fill;
            lblThanhTien.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblThanhTien.ForeColor = Color.FromArgb(30, 41, 59);
            lblThanhTien.Location = new Point(967, 8);
            lblThanhTien.Name = "lblThanhTien";
            lblThanhTien.Size = new Size(234, 30);
            lblThanhTien.TabIndex = 3;
            lblThanhTien.Text = "Thành tiền:";
            lblThanhTien.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cboSanPham
            // 
            cboSanPham.Dock = DockStyle.Fill;
            cboSanPham.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSanPham.Font = new Font("Segoe UI", 9F);
            cboSanPham.Location = new Point(15, 41);
            cboSanPham.Margin = new Padding(3, 3, 8, 3);
            cboSanPham.Name = "cboSanPham";
            cboSanPham.Size = new Size(465, 28);
            cboSanPham.TabIndex = 4;
            // 
            // txtSoLuong
            // 
            txtSoLuong.BorderStyle = BorderStyle.FixedSingle;
            txtSoLuong.Dock = DockStyle.Fill;
            txtSoLuong.Font = new Font("Segoe UI", 9F);
            txtSoLuong.Location = new Point(491, 41);
            txtSoLuong.Margin = new Padding(3, 3, 8, 3);
            txtSoLuong.Name = "txtSoLuong";
            txtSoLuong.Size = new Size(227, 27);
            txtSoLuong.TabIndex = 5;
            // 
            // txtGiaNhap
            // 
            txtGiaNhap.BorderStyle = BorderStyle.FixedSingle;
            txtGiaNhap.Dock = DockStyle.Fill;
            txtGiaNhap.Font = new Font("Segoe UI", 9F);
            txtGiaNhap.Location = new Point(729, 41);
            txtGiaNhap.Margin = new Padding(3, 3, 8, 3);
            txtGiaNhap.Name = "txtGiaNhap";
            txtGiaNhap.Size = new Size(227, 27);
            txtGiaNhap.TabIndex = 6;
            // 
            // txtThanhTien
            // 
            txtThanhTien.BackColor = Color.FromArgb(239, 246, 255);
            txtThanhTien.BorderStyle = BorderStyle.FixedSingle;
            txtThanhTien.Dock = DockStyle.Fill;
            txtThanhTien.Font = new Font("Segoe UI", 9F);
            txtThanhTien.Location = new Point(967, 41);
            txtThanhTien.Margin = new Padding(3, 3, 8, 3);
            txtThanhTien.Name = "txtThanhTien";
            txtThanhTien.ReadOnly = true;
            txtThanhTien.Size = new Size(229, 27);
            txtThanhTien.TabIndex = 7;
            // 
            // btnThemSanPham
            // 
            btnThemSanPham.Anchor = AnchorStyles.Right;
            btnThemSanPham.BackColor = Color.FromArgb(37, 99, 235);
            btnThemSanPham.Cursor = Cursors.Hand;
            btnThemSanPham.FlatAppearance.BorderSize = 0;
            btnThemSanPham.FlatStyle = FlatStyle.Flat;
            btnThemSanPham.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnThemSanPham.ForeColor = Color.White;
            btnThemSanPham.Location = new Point(1011, 83);
            btnThemSanPham.Name = "btnThemSanPham";
            btnThemSanPham.Size = new Size(190, 34);
            btnThemSanPham.TabIndex = 8;
            btnThemSanPham.Text = "+ THÊM SẢN PHẨM";
            btnThemSanPham.UseVisualStyleBackColor = false;
            // 
            // dgvChiTietNhap
            // 
            dgvChiTietNhap.AllowUserToAddRows = false;
            dgvChiTietNhap.AllowUserToDeleteRows = false;
            dgvChiTietNhap.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(239, 246, 255);
            dgvChiTietNhap.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvChiTietNhap.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvChiTietNhap.BackgroundColor = Color.White;
            dgvChiTietNhap.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(37, 99, 235);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvChiTietNhap.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvChiTietNhap.ColumnHeadersHeight = 40;
            dgvChiTietNhap.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvChiTietNhap.Columns.AddRange(new DataGridViewColumn[] { colMaSP, colTenSP, colSoLuongNhap, colGiaNhap, colThanhTien });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Window;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(30, 58, 138);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvChiTietNhap.DefaultCellStyle = dataGridViewCellStyle3;
            dgvChiTietNhap.Dock = DockStyle.Fill;
            dgvChiTietNhap.EnableHeadersVisualStyles = false;
            dgvChiTietNhap.GridColor = Color.FromArgb(219, 234, 254);
            dgvChiTietNhap.Location = new Point(21, 406);
            dgvChiTietNhap.MultiSelect = false;
            dgvChiTietNhap.Name = "dgvChiTietNhap";
            dgvChiTietNhap.ReadOnly = true;
            dgvChiTietNhap.RowHeadersVisible = false;
            dgvChiTietNhap.RowHeadersWidth = 51;
            dgvChiTietNhap.RowTemplate.Height = 35;
            dgvChiTietNhap.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvChiTietNhap.Size = new Size(1222, 208);
            dgvChiTietNhap.TabIndex = 3;
            // 
            // colMaSP
            // 
            colMaSP.HeaderText = "Mã sản phẩm";
            colMaSP.MinimumWidth = 6;
            colMaSP.Name = "colMaSP";
            colMaSP.ReadOnly = true;
            colMaSP.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colTenSP
            // 
            colTenSP.HeaderText = "Tên sản phẩm";
            colTenSP.MinimumWidth = 6;
            colTenSP.Name = "colTenSP";
            colTenSP.ReadOnly = true;
            colTenSP.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colSoLuongNhap
            // 
            colSoLuongNhap.HeaderText = "Số lượng";
            colSoLuongNhap.MinimumWidth = 6;
            colSoLuongNhap.Name = "colSoLuongNhap";
            colSoLuongNhap.ReadOnly = true;
            colSoLuongNhap.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colGiaNhap
            // 
            colGiaNhap.HeaderText = "Giá nhập (VNĐ)";
            colGiaNhap.MinimumWidth = 6;
            colGiaNhap.Name = "colGiaNhap";
            colGiaNhap.ReadOnly = true;
            colGiaNhap.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colThanhTien
            // 
            colThanhTien.HeaderText = "Thành tiền (VNĐ)";
            colThanhTien.MinimumWidth = 6;
            colThanhTien.Name = "colThanhTien";
            colThanhTien.ReadOnly = true;
            colThanhTien.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // pnlFooter
            // 
            pnlFooter.BackColor = Color.White;
            pnlFooter.Controls.Add(lblTong);
            pnlFooter.Controls.Add(lblTongTien);
            pnlFooter.Controls.Add(pnlNut);
            pnlFooter.Dock = DockStyle.Fill;
            pnlFooter.Location = new Point(21, 620);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Size = new Size(1222, 59);
            pnlFooter.TabIndex = 4;
            // 
            // lblTong
            // 
            lblTong.AutoSize = true;
            lblTong.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTong.ForeColor = Color.FromArgb(30, 58, 138);
            lblTong.Location = new Point(5, 18);
            lblTong.Name = "lblTong";
            lblTong.Size = new Size(118, 25);
            lblTong.TabIndex = 0;
            lblTong.Text = "TỔNG TIỀN:";
            // 
            // lblTongTien
            // 
            lblTongTien.AutoSize = true;
            lblTongTien.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblTongTien.ForeColor = Color.FromArgb(37, 99, 235);
            lblTongTien.Location = new Point(125, 15);
            lblTongTien.Name = "lblTongTien";
            lblTongTien.Size = new Size(80, 30);
            lblTongTien.TabIndex = 1;
            lblTongTien.Text = "0 VNĐ";
            // 
            // pnlNut
            // 
            pnlNut.Controls.Add(btnLuuPhieuNhap);
            pnlNut.Controls.Add(btnLamMoi);
            pnlNut.Controls.Add(btnHuy);
            pnlNut.Dock = DockStyle.Right;
            pnlNut.Location = new Point(822, 0);
            pnlNut.Name = "pnlNut";
            pnlNut.Padding = new Padding(0, 7, 0, 0);
            pnlNut.Size = new Size(400, 59);
            pnlNut.TabIndex = 2;
            pnlNut.WrapContents = false;
            // 
            // btnLuuPhieuNhap
            // 
            btnLuuPhieuNhap.BackColor = Color.FromArgb(37, 99, 235);
            btnLuuPhieuNhap.Cursor = Cursors.Hand;
            btnLuuPhieuNhap.FlatAppearance.BorderSize = 0;
            btnLuuPhieuNhap.FlatStyle = FlatStyle.Flat;
            btnLuuPhieuNhap.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLuuPhieuNhap.ForeColor = Color.White;
            btnLuuPhieuNhap.Location = new Point(3, 10);
            btnLuuPhieuNhap.Name = "btnLuuPhieuNhap";
            btnLuuPhieuNhap.Size = new Size(150, 38);
            btnLuuPhieuNhap.TabIndex = 0;
            btnLuuPhieuNhap.Text = "LƯU PHIẾU NHẬP";
            btnLuuPhieuNhap.UseVisualStyleBackColor = false;
            // 
            // btnLamMoi
            // 
            btnLamMoi.BackColor = Color.FromArgb(239, 246, 255);
            btnLamMoi.Cursor = Cursors.Hand;
            btnLamMoi.FlatAppearance.BorderSize = 0;
            btnLamMoi.FlatStyle = FlatStyle.Flat;
            btnLamMoi.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLamMoi.ForeColor = Color.FromArgb(30, 58, 138);
            btnLamMoi.Location = new Point(159, 10);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(115, 38);
            btnLamMoi.TabIndex = 1;
            btnLamMoi.Text = "LÀM MỚI";
            btnLamMoi.UseVisualStyleBackColor = false;
            // 
            // btnHuy
            // 
            btnHuy.BackColor = Color.FromArgb(254, 226, 226);
            btnHuy.Cursor = Cursors.Hand;
            btnHuy.FlatAppearance.BorderSize = 0;
            btnHuy.FlatStyle = FlatStyle.Flat;
            btnHuy.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnHuy.ForeColor = Color.FromArgb(185, 28, 28);
            btnHuy.Location = new Point(280, 10);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(100, 38);
            btnHuy.TabIndex = 2;
            btnHuy.Text = "HỦY";
            btnHuy.UseVisualStyleBackColor = false;
            // 
            // FrmNhapHang
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1264, 700);
            Controls.Add(mainLayout);
            Font = new Font("Segoe UI", 9F);
            MinimumSize = new Size(1100, 700);
            Name = "FrmNhapHang";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "QUẢN LÝ NHẬP HÀNG";
            mainLayout.ResumeLayout(false);
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            grpThongTin.ResumeLayout(false);
            tblThongTin.ResumeLayout(false);
            tblThongTin.PerformLayout();
            grpSanPham.ResumeLayout(false);
            tblSanPham.ResumeLayout(false);
            tblSanPham.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvChiTietNhap).EndInit();
            pnlNut.ResumeLayout(false);
            pnlFooter.ResumeLayout(false);
            pnlFooter.PerformLayout();
            ResumeLayout(false);
        }
    }
}
