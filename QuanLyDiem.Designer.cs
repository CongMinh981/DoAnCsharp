namespace QuanLySinhVienCS
{
    partial class QuanLyDiem
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblMoTa;

        private System.Windows.Forms.Panel pnlTimKiem;
        private System.Windows.Forms.Label lblTimKiem;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.Label lblLoc;
        private System.Windows.Forms.ComboBox cboLocTrangThai;

        private System.Windows.Forms.Panel pnlThongKe;
        private System.Windows.Forms.Label lblTongSoMon;
        private System.Windows.Forms.Label lblDiemTB;
        private System.Windows.Forms.Label lblSoThiLai;
        private System.Windows.Forms.Label lblSoHocLai;

        private System.Windows.Forms.Label lblDanhSach;
        private System.Windows.Forms.DataGridView dgvDiem;

        private System.Windows.Forms.Panel pnlNhap;
        private System.Windows.Forms.Label lblMaSinhVien;
        private System.Windows.Forms.TextBox txtMaSinhVien;

        private System.Windows.Forms.Label lblMaMonHoc;
        private System.Windows.Forms.TextBox txtMaMonHoc;

        private System.Windows.Forms.Label lblTenMonHoc;
        private System.Windows.Forms.TextBox txtTenMonHoc;

        private System.Windows.Forms.Label lblSoTinChi;
        private System.Windows.Forms.TextBox txtSoTinChi;

        private System.Windows.Forms.Label lblDiemLan1;
        private System.Windows.Forms.TextBox txtDiemLan1;

        private System.Windows.Forms.Label lblDiemThiLai;
        private System.Windows.Forms.TextBox txtDiemThiLai;

        private System.Windows.Forms.Label lblHocKy;
        private System.Windows.Forms.ComboBox cboHocKy;

        private System.Windows.Forms.Label lblNamHoc;
        private System.Windows.Forms.TextBox txtNamHoc;

        private System.Windows.Forms.Label lblTrangThai;

        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.Button btnDong;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (components != null)
                {
                    components.Dispose();
                }
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(QuanLyDiem));
            pnlHeader = new Panel();
            lblTieuDe = new Label();
            lblMoTa = new Label();
            pnlTimKiem = new Panel();
            lblTimKiem = new Label();
            txtTimKiem = new TextBox();
            btnTimKiem = new Button();
            lblLoc = new Label();
            cboLocTrangThai = new ComboBox();
            pnlThongKe = new Panel();
            lblTongSoMon = new Label();
            lblDiemTB = new Label();
            lblSoThiLai = new Label();
            lblSoHocLai = new Label();
            lblDanhSach = new Label();
            dgvDiem = new DataGridView();
            pnlNhap = new Panel();
            lblMaSinhVien = new Label();
            txtMaSinhVien = new TextBox();
            lblMaMonHoc = new Label();
            txtMaMonHoc = new TextBox();
            lblTenMonHoc = new Label();
            txtTenMonHoc = new TextBox();
            lblSoTinChi = new Label();
            txtSoTinChi = new TextBox();
            lblDiemLan1 = new Label();
            txtDiemLan1 = new TextBox();
            lblDiemThiLai = new Label();
            txtDiemThiLai = new TextBox();
            lblHocKy = new Label();
            cboHocKy = new ComboBox();
            lblNamHoc = new Label();
            txtNamHoc = new TextBox();
            lblTrangThai = new Label();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnLamMoi = new Button();
            btnDong = new Button();
            pnlHeader.SuspendLayout();
            pnlTimKiem.SuspendLayout();
            pnlThongKe.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDiem).BeginInit();
            pnlNhap.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(lblTieuDe);
            pnlHeader.Controls.Add(lblMoTa);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1200, 95);
            pnlHeader.TabIndex = 0;
            // 
            // lblTieuDe
            // 
            lblTieuDe.AutoSize = true;
            lblTieuDe.Font = new Font("Segoe UI Semibold", 23F, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.FromArgb(15, 23, 42);
            lblTieuDe.Location = new Point(28, 15);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(259, 52);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "Quản lý điểm";
            // 
            // lblMoTa
            // 
            lblMoTa.AutoSize = true;
            lblMoTa.Font = new Font("Segoe UI", 10F);
            lblMoTa.ForeColor = Color.FromArgb(100, 116, 139);
            lblMoTa.Location = new Point(31, 61);
            lblMoTa.Name = "lblMoTa";
            lblMoTa.Size = new Size(298, 23);
            lblMoTa.TabIndex = 1;
            lblMoTa.Text = "Quản lý kết quả học tập của sinh viên";
            // 
            // pnlTimKiem
            // 
            pnlTimKiem.BackColor = Color.White;
            pnlTimKiem.Controls.Add(lblTimKiem);
            pnlTimKiem.Controls.Add(txtTimKiem);
            pnlTimKiem.Controls.Add(btnTimKiem);
            pnlTimKiem.Controls.Add(lblLoc);
            pnlTimKiem.Controls.Add(cboLocTrangThai);
            pnlTimKiem.Location = new Point(25, 110);
            pnlTimKiem.Name = "pnlTimKiem";
            pnlTimKiem.Size = new Size(1150, 75);
            pnlTimKiem.TabIndex = 4;
            // 
            // lblTimKiem
            // 
            lblTimKiem.AutoSize = true;
            lblTimKiem.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblTimKiem.Location = new Point(20, 27);
            lblTimKiem.Name = "lblTimKiem";
            lblTimKiem.Size = new Size(84, 23);
            lblTimKiem.TabIndex = 0;
            lblTimKiem.Text = "Tìm kiếm:";
            // 
            // txtTimKiem
            // 
            txtTimKiem.BorderStyle = BorderStyle.FixedSingle;
            txtTimKiem.Font = new Font("Segoe UI", 10F);
            txtTimKiem.Location = new Point(95, 23);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(260, 30);
            txtTimKiem.TabIndex = 1;
            txtTimKiem.KeyDown += txtTimKiem_KeyDown;
            // 
            // btnTimKiem
            // 
            btnTimKiem.BackColor = Color.FromArgb(37, 99, 235);
            btnTimKiem.FlatAppearance.BorderSize = 0;
            btnTimKiem.FlatStyle = FlatStyle.Flat;
            btnTimKiem.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btnTimKiem.ForeColor = Color.White;
            btnTimKiem.Location = new Point(370, 18);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(105, 36);
            btnTimKiem.TabIndex = 2;
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.UseVisualStyleBackColor = false;
            btnTimKiem.Click += btnTimKiem_Click;
            // 
            // lblLoc
            // 
            lblLoc.AutoSize = true;
            lblLoc.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblLoc.Location = new Point(510, 27);
            lblLoc.Name = "lblLoc";
            lblLoc.Size = new Size(91, 23);
            lblLoc.TabIndex = 3;
            lblLoc.Text = "Trạng thái:";
            // 
            // cboLocTrangThai
            // 
            cboLocTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLocTrangThai.Font = new Font("Segoe UI", 10F);
            cboLocTrangThai.FormattingEnabled = true;
            cboLocTrangThai.Items.AddRange(new object[] { "Tất cả", "Đạt", "Thi lại", "Học lại" });
            cboLocTrangThai.Location = new Point(590, 23);
            cboLocTrangThai.Name = "cboLocTrangThai";
            cboLocTrangThai.Size = new Size(180, 31);
            cboLocTrangThai.TabIndex = 4;
            cboLocTrangThai.SelectedIndexChanged += cboLocTrangThai_SelectedIndexChanged;
            // 
            // pnlThongKe
            // 
            pnlThongKe.BackColor = Color.Transparent;
            pnlThongKe.Controls.Add(lblTongSoMon);
            pnlThongKe.Controls.Add(lblDiemTB);
            pnlThongKe.Controls.Add(lblSoThiLai);
            pnlThongKe.Controls.Add(lblSoHocLai);
            pnlThongKe.Location = new Point(25, 195);
            pnlThongKe.Name = "pnlThongKe";
            pnlThongKe.Size = new Size(1150, 55);
            pnlThongKe.TabIndex = 3;
            // 
            // lblTongSoMon
            // 
            lblTongSoMon.AutoSize = true;
            lblTongSoMon.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblTongSoMon.ForeColor = Color.FromArgb(37, 99, 235);
            lblTongSoMon.Location = new Point(5, 17);
            lblTongSoMon.Name = "lblTongSoMon";
            lblTongSoMon.Size = new Size(129, 23);
            lblTongSoMon.TabIndex = 0;
            lblTongSoMon.Text = "Tổng số môn: 0";
            // 
            // lblDiemTB
            // 
            lblDiemTB.AutoSize = true;
            lblDiemTB.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblDiemTB.ForeColor = Color.FromArgb(16, 185, 129);
            lblDiemTB.Location = new Point(250, 17);
            lblDiemTB.Name = "lblDiemTB";
            lblDiemTB.Size = new Size(154, 23);
            lblDiemTB.TabIndex = 1;
            lblDiemTB.Text = "Điểm TB lần 1: 0.00";
            // 
            // lblSoThiLai
            // 
            lblSoThiLai.AutoSize = true;
            lblSoThiLai.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblSoThiLai.ForeColor = Color.FromArgb(245, 158, 11);
            lblSoThiLai.Location = new Point(510, 17);
            lblSoThiLai.Name = "lblSoThiLai";
            lblSoThiLai.Size = new Size(134, 23);
            lblSoThiLai.TabIndex = 2;
            lblSoThiLai.Text = "Số môn thi lại: 0";
            // 
            // lblSoHocLai
            // 
            lblSoHocLai.AutoSize = true;
            lblSoHocLai.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblSoHocLai.ForeColor = Color.FromArgb(239, 68, 68);
            lblSoHocLai.Location = new Point(750, 17);
            lblSoHocLai.Name = "lblSoHocLai";
            lblSoHocLai.Size = new Size(142, 23);
            lblSoHocLai.TabIndex = 3;
            lblSoHocLai.Text = "Số môn học lại: 0";
            // 
            // lblDanhSach
            // 
            lblDanhSach.AutoSize = true;
            lblDanhSach.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            lblDanhSach.ForeColor = Color.FromArgb(15, 23, 42);
            lblDanhSach.Location = new Point(25, 255);
            lblDanhSach.Name = "lblDanhSach";
            lblDanhSach.Size = new Size(255, 28);
            lblDanhSach.TabIndex = 2;
            lblDanhSach.Text = "Danh sách kết quả học tập";
            // 
            // dgvDiem
            // 
            dgvDiem.AllowUserToAddRows = false;
            dgvDiem.AllowUserToDeleteRows = false;
            dgvDiem.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(248, 250, 252);
            dgvDiem.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvDiem.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDiem.BackgroundColor = Color.White;
            dgvDiem.BorderStyle = BorderStyle.None;
            dgvDiem.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvDiem.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle2.Font = new Font("Segoe UI Semibold", 9F);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dgvDiem.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvDiem.ColumnHeadersHeight = 38;
            dgvDiem.EnableHeadersVisualStyles = false;
            dgvDiem.Location = new Point(25, 285);
            dgvDiem.MultiSelect = false;
            dgvDiem.Name = "dgvDiem";
            dgvDiem.ReadOnly = true;
            dgvDiem.RowHeadersVisible = false;
            dgvDiem.RowHeadersWidth = 51;
            dgvDiem.RowTemplate.Height = 32;
            dgvDiem.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDiem.Size = new Size(1150, 210);
            dgvDiem.TabIndex = 1;
            dgvDiem.CellClick += dgvDiem_CellClick;
            // 
            // pnlNhap
            // 
            pnlNhap.BackColor = Color.White;
            pnlNhap.Controls.Add(lblMaSinhVien);
            pnlNhap.Controls.Add(txtMaSinhVien);
            pnlNhap.Controls.Add(lblMaMonHoc);
            pnlNhap.Controls.Add(txtMaMonHoc);
            pnlNhap.Controls.Add(lblTenMonHoc);
            pnlNhap.Controls.Add(txtTenMonHoc);
            pnlNhap.Controls.Add(lblSoTinChi);
            pnlNhap.Controls.Add(txtSoTinChi);
            pnlNhap.Controls.Add(lblDiemLan1);
            pnlNhap.Controls.Add(txtDiemLan1);
            pnlNhap.Controls.Add(lblDiemThiLai);
            pnlNhap.Controls.Add(txtDiemThiLai);
            pnlNhap.Controls.Add(lblHocKy);
            pnlNhap.Controls.Add(cboHocKy);
            pnlNhap.Controls.Add(lblNamHoc);
            pnlNhap.Controls.Add(txtNamHoc);
            pnlNhap.Controls.Add(lblTrangThai);
            pnlNhap.Controls.Add(btnThem);
            pnlNhap.Controls.Add(btnSua);
            pnlNhap.Controls.Add(btnXoa);
            pnlNhap.Controls.Add(btnLamMoi);
            pnlNhap.Controls.Add(btnDong);
            pnlNhap.Location = new Point(25, 510);
            pnlNhap.Name = "pnlNhap";
            pnlNhap.Size = new Size(1150, 195);
            pnlNhap.TabIndex = 0;
            // 
            // lblMaSinhVien
            // 
            lblMaSinhVien.AutoSize = true;
            lblMaSinhVien.Location = new Point(20, 20);
            lblMaSinhVien.Name = "lblMaSinhVien";
            lblMaSinhVien.Size = new Size(101, 21);
            lblMaSinhVien.TabIndex = 0;
            lblMaSinhVien.Text = "Mã sinh viên:";
            // 
            // txtMaSinhVien
            // 
            txtMaSinhVien.Location = new Point(110, 17);
            txtMaSinhVien.Name = "txtMaSinhVien";
            txtMaSinhVien.Size = new Size(150, 29);
            txtMaSinhVien.TabIndex = 1;
            // 
            // lblMaMonHoc
            // 
            lblMaMonHoc.AutoSize = true;
            lblMaMonHoc.Location = new Point(290, 20);
            lblMaMonHoc.Name = "lblMaMonHoc";
            lblMaMonHoc.Size = new Size(71, 21);
            lblMaMonHoc.TabIndex = 2;
            lblMaMonHoc.Text = "Mã môn:";
            // 
            // txtMaMonHoc
            // 
            txtMaMonHoc.Location = new Point(350, 17);
            txtMaMonHoc.Name = "txtMaMonHoc";
            txtMaMonHoc.Size = new Size(130, 29);
            txtMaMonHoc.TabIndex = 3;
            // 
            // lblTenMonHoc
            // 
            lblTenMonHoc.AutoSize = true;
            lblTenMonHoc.Location = new Point(505, 20);
            lblTenMonHoc.Name = "lblTenMonHoc";
            lblTenMonHoc.Size = new Size(72, 21);
            lblTenMonHoc.TabIndex = 4;
            lblTenMonHoc.Text = "Tên môn:";
            // 
            // txtTenMonHoc
            // 
            txtTenMonHoc.Location = new Point(570, 17);
            txtTenMonHoc.Name = "txtTenMonHoc";
            txtTenMonHoc.Size = new Size(250, 29);
            txtTenMonHoc.TabIndex = 5;
            // 
            // lblSoTinChi
            // 
            lblSoTinChi.AutoSize = true;
            lblSoTinChi.Location = new Point(845, 20);
            lblSoTinChi.Name = "lblSoTinChi";
            lblSoTinChi.Size = new Size(58, 21);
            lblSoTinChi.TabIndex = 6;
            lblSoTinChi.Text = "Tín chỉ:";
            // 
            // txtSoTinChi
            // 
            txtSoTinChi.Location = new Point(900, 17);
            txtSoTinChi.Name = "txtSoTinChi";
            txtSoTinChi.Size = new Size(70, 29);
            txtSoTinChi.TabIndex = 7;
            // 
            // lblDiemLan1
            // 
            lblDiemLan1.AutoSize = true;
            lblDiemLan1.Location = new Point(20, 65);
            lblDiemLan1.Name = "lblDiemLan1";
            lblDiemLan1.Size = new Size(88, 21);
            lblDiemLan1.TabIndex = 8;
            lblDiemLan1.Text = "Điểm lần 1:";
            // 
            // txtDiemLan1
            // 
            txtDiemLan1.Location = new Point(110, 62);
            txtDiemLan1.Name = "txtDiemLan1";
            txtDiemLan1.Size = new Size(150, 29);
            txtDiemLan1.TabIndex = 9;
            // 
            // lblDiemThiLai
            // 
            lblDiemThiLai.AutoSize = true;
            lblDiemThiLai.Location = new Point(290, 65);
            lblDiemThiLai.Name = "lblDiemThiLai";
            lblDiemThiLai.Size = new Size(92, 21);
            lblDiemThiLai.TabIndex = 10;
            lblDiemThiLai.Text = "Điểm thi lại:";
            // 
            // txtDiemThiLai
            // 
            txtDiemThiLai.Location = new Point(380, 62);
            txtDiemThiLai.Name = "txtDiemThiLai";
            txtDiemThiLai.Size = new Size(130, 29);
            txtDiemThiLai.TabIndex = 11;
            // 
            // lblHocKy
            // 
            lblHocKy.AutoSize = true;
            lblHocKy.Location = new Point(535, 65);
            lblHocKy.Name = "lblHocKy";
            lblHocKy.Size = new Size(60, 21);
            lblHocKy.TabIndex = 12;
            lblHocKy.Text = "Học kỳ:";
            // 
            // cboHocKy
            // 
            cboHocKy.DropDownStyle = ComboBoxStyle.DropDownList;
            cboHocKy.FormattingEnabled = true;
            cboHocKy.Items.AddRange(new object[] { "Học kỳ 1", "Học kỳ 2", "Học kỳ hè" });
            cboHocKy.Location = new Point(595, 62);
            cboHocKy.Name = "cboHocKy";
            cboHocKy.Size = new Size(140, 29);
            cboHocKy.TabIndex = 13;
            // 
            // lblNamHoc
            // 
            lblNamHoc.AutoSize = true;
            lblNamHoc.Location = new Point(765, 65);
            lblNamHoc.Name = "lblNamHoc";
            lblNamHoc.Size = new Size(76, 21);
            lblNamHoc.TabIndex = 14;
            lblNamHoc.Text = "Năm học:";
            // 
            // txtNamHoc
            // 
            txtNamHoc.Location = new Point(835, 62);
            txtNamHoc.Name = "txtNamHoc";
            txtNamHoc.Size = new Size(135, 29);
            txtNamHoc.TabIndex = 15;
            // 
            // lblTrangThai
            // 
            lblTrangThai.AutoSize = true;
            lblTrangThai.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblTrangThai.ForeColor = Color.FromArgb(37, 99, 235);
            lblTrangThai.Location = new Point(20, 105);
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Size = new Size(207, 23);
            lblTrangThai.TabIndex = 16;
            lblTrangThai.Text = "Trạng thái: Chưa xác định";
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.FromArgb(37, 99, 235);
            btnThem.FlatAppearance.BorderSize = 0;
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.ForeColor = Color.White;
            btnThem.Location = new Point(410, 145);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(100, 35);
            btnThem.TabIndex = 17;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // btnSua
            // 
            btnSua.BackColor = Color.FromArgb(16, 185, 129);
            btnSua.FlatAppearance.BorderSize = 0;
            btnSua.FlatStyle = FlatStyle.Flat;
            btnSua.ForeColor = Color.White;
            btnSua.Location = new Point(525, 145);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(100, 35);
            btnSua.TabIndex = 18;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = false;
            btnSua.Click += btnSua_Click;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.FromArgb(239, 68, 68);
            btnXoa.FlatAppearance.BorderSize = 0;
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.ForeColor = Color.White;
            btnXoa.Location = new Point(640, 145);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(100, 35);
            btnXoa.TabIndex = 19;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnLamMoi
            // 
            btnLamMoi.BackColor = Color.FromArgb(245, 158, 11);
            btnLamMoi.FlatAppearance.BorderSize = 0;
            btnLamMoi.FlatStyle = FlatStyle.Flat;
            btnLamMoi.ForeColor = Color.White;
            btnLamMoi.Location = new Point(755, 145);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(100, 35);
            btnLamMoi.TabIndex = 20;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = false;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // btnDong
            // 
            btnDong.BackColor = Color.FromArgb(71, 85, 105);
            btnDong.FlatAppearance.BorderSize = 0;
            btnDong.FlatStyle = FlatStyle.Flat;
            btnDong.ForeColor = Color.White;
            btnDong.Location = new Point(870, 145);
            btnDong.Name = "btnDong";
            btnDong.Size = new Size(100, 35);
            btnDong.TabIndex = 21;
            btnDong.Text = "Đóng";
            btnDong.UseVisualStyleBackColor = false;
            btnDong.Click += btnDong_Click;
            // 
            // QuanLyDiem
            // 
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(1200, 760);
            Controls.Add(pnlNhap);
            Controls.Add(dgvDiem);
            Controls.Add(lblDanhSach);
            Controls.Add(pnlThongKe);
            Controls.Add(pnlTimKiem);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 9.5F);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MinimumSize = new Size(1050, 700);
            Name = "QuanLyDiem";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý điểm";
            Load += QuanLyDiem_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlTimKiem.ResumeLayout(false);
            pnlTimKiem.PerformLayout();
            pnlThongKe.ResumeLayout(false);
            pnlThongKe.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDiem).EndInit();
            pnlNhap.ResumeLayout(false);
            pnlNhap.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}