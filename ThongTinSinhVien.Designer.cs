namespace QuanLySinhVienCS
{
    partial class ThongTinSinhVien
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblMoTa;

        private System.Windows.Forms.Panel pnlScroll;

        private System.Windows.Forms.Panel pnlThongTin;
        private System.Windows.Forms.Label lblTieuDeThongTin;

        private System.Windows.Forms.Label lblMaSVTitle;
        private System.Windows.Forms.Label lblHoTenTitle;
        private System.Windows.Forms.Label lblNgaySinhTitle;
        private System.Windows.Forms.Label lblGioiTinhTitle;
        private System.Windows.Forms.Label lblLopTitle;
        private System.Windows.Forms.Label lblKhoaTitle;
        private System.Windows.Forms.Label lblSDTTitle;
        private System.Windows.Forms.Label lblEmailTitle;
        private System.Windows.Forms.Label lblDiaChiTitle;

        private System.Windows.Forms.Label lblMaSinhVien;
        private System.Windows.Forms.Label lblHoTen;
        private System.Windows.Forms.Label lblNgaySinh;
        private System.Windows.Forms.Label lblGioiTinh;
        private System.Windows.Forms.Label lblLop;
        private System.Windows.Forms.Label lblKhoa;
        private System.Windows.Forms.Label lblSoDienThoai;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label lblDiaChi;

        private System.Windows.Forms.PictureBox picAnhSinhVien;

        private System.Windows.Forms.Panel pnlKetQua;
        private System.Windows.Forms.Label lblTieuDeKetQua;
        private System.Windows.Forms.DataGridView dgvKetQua;

        private System.Windows.Forms.Panel pnlThongKe;
        private System.Windows.Forms.Label lblDat;
        private System.Windows.Forms.Label lblThiLai;
        private System.Windows.Forms.Label lblHocLai;

        private System.Windows.Forms.Panel pnlLop;
        private System.Windows.Forms.Label lblTieuDeLop;

        private System.Windows.Forms.Label lblMaLopTitle;
        private System.Windows.Forms.Label lblTenLopTitle;
        private System.Windows.Forms.Label lblKhoaLopTitle;
        private System.Windows.Forms.Label lblGiaoVienTitle;

        private System.Windows.Forms.Label lblMaLop;
        private System.Windows.Forms.Label lblTenLop;
        private System.Windows.Forms.Label lblKhoaLop;
        private System.Windows.Forms.Label lblGiaoVien;
        private Button btnDong;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            if (disposing)
            {
                if (picAnhSinhVien != null &&
                    picAnhSinhVien.Image != null)
                {
                    picAnhSinhVien.Image.Dispose();
                }
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ThongTinSinhVien));
            pnlHeader = new Panel();
            label2 = new Label();
            label1 = new Label();
            btnDong = new Button();
            lblMoTa = new Label();
            lblTieuDe = new Label();
            pnlScroll = new Panel();
            pnlThongTin = new Panel();
            lblTieuDeThongTin = new Label();
            lblMaSVTitle = new Label();
            lblHoTenTitle = new Label();
            lblNgaySinhTitle = new Label();
            lblGioiTinhTitle = new Label();
            lblLopTitle = new Label();
            lblKhoaTitle = new Label();
            lblSDTTitle = new Label();
            lblEmailTitle = new Label();
            lblDiaChiTitle = new Label();
            lblMaSinhVien = new Label();
            lblHoTen = new Label();
            lblNgaySinh = new Label();
            lblGioiTinh = new Label();
            lblLop = new Label();
            lblKhoa = new Label();
            lblSoDienThoai = new Label();
            lblEmail = new Label();
            lblDiaChi = new Label();
            picAnhSinhVien = new PictureBox();
            pnlKetQua = new Panel();
            dgvKetQua = new DataGridView();
            lblTieuDeKetQua = new Label();
            pnlThongKe = new Panel();
            lblDat = new Label();
            lblThiLai = new Label();
            lblHocLai = new Label();
            pnlLop = new Panel();
            lblTieuDeLop = new Label();
            lblMaLopTitle = new Label();
            lblTenLopTitle = new Label();
            lblKhoaLopTitle = new Label();
            lblGiaoVienTitle = new Label();
            lblMaLop = new Label();
            lblTenLop = new Label();
            lblKhoaLop = new Label();
            lblGiaoVien = new Label();
            label3 = new Label();
            pnlHeader.SuspendLayout();
            pnlScroll.SuspendLayout();
            pnlThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picAnhSinhVien).BeginInit();
            pnlKetQua.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKetQua).BeginInit();
            pnlThongKe.SuspendLayout();
            pnlLop.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(30, 41, 59);
            pnlHeader.Controls.Add(label3);
            pnlHeader.Controls.Add(label2);
            pnlHeader.Controls.Add(label1);
            pnlHeader.Controls.Add(btnDong);
            pnlHeader.Controls.Add(lblMoTa);
            pnlHeader.Controls.Add(lblTieuDe);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1180, 105);
            pnlHeader.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            label2.ForeColor = Color.White;
            label2.Location = new Point(518, 42);
            label2.Name = "label2";
            label2.Size = new Size(258, 20);
            label2.TabIndex = 8;
            label2.Text = "Sinh Viên Thực Hiện : Lê Công Minh ";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.Location = new Point(518, 8);
            label1.Name = "label1";
            label1.Size = new Size(282, 20);
            label1.TabIndex = 7;
            label1.Text = "Giảng Viên Hướng Dẫn : Hoàng Sơn Hải";
            // 
            // btnDong
            // 
            btnDong.BackColor = Color.FromArgb(71, 85, 105);
            btnDong.Cursor = Cursors.Hand;
            btnDong.FlatAppearance.BorderSize = 0;
            btnDong.FlatStyle = FlatStyle.Flat;
            btnDong.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            btnDong.ForeColor = Color.White;
            btnDong.Location = new Point(1010, 30);
            btnDong.Name = "btnDong";
            btnDong.Size = new Size(142, 42);
            btnDong.TabIndex = 2;
            btnDong.Text = "Đóng";
            btnDong.UseVisualStyleBackColor = false;
            btnDong.Click += btnDong_Click;
            // 
            // lblMoTa
            // 
            lblMoTa.AutoSize = true;
            lblMoTa.Font = new Font("Segoe UI", 10.5F);
            lblMoTa.ForeColor = Color.FromArgb(203, 213, 225);
            lblMoTa.Location = new Point(28, 77);
            lblMoTa.Name = "lblMoTa";
            lblMoTa.Size = new Size(375, 25);
            lblMoTa.TabIndex = 0;
            lblMoTa.Text = "Thông tin cá nhân, lớp học và kết quả học tập";
            // 
            // lblTieuDe
            // 
            lblTieuDe.AutoSize = true;
            lblTieuDe.Font = new Font("Segoe UI Semibold", 24F, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.White;
            lblTieuDe.Location = new Point(28, 0);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(366, 54);
            lblTieuDe.TabIndex = 1;
            lblTieuDe.Text = "Thông tin sinh viên";
            // 
            // pnlScroll
            // 
            pnlScroll.AutoScroll = true;
            pnlScroll.BackColor = Color.FromArgb(241, 245, 249);
            pnlScroll.Controls.Add(pnlThongTin);
            pnlScroll.Controls.Add(pnlKetQua);
            pnlScroll.Controls.Add(pnlThongKe);
            pnlScroll.Controls.Add(pnlLop);
            pnlScroll.Dock = DockStyle.Fill;
            pnlScroll.Location = new Point(0, 105);
            pnlScroll.Name = "pnlScroll";
            pnlScroll.Padding = new Padding(28, 20, 28, 30);
            pnlScroll.Size = new Size(1180, 615);
            pnlScroll.TabIndex = 0;
            // 
            // pnlThongTin
            // 
            pnlThongTin.BackColor = Color.White;
            pnlThongTin.Controls.Add(lblTieuDeThongTin);
            pnlThongTin.Controls.Add(lblMaSVTitle);
            pnlThongTin.Controls.Add(lblHoTenTitle);
            pnlThongTin.Controls.Add(lblNgaySinhTitle);
            pnlThongTin.Controls.Add(lblGioiTinhTitle);
            pnlThongTin.Controls.Add(lblLopTitle);
            pnlThongTin.Controls.Add(lblKhoaTitle);
            pnlThongTin.Controls.Add(lblSDTTitle);
            pnlThongTin.Controls.Add(lblEmailTitle);
            pnlThongTin.Controls.Add(lblDiaChiTitle);
            pnlThongTin.Controls.Add(lblMaSinhVien);
            pnlThongTin.Controls.Add(lblHoTen);
            pnlThongTin.Controls.Add(lblNgaySinh);
            pnlThongTin.Controls.Add(lblGioiTinh);
            pnlThongTin.Controls.Add(lblLop);
            pnlThongTin.Controls.Add(lblKhoa);
            pnlThongTin.Controls.Add(lblSoDienThoai);
            pnlThongTin.Controls.Add(lblEmail);
            pnlThongTin.Controls.Add(lblDiaChi);
            pnlThongTin.Controls.Add(picAnhSinhVien);
            pnlThongTin.Location = new Point(28, 20);
            pnlThongTin.Name = "pnlThongTin";
            pnlThongTin.Size = new Size(1124, 270);
            pnlThongTin.TabIndex = 0;
            // 
            // lblTieuDeThongTin
            // 
            lblTieuDeThongTin.AutoSize = true;
            lblTieuDeThongTin.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            lblTieuDeThongTin.ForeColor = Color.FromArgb(15, 23, 42);
            lblTieuDeThongTin.Location = new Point(24, 18);
            lblTieuDeThongTin.Name = "lblTieuDeThongTin";
            lblTieuDeThongTin.Size = new Size(212, 32);
            lblTieuDeThongTin.TabIndex = 0;
            lblTieuDeThongTin.Text = "Thông tin cá nhân";
            // 
            // lblMaSVTitle
            // 
            lblMaSVTitle.AutoSize = true;
            lblMaSVTitle.Font = new Font("Segoe UI Semibold", 9.5F);
            lblMaSVTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblMaSVTitle.Location = new Point(25, 65);
            lblMaSVTitle.Name = "lblMaSVTitle";
            lblMaSVTitle.Size = new Size(100, 21);
            lblMaSVTitle.TabIndex = 1;
            lblMaSVTitle.Text = "Mã sinh viên";
            // 
            // lblHoTenTitle
            // 
            lblHoTenTitle.AutoSize = true;
            lblHoTenTitle.Font = new Font("Segoe UI Semibold", 9.5F);
            lblHoTenTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblHoTenTitle.Location = new Point(390, 65);
            lblHoTenTitle.Name = "lblHoTenTitle";
            lblHoTenTitle.Size = new Size(60, 21);
            lblHoTenTitle.TabIndex = 2;
            lblHoTenTitle.Text = "Họ tên";
            // 
            // lblNgaySinhTitle
            // 
            lblNgaySinhTitle.AutoSize = true;
            lblNgaySinhTitle.Font = new Font("Segoe UI Semibold", 9.5F);
            lblNgaySinhTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblNgaySinhTitle.Location = new Point(723, 65);
            lblNgaySinhTitle.Name = "lblNgaySinhTitle";
            lblNgaySinhTitle.Size = new Size(81, 21);
            lblNgaySinhTitle.TabIndex = 3;
            lblNgaySinhTitle.Text = "Ngày sinh";
            // 
            // lblGioiTinhTitle
            // 
            lblGioiTinhTitle.AutoSize = true;
            lblGioiTinhTitle.Font = new Font("Segoe UI Semibold", 9.5F);
            lblGioiTinhTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblGioiTinhTitle.Location = new Point(25, 125);
            lblGioiTinhTitle.Name = "lblGioiTinhTitle";
            lblGioiTinhTitle.Size = new Size(71, 21);
            lblGioiTinhTitle.TabIndex = 4;
            lblGioiTinhTitle.Text = "Giới tính";
            // 
            // lblLopTitle
            // 
            lblLopTitle.AutoSize = true;
            lblLopTitle.Font = new Font("Segoe UI Semibold", 9.5F);
            lblLopTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblLopTitle.Location = new Point(390, 125);
            lblLopTitle.Name = "lblLopTitle";
            lblLopTitle.Size = new Size(38, 21);
            lblLopTitle.TabIndex = 5;
            lblLopTitle.Text = "Lớp";
            // 
            // lblKhoaTitle
            // 
            lblKhoaTitle.AutoSize = true;
            lblKhoaTitle.Font = new Font("Segoe UI Semibold", 9.5F);
            lblKhoaTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblKhoaTitle.Location = new Point(723, 125);
            lblKhoaTitle.Name = "lblKhoaTitle";
            lblKhoaTitle.Size = new Size(47, 21);
            lblKhoaTitle.TabIndex = 6;
            lblKhoaTitle.Text = "Khoa";
            // 
            // lblSDTTitle
            // 
            lblSDTTitle.AutoSize = true;
            lblSDTTitle.Font = new Font("Segoe UI Semibold", 9.5F);
            lblSDTTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblSDTTitle.Location = new Point(25, 185);
            lblSDTTitle.Name = "lblSDTTitle";
            lblSDTTitle.Size = new Size(106, 21);
            lblSDTTitle.TabIndex = 7;
            lblSDTTitle.Text = "Số điện thoại";
            // 
            // lblEmailTitle
            // 
            lblEmailTitle.AutoSize = true;
            lblEmailTitle.Font = new Font("Segoe UI Semibold", 9.5F);
            lblEmailTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblEmailTitle.Location = new Point(390, 185);
            lblEmailTitle.Name = "lblEmailTitle";
            lblEmailTitle.Size = new Size(48, 21);
            lblEmailTitle.TabIndex = 8;
            lblEmailTitle.Text = "Email";
            // 
            // lblDiaChiTitle
            // 
            lblDiaChiTitle.AutoSize = true;
            lblDiaChiTitle.Font = new Font("Segoe UI Semibold", 9.5F);
            lblDiaChiTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblDiaChiTitle.Location = new Point(723, 185);
            lblDiaChiTitle.Name = "lblDiaChiTitle";
            lblDiaChiTitle.Size = new Size(58, 21);
            lblDiaChiTitle.TabIndex = 9;
            lblDiaChiTitle.Text = "Địa chỉ";
            // 
            // lblMaSinhVien
            // 
            lblMaSinhVien.AutoSize = true;
            lblMaSinhVien.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            lblMaSinhVien.ForeColor = Color.FromArgb(37, 99, 235);
            lblMaSinhVien.Location = new Point(25, 88);
            lblMaSinhVien.Name = "lblMaSinhVien";
            lblMaSinhVien.Size = new Size(0, 25);
            lblMaSinhVien.TabIndex = 10;
            // 
            // lblHoTen
            // 
            lblHoTen.AutoSize = true;
            lblHoTen.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            lblHoTen.ForeColor = Color.FromArgb(15, 23, 42);
            lblHoTen.Location = new Point(390, 88);
            lblHoTen.Name = "lblHoTen";
            lblHoTen.Size = new Size(0, 25);
            lblHoTen.TabIndex = 11;
            // 
            // lblNgaySinh
            // 
            lblNgaySinh.AutoSize = true;
            lblNgaySinh.Font = new Font("Segoe UI", 10.5F);
            lblNgaySinh.ForeColor = Color.FromArgb(15, 23, 42);
            lblNgaySinh.Location = new Point(723, 88);
            lblNgaySinh.Name = "lblNgaySinh";
            lblNgaySinh.Size = new Size(0, 25);
            lblNgaySinh.TabIndex = 12;
            // 
            // lblGioiTinh
            // 
            lblGioiTinh.AutoSize = true;
            lblGioiTinh.Font = new Font("Segoe UI", 10.5F);
            lblGioiTinh.ForeColor = Color.FromArgb(15, 23, 42);
            lblGioiTinh.Location = new Point(25, 148);
            lblGioiTinh.Name = "lblGioiTinh";
            lblGioiTinh.Size = new Size(0, 25);
            lblGioiTinh.TabIndex = 13;
            // 
            // lblLop
            // 
            lblLop.AutoSize = true;
            lblLop.Font = new Font("Segoe UI", 10.5F);
            lblLop.ForeColor = Color.FromArgb(15, 23, 42);
            lblLop.Location = new Point(390, 148);
            lblLop.Name = "lblLop";
            lblLop.Size = new Size(0, 25);
            lblLop.TabIndex = 14;
            // 
            // lblKhoa
            // 
            lblKhoa.AutoSize = true;
            lblKhoa.Font = new Font("Segoe UI", 10.5F);
            lblKhoa.ForeColor = Color.FromArgb(15, 23, 42);
            lblKhoa.Location = new Point(723, 148);
            lblKhoa.Name = "lblKhoa";
            lblKhoa.Size = new Size(0, 25);
            lblKhoa.TabIndex = 15;
            // 
            // lblSoDienThoai
            // 
            lblSoDienThoai.AutoSize = true;
            lblSoDienThoai.Font = new Font("Segoe UI", 10.5F);
            lblSoDienThoai.ForeColor = Color.FromArgb(15, 23, 42);
            lblSoDienThoai.Location = new Point(25, 208);
            lblSoDienThoai.Name = "lblSoDienThoai";
            lblSoDienThoai.Size = new Size(0, 25);
            lblSoDienThoai.TabIndex = 16;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 10.5F);
            lblEmail.ForeColor = Color.FromArgb(15, 23, 42);
            lblEmail.Location = new Point(390, 208);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(0, 25);
            lblEmail.TabIndex = 17;
            // 
            // lblDiaChi
            // 
            lblDiaChi.AutoSize = true;
            lblDiaChi.Font = new Font("Segoe UI", 10.5F);
            lblDiaChi.ForeColor = Color.FromArgb(15, 23, 42);
            lblDiaChi.Location = new Point(760, 208);
            lblDiaChi.Name = "lblDiaChi";
            lblDiaChi.Size = new Size(0, 25);
            lblDiaChi.TabIndex = 18;
            // 
            // picAnhSinhVien
            // 
            picAnhSinhVien.BackColor = Color.FromArgb(248, 250, 252);
            picAnhSinhVien.BorderStyle = BorderStyle.FixedSingle;
            picAnhSinhVien.Location = new Point(946, 18);
            picAnhSinhVien.Name = "picAnhSinhVien";
            picAnhSinhVien.Size = new Size(175, 220);
            picAnhSinhVien.SizeMode = PictureBoxSizeMode.StretchImage;
            picAnhSinhVien.TabIndex = 20;
            picAnhSinhVien.TabStop = false;
            // 
            // pnlKetQua
            // 
            pnlKetQua.BackColor = Color.White;
            pnlKetQua.Controls.Add(dgvKetQua);
            pnlKetQua.Controls.Add(lblTieuDeKetQua);
            pnlKetQua.Location = new Point(28, 310);
            pnlKetQua.Name = "pnlKetQua";
            pnlKetQua.Size = new Size(1124, 360);
            pnlKetQua.TabIndex = 1;
            // 
            // dgvKetQua
            // 
            dgvKetQua.AllowUserToAddRows = false;
            dgvKetQua.AllowUserToDeleteRows = false;
            dgvKetQua.AllowUserToResizeRows = false;
            dgvKetQua.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKetQua.BackgroundColor = Color.White;
            dgvKetQua.BorderStyle = BorderStyle.None;
            dgvKetQua.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvKetQua.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvKetQua.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvKetQua.ColumnHeadersHeight = 42;
            dgvKetQua.EnableHeadersVisualStyles = false;
            dgvKetQua.Location = new Point(24, 58);
            dgvKetQua.MultiSelect = false;
            dgvKetQua.Name = "dgvKetQua";
            dgvKetQua.ReadOnly = true;
            dgvKetQua.RowHeadersVisible = false;
            dgvKetQua.RowHeadersWidth = 51;
            dgvKetQua.RowTemplate.Height = 36;
            dgvKetQua.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKetQua.Size = new Size(1076, 285);
            dgvKetQua.TabIndex = 0;
            // 
            // lblTieuDeKetQua
            // 
            lblTieuDeKetQua.AutoSize = true;
            lblTieuDeKetQua.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            lblTieuDeKetQua.ForeColor = Color.FromArgb(15, 23, 42);
            lblTieuDeKetQua.Location = new Point(24, 18);
            lblTieuDeKetQua.Name = "lblTieuDeKetQua";
            lblTieuDeKetQua.Size = new Size(188, 32);
            lblTieuDeKetQua.TabIndex = 1;
            lblTieuDeKetQua.Text = "Kết quả học tập";
            // 
            // pnlThongKe
            // 
            pnlThongKe.BackColor = Color.White;
            pnlThongKe.Controls.Add(lblDat);
            pnlThongKe.Controls.Add(lblThiLai);
            pnlThongKe.Controls.Add(lblHocLai);
            pnlThongKe.Location = new Point(28, 690);
            pnlThongKe.Name = "pnlThongKe";
            pnlThongKe.Size = new Size(1124, 80);
            pnlThongKe.TabIndex = 2;
            // 
            // lblDat
            // 
            lblDat.AutoSize = true;
            lblDat.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            lblDat.ForeColor = Color.FromArgb(16, 185, 129);
            lblDat.Location = new Point(30, 28);
            lblDat.Name = "lblDat";
            lblDat.Size = new Size(64, 25);
            lblDat.TabIndex = 0;
            lblDat.Text = "Đạt: 0";
            // 
            // lblThiLai
            // 
            lblThiLai.AutoSize = true;
            lblThiLai.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            lblThiLai.ForeColor = Color.FromArgb(245, 158, 11);
            lblThiLai.Location = new Point(350, 28);
            lblThiLai.Name = "lblThiLai";
            lblThiLai.Size = new Size(84, 25);
            lblThiLai.TabIndex = 1;
            lblThiLai.Text = "Thi lại: 0";
            // 
            // lblHocLai
            // 
            lblHocLai.AutoSize = true;
            lblHocLai.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            lblHocLai.ForeColor = Color.FromArgb(239, 68, 68);
            lblHocLai.Location = new Point(700, 28);
            lblHocLai.Name = "lblHocLai";
            lblHocLai.Size = new Size(92, 25);
            lblHocLai.TabIndex = 2;
            lblHocLai.Text = "Học lại: 0";
            // 
            // pnlLop
            // 
            pnlLop.BackColor = Color.White;
            pnlLop.Controls.Add(lblTieuDeLop);
            pnlLop.Controls.Add(lblMaLopTitle);
            pnlLop.Controls.Add(lblTenLopTitle);
            pnlLop.Controls.Add(lblKhoaLopTitle);
            pnlLop.Controls.Add(lblGiaoVienTitle);
            pnlLop.Controls.Add(lblMaLop);
            pnlLop.Controls.Add(lblTenLop);
            pnlLop.Controls.Add(lblKhoaLop);
            pnlLop.Controls.Add(lblGiaoVien);
            pnlLop.Location = new Point(28, 790);
            pnlLop.Name = "pnlLop";
            pnlLop.Size = new Size(1124, 190);
            pnlLop.TabIndex = 3;
            // 
            // lblTieuDeLop
            // 
            lblTieuDeLop.AutoSize = true;
            lblTieuDeLop.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            lblTieuDeLop.ForeColor = Color.FromArgb(15, 23, 42);
            lblTieuDeLop.Location = new Point(24, 18);
            lblTieuDeLop.Name = "lblTieuDeLop";
            lblTieuDeLop.Size = new Size(161, 32);
            lblTieuDeLop.TabIndex = 0;
            lblTieuDeLop.Text = "Thông tin lớp";
            // 
            // lblMaLopTitle
            // 
            lblMaLopTitle.AutoSize = true;
            lblMaLopTitle.Font = new Font("Segoe UI Semibold", 9.5F);
            lblMaLopTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblMaLopTitle.Location = new Point(25, 65);
            lblMaLopTitle.Name = "lblMaLopTitle";
            lblMaLopTitle.Size = new Size(61, 21);
            lblMaLopTitle.TabIndex = 1;
            lblMaLopTitle.Text = "Mã lớp";
            // 
            // lblTenLopTitle
            // 
            lblTenLopTitle.AutoSize = true;
            lblTenLopTitle.Font = new Font("Segoe UI Semibold", 9.5F);
            lblTenLopTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblTenLopTitle.Location = new Point(300, 65);
            lblTenLopTitle.Name = "lblTenLopTitle";
            lblTenLopTitle.Size = new Size(63, 21);
            lblTenLopTitle.TabIndex = 2;
            lblTenLopTitle.Text = "Tên lớp";
            // 
            // lblKhoaLopTitle
            // 
            lblKhoaLopTitle.AutoSize = true;
            lblKhoaLopTitle.Font = new Font("Segoe UI Semibold", 9.5F);
            lblKhoaLopTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblKhoaLopTitle.Location = new Point(600, 65);
            lblKhoaLopTitle.Name = "lblKhoaLopTitle";
            lblKhoaLopTitle.Size = new Size(47, 21);
            lblKhoaLopTitle.TabIndex = 3;
            lblKhoaLopTitle.Text = "Khoa";
            // 
            // lblGiaoVienTitle
            // 
            lblGiaoVienTitle.AutoSize = true;
            lblGiaoVienTitle.Font = new Font("Segoe UI Semibold", 9.5F);
            lblGiaoVienTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblGiaoVienTitle.Location = new Point(850, 65);
            lblGiaoVienTitle.Name = "lblGiaoVienTitle";
            lblGiaoVienTitle.Size = new Size(156, 21);
            lblGiaoVienTitle.TabIndex = 4;
            lblGiaoVienTitle.Text = "Giáo viên chủ nhiệm";
            // 
            // lblMaLop
            // 
            lblMaLop.AutoSize = true;
            lblMaLop.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            lblMaLop.ForeColor = Color.FromArgb(37, 99, 235);
            lblMaLop.Location = new Point(25, 90);
            lblMaLop.Name = "lblMaLop";
            lblMaLop.Size = new Size(0, 25);
            lblMaLop.TabIndex = 5;
            // 
            // lblTenLop
            // 
            lblTenLop.AutoSize = true;
            lblTenLop.Font = new Font("Segoe UI", 10.5F);
            lblTenLop.ForeColor = Color.FromArgb(15, 23, 42);
            lblTenLop.Location = new Point(300, 90);
            lblTenLop.Name = "lblTenLop";
            lblTenLop.Size = new Size(0, 25);
            lblTenLop.TabIndex = 6;
            // 
            // lblKhoaLop
            // 
            lblKhoaLop.AutoSize = true;
            lblKhoaLop.Font = new Font("Segoe UI", 10.5F);
            lblKhoaLop.ForeColor = Color.FromArgb(15, 23, 42);
            lblKhoaLop.Location = new Point(600, 90);
            lblKhoaLop.Name = "lblKhoaLop";
            lblKhoaLop.Size = new Size(0, 25);
            lblKhoaLop.TabIndex = 7;
            // 
            // lblGiaoVien
            // 
            lblGiaoVien.AutoSize = true;
            lblGiaoVien.Font = new Font("Segoe UI", 10.5F);
            lblGiaoVien.ForeColor = Color.FromArgb(15, 23, 42);
            lblGiaoVien.Location = new Point(850, 90);
            lblGiaoVien.Name = "lblGiaoVien";
            lblGiaoVien.Size = new Size(0, 25);
            lblGiaoVien.TabIndex = 8;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            label3.ForeColor = Color.White;
            label3.Location = new Point(518, 66);
            label3.Name = "label3";
            label3.Size = new Size(102, 20);
            label3.TabIndex = 9;
            label3.Text = "Lớp : UD28.13";
            // 
            // ThongTinSinhVien
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(1180, 720);
            Controls.Add(pnlScroll);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 9.5F);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MinimumSize = new Size(1000, 650);
            Name = "ThongTinSinhVien";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Thông tin sinh viên";
            Load += ThongTinSinhVien_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlScroll.ResumeLayout(false);
            pnlThongTin.ResumeLayout(false);
            pnlThongTin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picAnhSinhVien).EndInit();
            pnlKetQua.ResumeLayout(false);
            pnlKetQua.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKetQua).EndInit();
            pnlThongKe.ResumeLayout(false);
            pnlThongKe.PerformLayout();
            pnlLop.ResumeLayout(false);
            pnlLop.PerformLayout();
            ResumeLayout(false);
        }

        private Label label2;
        private Label label1;
        private Label label3;
    }
}