namespace QuanLySinhVienCS
{
    partial class QuanLySinhVien
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(QuanLySinhVien));
            pnlTop = new Panel();
            btnDong = new Button();
            lblPhuDe = new Label();
            lblTieuDe = new Label();
            pnlThongTin = new Panel();
            lblThongTin = new Label();
            lblMaSinhVien = new Label();
            txtMaSinhVien = new TextBox();
            lblHoTen = new Label();
            txtHoTen = new TextBox();
            lblNgaySinh = new Label();
            dtpNgaySinh = new DateTimePicker();
            lblGioiTinh = new Label();
            cboGioiTinh = new ComboBox();
            lblLop = new Label();
            txtLop = new TextBox();
            lblKhoa = new Label();
            txtKhoa = new TextBox();
            lblSoDienThoai = new Label();
            txtSoDienThoai = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblDiaChi = new Label();
            txtDiaChi = new TextBox();
            lblSoSinhVien = new Label();
            lblSoNam = new Label();
            lblSoNu = new Label();
            pnlChucNang = new Panel();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnLamMoi = new Button();
            pnlTimKiem = new Panel();
            lblTimKiem = new Label();
            txtTimKiem = new TextBox();
            btnTimKiem = new Button();
            lblDanhSach = new Label();
            dgvSinhVien = new DataGridView();
            pnlTop.SuspendLayout();
            pnlThongTin.SuspendLayout();
            pnlChucNang.SuspendLayout();
            pnlTimKiem.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).BeginInit();
            SuspendLayout();
            // 
            // pnlTop
            // 
            pnlTop.BackColor = Color.FromArgb(30, 41, 59);
            pnlTop.Controls.Add(btnDong);
            pnlTop.Controls.Add(lblPhuDe);
            pnlTop.Controls.Add(lblTieuDe);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Margin = new Padding(3, 4, 3, 4);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(1349, 120);
            pnlTop.TabIndex = 0;
            // 
            // btnDong
            // 
            btnDong.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDong.BackColor = Color.FromArgb(51, 65, 85);
            btnDong.FlatAppearance.BorderSize = 0;
            btnDong.FlatStyle = FlatStyle.Flat;
            btnDong.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            btnDong.ForeColor = Color.White;
            btnDong.Location = new Point(1223, 33);
            btnDong.Margin = new Padding(3, 4, 3, 4);
            btnDong.Name = "btnDong";
            btnDong.Size = new Size(91, 51);
            btnDong.TabIndex = 2;
            btnDong.Text = "Đóng";
            btnDong.UseVisualStyleBackColor = false;
            btnDong.Click += btnDong_Click;
            // 
            // lblPhuDe
            // 
            lblPhuDe.AutoSize = true;
            lblPhuDe.Font = new Font("Segoe UI", 9.5F);
            lblPhuDe.ForeColor = Color.FromArgb(203, 213, 225);
            lblPhuDe.Location = new Point(39, 76);
            lblPhuDe.Name = "lblPhuDe";
            lblPhuDe.Size = new Size(260, 21);
            lblPhuDe.TabIndex = 1;
            lblPhuDe.Text = "Quản lý thông tin và hồ sơ sinh viên";
            // 
            // lblTieuDe
            // 
            lblTieuDe.AutoSize = true;
            lblTieuDe.Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.White;
            lblTieuDe.Location = new Point(34, 21);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(313, 50);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "Quản lý sinh viên";
            // 
            // pnlThongTin
            // 
            pnlThongTin.BackColor = Color.White;
            pnlThongTin.Controls.Add(lblThongTin);
            pnlThongTin.Controls.Add(lblMaSinhVien);
            pnlThongTin.Controls.Add(txtMaSinhVien);
            pnlThongTin.Controls.Add(lblHoTen);
            pnlThongTin.Controls.Add(txtHoTen);
            pnlThongTin.Controls.Add(lblNgaySinh);
            pnlThongTin.Controls.Add(dtpNgaySinh);
            pnlThongTin.Controls.Add(lblGioiTinh);
            pnlThongTin.Controls.Add(cboGioiTinh);
            pnlThongTin.Controls.Add(lblLop);
            pnlThongTin.Controls.Add(txtLop);
            pnlThongTin.Controls.Add(lblKhoa);
            pnlThongTin.Controls.Add(txtKhoa);
            pnlThongTin.Controls.Add(lblSoDienThoai);
            pnlThongTin.Controls.Add(txtSoDienThoai);
            pnlThongTin.Controls.Add(lblEmail);
            pnlThongTin.Controls.Add(txtEmail);
            pnlThongTin.Controls.Add(lblDiaChi);
            pnlThongTin.Controls.Add(txtDiaChi);
            pnlThongTin.Location = new Point(29, 147);
            pnlThongTin.Margin = new Padding(3, 4, 3, 4);
            pnlThongTin.Name = "pnlThongTin";
            pnlThongTin.Size = new Size(1291, 307);
            pnlThongTin.TabIndex = 1;
            // 
            // lblThongTin
            // 
            lblThongTin.AutoSize = true;
            lblThongTin.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
            lblThongTin.ForeColor = Color.FromArgb(30, 41, 59);
            lblThongTin.Location = new Point(23, 20);
            lblThongTin.Name = "lblThongTin";
            lblThongTin.Size = new Size(205, 30);
            lblThongTin.TabIndex = 0;
            lblThongTin.Text = "Thông tin sinh viên";
            // 
            // lblMaSinhVien
            // 
            lblMaSinhVien.AutoSize = true;
            lblMaSinhVien.Font = new Font("Segoe UI", 9.5F);
            lblMaSinhVien.ForeColor = Color.FromArgb(71, 85, 105);
            lblMaSinhVien.Location = new Point(25, 83);
            lblMaSinhVien.Name = "lblMaSinhVien";
            lblMaSinhVien.Size = new Size(98, 21);
            lblMaSinhVien.TabIndex = 1;
            lblMaSinhVien.Text = "Mã sinh viên";
            // 
            // txtMaSinhVien
            // 
            txtMaSinhVien.BorderStyle = BorderStyle.FixedSingle;
            txtMaSinhVien.Font = new Font("Segoe UI", 10F);
            txtMaSinhVien.Location = new Point(137, 77);
            txtMaSinhVien.Margin = new Padding(3, 4, 3, 4);
            txtMaSinhVien.Name = "txtMaSinhVien";
            txtMaSinhVien.Size = new Size(343, 30);
            txtMaSinhVien.TabIndex = 2;
            // 
            // lblHoTen
            // 
            lblHoTen.AutoSize = true;
            lblHoTen.Font = new Font("Segoe UI", 9.5F);
            lblHoTen.ForeColor = Color.FromArgb(71, 85, 105);
            lblHoTen.Location = new Point(537, 83);
            lblHoTen.Name = "lblHoTen";
            lblHoTen.Size = new Size(56, 21);
            lblHoTen.TabIndex = 3;
            lblHoTen.Text = "Họ tên";
            // 
            // txtHoTen
            // 
            txtHoTen.BorderStyle = BorderStyle.FixedSingle;
            txtHoTen.Font = new Font("Segoe UI", 10F);
            txtHoTen.Location = new Point(629, 77);
            txtHoTen.Margin = new Padding(3, 4, 3, 4);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(617, 30);
            txtHoTen.TabIndex = 4;
            // 
            // lblNgaySinh
            // 
            lblNgaySinh.AutoSize = true;
            lblNgaySinh.Font = new Font("Segoe UI", 9.5F);
            lblNgaySinh.ForeColor = Color.FromArgb(71, 85, 105);
            lblNgaySinh.Location = new Point(25, 137);
            lblNgaySinh.Name = "lblNgaySinh";
            lblNgaySinh.Size = new Size(80, 21);
            lblNgaySinh.TabIndex = 5;
            lblNgaySinh.Text = "Ngày sinh";
            // 
            // dtpNgaySinh
            // 
            dtpNgaySinh.Font = new Font("Segoe UI", 10F);
            dtpNgaySinh.Format = DateTimePickerFormat.Short;
            dtpNgaySinh.Location = new Point(137, 132);
            dtpNgaySinh.Margin = new Padding(3, 4, 3, 4);
            dtpNgaySinh.Name = "dtpNgaySinh";
            dtpNgaySinh.Size = new Size(342, 30);
            dtpNgaySinh.TabIndex = 6;
            // 
            // lblGioiTinh
            // 
            lblGioiTinh.AutoSize = true;
            lblGioiTinh.Font = new Font("Segoe UI", 9.5F);
            lblGioiTinh.ForeColor = Color.FromArgb(71, 85, 105);
            lblGioiTinh.Location = new Point(537, 137);
            lblGioiTinh.Name = "lblGioiTinh";
            lblGioiTinh.Size = new Size(70, 21);
            lblGioiTinh.TabIndex = 7;
            lblGioiTinh.Text = "Giới tính";
            // 
            // cboGioiTinh
            // 
            cboGioiTinh.DropDownStyle = ComboBoxStyle.DropDownList;
            cboGioiTinh.Font = new Font("Segoe UI", 10F);
            cboGioiTinh.FormattingEnabled = true;
            cboGioiTinh.Items.AddRange(new object[] { "Nam", "Nữ" });
            cboGioiTinh.Location = new Point(629, 132);
            cboGioiTinh.Margin = new Padding(3, 4, 3, 4);
            cboGioiTinh.Name = "cboGioiTinh";
            cboGioiTinh.Size = new Size(617, 31);
            cboGioiTinh.TabIndex = 8;
            // 
            // lblLop
            // 
            lblLop.AutoSize = true;
            lblLop.Font = new Font("Segoe UI", 9.5F);
            lblLop.ForeColor = Color.FromArgb(71, 85, 105);
            lblLop.Location = new Point(25, 192);
            lblLop.Name = "lblLop";
            lblLop.Size = new Size(37, 21);
            lblLop.TabIndex = 9;
            lblLop.Text = "Lớp";
            // 
            // txtLop
            // 
            txtLop.BorderStyle = BorderStyle.FixedSingle;
            txtLop.Font = new Font("Segoe UI", 10F);
            txtLop.Location = new Point(137, 187);
            txtLop.Margin = new Padding(3, 4, 3, 4);
            txtLop.Name = "txtLop";
            txtLop.Size = new Size(343, 30);
            txtLop.TabIndex = 10;
            // 
            // lblKhoa
            // 
            lblKhoa.AutoSize = true;
            lblKhoa.Font = new Font("Segoe UI", 9.5F);
            lblKhoa.ForeColor = Color.FromArgb(71, 85, 105);
            lblKhoa.Location = new Point(537, 192);
            lblKhoa.Name = "lblKhoa";
            lblKhoa.Size = new Size(45, 21);
            lblKhoa.TabIndex = 11;
            lblKhoa.Text = "Khoa";
            // 
            // txtKhoa
            // 
            txtKhoa.BorderStyle = BorderStyle.FixedSingle;
            txtKhoa.Font = new Font("Segoe UI", 10F);
            txtKhoa.Location = new Point(629, 187);
            txtKhoa.Margin = new Padding(3, 4, 3, 4);
            txtKhoa.Name = "txtKhoa";
            txtKhoa.Size = new Size(617, 30);
            txtKhoa.TabIndex = 12;
            // 
            // lblSoDienThoai
            // 
            lblSoDienThoai.AutoSize = true;
            lblSoDienThoai.Font = new Font("Segoe UI", 9.5F);
            lblSoDienThoai.ForeColor = Color.FromArgb(71, 85, 105);
            lblSoDienThoai.Location = new Point(25, 247);
            lblSoDienThoai.Name = "lblSoDienThoai";
            lblSoDienThoai.Size = new Size(101, 21);
            lblSoDienThoai.TabIndex = 13;
            lblSoDienThoai.Text = "Số điện thoại";
            // 
            // txtSoDienThoai
            // 
            txtSoDienThoai.BorderStyle = BorderStyle.FixedSingle;
            txtSoDienThoai.Font = new Font("Segoe UI", 10F);
            txtSoDienThoai.Location = new Point(137, 241);
            txtSoDienThoai.Margin = new Padding(3, 4, 3, 4);
            txtSoDienThoai.Name = "txtSoDienThoai";
            txtSoDienThoai.Size = new Size(343, 30);
            txtSoDienThoai.TabIndex = 14;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 9.5F);
            lblEmail.ForeColor = Color.FromArgb(71, 85, 105);
            lblEmail.Location = new Point(537, 247);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(48, 21);
            lblEmail.TabIndex = 15;
            lblEmail.Text = "Email";
            // 
            // txtEmail
            // 
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.Font = new Font("Segoe UI", 10F);
            txtEmail.Location = new Point(629, 241);
            txtEmail.Margin = new Padding(3, 4, 3, 4);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(617, 30);
            txtEmail.TabIndex = 16;
            // 
            // lblDiaChi
            // 
            lblDiaChi.AutoSize = true;
            lblDiaChi.Font = new Font("Segoe UI", 9.5F);
            lblDiaChi.ForeColor = Color.FromArgb(71, 85, 105);
            lblDiaChi.Location = new Point(25, 0);
            lblDiaChi.Name = "lblDiaChi";
            lblDiaChi.Size = new Size(57, 21);
            lblDiaChi.TabIndex = 17;
            lblDiaChi.Text = "Địa chỉ";
            // 
            // txtDiaChi
            // 
            txtDiaChi.BorderStyle = BorderStyle.FixedSingle;
            txtDiaChi.Font = new Font("Segoe UI", 10F);
            txtDiaChi.Location = new Point(137, 0);
            txtDiaChi.Margin = new Padding(3, 4, 3, 4);
            txtDiaChi.Name = "txtDiaChi";
            txtDiaChi.Size = new Size(1108, 30);
            txtDiaChi.TabIndex = 18;
            txtDiaChi.Visible = false;
            // 
            // lblSoSinhVien
            // 
            lblSoSinhVien.AutoSize = true;
            lblSoSinhVien.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold);
            lblSoSinhVien.ForeColor = Color.FromArgb(37, 99, 235);
            lblSoSinhVien.Location = new Point(170, 92);
            lblSoSinhVien.Name = "lblSoSinhVien";
            lblSoSinhVien.Size = new Size(30, 32);
            lblSoSinhVien.TabIndex = 20;
            lblSoSinhVien.Text = "0";
            // 
            // lblSoNam
            // 
            lblSoNam.AutoSize = true;
            lblSoNam.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold);
            lblSoNam.ForeColor = Color.FromArgb(16, 185, 129);
            lblSoNam.Location = new Point(360, 92);
            lblSoNam.Name = "lblSoNam";
            lblSoNam.Size = new Size(30, 32);
            lblSoNam.TabIndex = 21;
            lblSoNam.Text = "0";
            // 
            // lblSoNu
            // 
            lblSoNu.AutoSize = true;
            lblSoNu.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold);
            lblSoNu.ForeColor = Color.FromArgb(236, 72, 153);
            lblSoNu.Location = new Point(550, 92);
            lblSoNu.Name = "lblSoNu";
            lblSoNu.Size = new Size(30, 32);
            lblSoNu.TabIndex = 22;
            lblSoNu.Text = "0";
            // 
            // pnlChucNang
            // 
            pnlChucNang.BackColor = Color.White;
            pnlChucNang.Controls.Add(btnThem);
            pnlChucNang.Controls.Add(btnSua);
            pnlChucNang.Controls.Add(btnXoa);
            pnlChucNang.Controls.Add(btnLamMoi);
            pnlChucNang.Location = new Point(29, 467);
            pnlChucNang.Margin = new Padding(3, 4, 3, 4);
            pnlChucNang.Name = "pnlChucNang";
            pnlChucNang.Size = new Size(1291, 80);
            pnlChucNang.TabIndex = 2;
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.FromArgb(37, 99, 235);
            btnThem.FlatAppearance.BorderSize = 0;
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            btnThem.ForeColor = Color.White;
            btnThem.Location = new Point(23, 13);
            btnThem.Margin = new Padding(3, 4, 3, 4);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(149, 53);
            btnThem.TabIndex = 0;
            btnThem.Text = "＋  Thêm";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // btnSua
            // 
            btnSua.BackColor = Color.FromArgb(16, 185, 129);
            btnSua.FlatAppearance.BorderSize = 0;
            btnSua.FlatStyle = FlatStyle.Flat;
            btnSua.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            btnSua.ForeColor = Color.White;
            btnSua.Location = new Point(189, 13);
            btnSua.Margin = new Padding(3, 4, 3, 4);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(149, 53);
            btnSua.TabIndex = 1;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = false;
            btnSua.Click += btnSua_Click;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.FromArgb(239, 68, 68);
            btnXoa.FlatAppearance.BorderSize = 0;
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            btnXoa.ForeColor = Color.White;
            btnXoa.Location = new Point(354, 13);
            btnXoa.Margin = new Padding(3, 4, 3, 4);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(149, 53);
            btnXoa.TabIndex = 2;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnLamMoi
            // 
            btnLamMoi.BackColor = Color.FromArgb(100, 116, 139);
            btnLamMoi.FlatAppearance.BorderSize = 0;
            btnLamMoi.FlatStyle = FlatStyle.Flat;
            btnLamMoi.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            btnLamMoi.ForeColor = Color.White;
            btnLamMoi.Location = new Point(520, 13);
            btnLamMoi.Margin = new Padding(3, 4, 3, 4);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(149, 53);
            btnLamMoi.TabIndex = 3;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = false;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // pnlTimKiem
            // 
            pnlTimKiem.BackColor = Color.White;
            pnlTimKiem.Controls.Add(lblTimKiem);
            pnlTimKiem.Controls.Add(txtTimKiem);
            pnlTimKiem.Controls.Add(btnTimKiem);
            pnlTimKiem.Location = new Point(29, 560);
            pnlTimKiem.Margin = new Padding(3, 4, 3, 4);
            pnlTimKiem.Name = "pnlTimKiem";
            pnlTimKiem.Size = new Size(1291, 87);
            pnlTimKiem.TabIndex = 3;
            // 
            // lblTimKiem
            // 
            lblTimKiem.AutoSize = true;
            lblTimKiem.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblTimKiem.ForeColor = Color.FromArgb(51, 65, 85);
            lblTimKiem.Location = new Point(23, 31);
            lblTimKiem.Name = "lblTimKiem";
            lblTimKiem.Size = new Size(80, 23);
            lblTimKiem.TabIndex = 0;
            lblTimKiem.Text = "Tìm kiếm";
            // 
            // txtTimKiem
            // 
            txtTimKiem.BorderStyle = BorderStyle.FixedSingle;
            txtTimKiem.Font = new Font("Segoe UI", 10F);
            txtTimKiem.Location = new Point(120, 25);
            txtTimKiem.Margin = new Padding(3, 4, 3, 4);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(708, 30);
            txtTimKiem.TabIndex = 1;
            txtTimKiem.KeyDown += txtTimKiem_KeyDown;
            // 
            // btnTimKiem
            // 
            btnTimKiem.BackColor = Color.FromArgb(37, 99, 235);
            btnTimKiem.FlatAppearance.BorderSize = 0;
            btnTimKiem.FlatStyle = FlatStyle.Flat;
            btnTimKiem.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            btnTimKiem.ForeColor = Color.White;
            btnTimKiem.Location = new Point(846, 17);
            btnTimKiem.Margin = new Padding(3, 4, 3, 4);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(137, 51);
            btnTimKiem.TabIndex = 2;
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.UseVisualStyleBackColor = false;
            btnTimKiem.Click += btnTimKiem_Click;
            // 
            // lblDanhSach
            // 
            lblDanhSach.AutoSize = true;
            lblDanhSach.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
            lblDanhSach.ForeColor = Color.FromArgb(30, 41, 59);
            lblDanhSach.Location = new Point(51, 667);
            lblDanhSach.Name = "lblDanhSach";
            lblDanhSach.Size = new Size(210, 30);
            lblDanhSach.TabIndex = 4;
            lblDanhSach.Text = "Danh sách sinh viên";
            // 
            // dgvSinhVien
            // 
            dgvSinhVien.AllowUserToAddRows = false;
            dgvSinhVien.AllowUserToDeleteRows = false;
            dgvSinhVien.AllowUserToResizeRows = false;
            dgvSinhVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSinhVien.BackgroundColor = Color.White;
            dgvSinhVien.BorderStyle = BorderStyle.None;
            dgvSinhVien.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvSinhVien.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle1.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvSinhVien.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvSinhVien.ColumnHeadersHeight = 42;
            dgvSinhVien.EnableHeadersVisualStyles = false;
            dgvSinhVien.GridColor = Color.FromArgb(226, 232, 240);
            dgvSinhVien.Location = new Point(29, 713);
            dgvSinhVien.Margin = new Padding(3, 4, 3, 4);
            dgvSinhVien.MultiSelect = false;
            dgvSinhVien.Name = "dgvSinhVien";
            dgvSinhVien.ReadOnly = true;
            dgvSinhVien.RowHeadersVisible = false;
            dgvSinhVien.RowHeadersWidth = 30;
            dgvSinhVien.RowTemplate.Height = 36;
            dgvSinhVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSinhVien.Size = new Size(1291, 327);
            dgvSinhVien.TabIndex = 5;
            dgvSinhVien.CellClick += dgvSinhVien_CellClick;
            // 
            // QuanLySinhVien
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(1349, 1055);
            Controls.Add(dgvSinhVien);
            Controls.Add(lblDanhSach);
            Controls.Add(pnlTimKiem);
            Controls.Add(pnlChucNang);
            Controls.Add(pnlThongTin);
            Controls.Add(pnlTop);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "QuanLySinhVien";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý sinh viên";
            Load += QuanLySinhVien_Load;
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            pnlThongTin.ResumeLayout(false);
            pnlThongTin.PerformLayout();
            pnlChucNang.ResumeLayout(false);
            pnlTimKiem.ResumeLayout(false);
            pnlTimKiem.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblPhuDe;
        private System.Windows.Forms.Button btnDong;

        private System.Windows.Forms.Panel pnlThongTin;
        private System.Windows.Forms.Label lblThongTin;

        private System.Windows.Forms.Label lblMaSinhVien;
        private System.Windows.Forms.TextBox txtMaSinhVien;

        private System.Windows.Forms.Label lblHoTen;
        private System.Windows.Forms.TextBox txtHoTen;

        private System.Windows.Forms.Label lblNgaySinh;
        private System.Windows.Forms.DateTimePicker dtpNgaySinh;

        private System.Windows.Forms.Label lblGioiTinh;
        private System.Windows.Forms.ComboBox cboGioiTinh;

        private System.Windows.Forms.Label lblLop;
        private System.Windows.Forms.TextBox txtLop;

        private System.Windows.Forms.Label lblKhoa;
        private System.Windows.Forms.TextBox txtKhoa;

        private System.Windows.Forms.Label lblSoDienThoai;
        private System.Windows.Forms.TextBox txtSoDienThoai;

        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;

        private System.Windows.Forms.Label lblDiaChi;
        private System.Windows.Forms.TextBox txtDiaChi;

        private System.Windows.Forms.Panel pnlChucNang;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnLamMoi;

        private System.Windows.Forms.Panel pnlTimKiem;
        private System.Windows.Forms.Label lblTimKiem;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.Button btnTimKiem;

        private System.Windows.Forms.Label lblDanhSach;
        private System.Windows.Forms.DataGridView dgvSinhVien;
        private System.Windows.Forms.Label lblSoSinhVien;
        private System.Windows.Forms.Label lblSoNam;
        private System.Windows.Forms.Label lblSoNu;
    }
}