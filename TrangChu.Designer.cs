namespace QuanLySinhVienCS
{
    partial class TrangChu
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

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TrangChu));
            pnlSidebar = new Panel();
            btnDangXuat = new Button();
            btnQuanLyLop = new Button();
            btnQuanLyDiem = new Button();
            btnQuanLySinhVien = new Button();
            lblMenuTitle = new Label();
            pnlHeader = new Panel();
            lblCapNhat = new Label();
            btnLamMoi = new Button();
            btnMenu = new Button();
            lblTieuDe = new Label();
            lblPhuDe = new Label();
            pnlContent = new Panel();
            pnlBangLop = new Panel();
            dgvThongKeLop = new DataGridView();
            lblBangLopTitle = new Label();
            pnlTongQuan = new Panel();
            lblDiemTrungBinh = new Label();
            lblTyLeDat = new Label();
            lblSoHocLai = new Label();
            lblSoThiLai = new Label();
            lblSoDat = new Label();
            lblDiemTrungBinhTitle = new Label();
            lblTyLeDatTitle = new Label();
            lblHocLaiTitle = new Label();
            lblThiLaiTitle = new Label();
            lblDatTitle = new Label();
            lblTongQuanTitle = new Label();
            pnlChartSinhVien = new Panel();
            chartSinhVienLop = new System.Windows.Forms.DataVisualization.Charting.Chart();
            lblChartSinhVienTitle = new Label();
            pnlChartTrangThai = new Panel();
            chartTrangThai = new System.Windows.Forms.DataVisualization.Charting.Chart();
            lblChartTrangThaiTitle = new Label();
            cardKetQua = new Panel();
            lblIconKetQua = new Label();
            lblSoKetQua = new Label();
            lblTitleKetQua = new Label();
            cardMonHoc = new Panel();
            lblIconMonHoc = new Label();
            lblSoMonHoc = new Label();
            lblTitleMonHoc = new Label();
            cardLop = new Panel();
            lblIconLop = new Label();
            lblSoLop = new Label();
            lblTitleLop = new Label();
            cardSinhVien = new Panel();
            lblIconSinhVien = new Label();
            lblSoSinhVien = new Label();
            lblTitleSinhVien = new Label();
            sidebarTimer = new System.Windows.Forms.Timer(components);
            label1 = new Label();
            label2 = new Label();
            pnlSidebar.SuspendLayout();
            pnlHeader.SuspendLayout();
            pnlContent.SuspendLayout();
            pnlBangLop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvThongKeLop).BeginInit();
            pnlTongQuan.SuspendLayout();
            pnlChartSinhVien.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartSinhVienLop).BeginInit();
            pnlChartTrangThai.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartTrangThai).BeginInit();
            cardKetQua.SuspendLayout();
            cardMonHoc.SuspendLayout();
            cardLop.SuspendLayout();
            cardSinhVien.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.FromArgb(20, 32, 52);
            pnlSidebar.Controls.Add(btnDangXuat);
            pnlSidebar.Controls.Add(btnQuanLyLop);
            pnlSidebar.Controls.Add(btnQuanLyDiem);
            pnlSidebar.Controls.Add(btnQuanLySinhVien);
            pnlSidebar.Controls.Add(lblMenuTitle);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Margin = new Padding(3, 4, 3, 4);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(0, 957);
            pnlSidebar.TabIndex = 0;
            // 
            // btnDangXuat
            // 
            btnDangXuat.BackColor = Color.FromArgb(192, 57, 43);
            btnDangXuat.FlatAppearance.BorderSize = 0;
            btnDangXuat.FlatStyle = FlatStyle.Flat;
            btnDangXuat.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDangXuat.ForeColor = Color.White;
            btnDangXuat.Location = new Point(10, 812);
            btnDangXuat.Margin = new Padding(3, 4, 3, 4);
            btnDangXuat.Name = "btnDangXuat";
            btnDangXuat.Size = new Size(210, 56);
            btnDangXuat.TabIndex = 4;
            btnDangXuat.Text = "↪  Đăng xuất";
            btnDangXuat.TextAlign = ContentAlignment.MiddleLeft;
            btnDangXuat.UseVisualStyleBackColor = false;
            btnDangXuat.Click += btnDangXuat_Click;
            // 
            // btnQuanLyLop
            // 
            btnQuanLyLop.BackColor = Color.FromArgb(31, 47, 72);
            btnQuanLyLop.FlatAppearance.BorderSize = 0;
            btnQuanLyLop.FlatStyle = FlatStyle.Flat;
            btnQuanLyLop.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnQuanLyLop.ForeColor = Color.White;
            btnQuanLyLop.Location = new Point(10, 270);
            btnQuanLyLop.Margin = new Padding(3, 4, 3, 4);
            btnQuanLyLop.Name = "btnQuanLyLop";
            btnQuanLyLop.Size = new Size(210, 60);
            btnQuanLyLop.TabIndex = 3;
            btnQuanLyLop.Text = "🏫  Quản lý lớp";
            btnQuanLyLop.TextAlign = ContentAlignment.MiddleLeft;
            btnQuanLyLop.UseVisualStyleBackColor = false;
            btnQuanLyLop.Click += btnQuanLyLop_Click;
            // 
            // btnQuanLyDiem
            // 
            btnQuanLyDiem.BackColor = Color.FromArgb(31, 47, 72);
            btnQuanLyDiem.FlatAppearance.BorderSize = 0;
            btnQuanLyDiem.FlatStyle = FlatStyle.Flat;
            btnQuanLyDiem.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnQuanLyDiem.ForeColor = Color.White;
            btnQuanLyDiem.Location = new Point(10, 198);
            btnQuanLyDiem.Margin = new Padding(3, 4, 3, 4);
            btnQuanLyDiem.Name = "btnQuanLyDiem";
            btnQuanLyDiem.Size = new Size(210, 60);
            btnQuanLyDiem.TabIndex = 2;
            btnQuanLyDiem.Text = "📊  Quản lý điểm";
            btnQuanLyDiem.TextAlign = ContentAlignment.MiddleLeft;
            btnQuanLyDiem.UseVisualStyleBackColor = false;
            btnQuanLyDiem.Click += btnQuanLyDiem_Click;
            // 
            // btnQuanLySinhVien
            // 
            btnQuanLySinhVien.BackColor = Color.FromArgb(31, 47, 72);
            btnQuanLySinhVien.FlatAppearance.BorderSize = 0;
            btnQuanLySinhVien.FlatStyle = FlatStyle.Flat;
            btnQuanLySinhVien.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnQuanLySinhVien.ForeColor = Color.White;
            btnQuanLySinhVien.Location = new Point(10, 125);
            btnQuanLySinhVien.Margin = new Padding(3, 4, 3, 4);
            btnQuanLySinhVien.Name = "btnQuanLySinhVien";
            btnQuanLySinhVien.Size = new Size(210, 60);
            btnQuanLySinhVien.TabIndex = 1;
            btnQuanLySinhVien.Text = "👨‍🎓  Quản lý sinh viên";
            btnQuanLySinhVien.TextAlign = ContentAlignment.MiddleLeft;
            btnQuanLySinhVien.UseVisualStyleBackColor = false;
            btnQuanLySinhVien.Click += btnQuanLySinhVien_Click;
            // 
            // lblMenuTitle
            // 
            lblMenuTitle.AutoSize = true;
            lblMenuTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblMenuTitle.ForeColor = Color.White;
            lblMenuTitle.Location = new Point(24, 44);
            lblMenuTitle.Name = "lblMenuTitle";
            lblMenuTitle.Size = new Size(118, 32);
            lblMenuTitle.TabIndex = 0;
            lblMenuTitle.Text = "QUẢN LÝ";
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.Honeydew;
            pnlHeader.Controls.Add(label2);
            pnlHeader.Controls.Add(label1);
            pnlHeader.Controls.Add(lblCapNhat);
            pnlHeader.Controls.Add(btnLamMoi);
            pnlHeader.Controls.Add(btnMenu);
            pnlHeader.Controls.Add(lblTieuDe);
            pnlHeader.Controls.Add(lblPhuDe);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Margin = new Padding(3, 4, 3, 4);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1280, 144);
            pnlHeader.TabIndex = 1;
            // 
            // lblCapNhat
            // 
            lblCapNhat.AutoSize = true;
            lblCapNhat.Font = new Font("Segoe UI", 9F);
            lblCapNhat.ForeColor = Color.Gray;
            lblCapNhat.Location = new Point(915, 95);
            lblCapNhat.Name = "lblCapNhat";
            lblCapNhat.Size = new Size(162, 20);
            lblCapNhat.TabIndex = 4;
            lblCapNhat.Text = "Cập nhật lúc: đang tải...";
            // 
            // btnLamMoi
            // 
            btnLamMoi.BackColor = Color.FromArgb(52, 152, 219);
            btnLamMoi.FlatAppearance.BorderSize = 0;
            btnLamMoi.FlatStyle = FlatStyle.Flat;
            btnLamMoi.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLamMoi.ForeColor = Color.White;
            btnLamMoi.Location = new Point(1080, 31);
            btnLamMoi.Margin = new Padding(3, 4, 3, 4);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(140, 52);
            btnLamMoi.TabIndex = 3;
            btnLamMoi.Text = "↻  Làm mới";
            btnLamMoi.UseVisualStyleBackColor = false;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // btnMenu
            // 
            btnMenu.BackColor = Color.White;
            btnMenu.FlatAppearance.BorderSize = 0;
            btnMenu.FlatStyle = FlatStyle.Flat;
            btnMenu.Font = new Font("Segoe UI Symbol", 25F);
            btnMenu.ForeColor = Color.FromArgb(30, 45, 65);
            btnMenu.Location = new Point(18, 34);
            btnMenu.Margin = new Padding(3, 4, 3, 4);
            btnMenu.Name = "btnMenu";
            btnMenu.Size = new Size(60, 75);
            btnMenu.TabIndex = 0;
            btnMenu.Text = "☰";
            btnMenu.UseVisualStyleBackColor = false;
            btnMenu.Click += btnMenu_Click;
            // 
            // lblTieuDe
            // 
            lblTieuDe.AutoSize = true;
            lblTieuDe.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.FromArgb(25, 38, 58);
            lblTieuDe.Location = new Point(90, 31);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(406, 54);
            lblTieuDe.TabIndex = 1;
            lblTieuDe.Text = "Tổng quan hệ thống";
            // 
            // lblPhuDe
            // 
            lblPhuDe.AutoSize = true;
            lblPhuDe.Font = new Font("Segoe UI", 10F);
            lblPhuDe.ForeColor = Color.Gray;
            lblPhuDe.Location = new Point(94, 95);
            lblPhuDe.Name = "lblPhuDe";
            lblPhuDe.Size = new Size(215, 23);
            lblPhuDe.TabIndex = 2;
            lblPhuDe.Text = "Hệ thống quản lý sinh viên";
            // 
            // pnlContent
            // 
            pnlContent.AutoScroll = true;
            pnlContent.BackColor = Color.Honeydew;
            pnlContent.BackgroundImageLayout = ImageLayout.Stretch;
            pnlContent.Controls.Add(pnlBangLop);
            pnlContent.Controls.Add(pnlTongQuan);
            pnlContent.Controls.Add(pnlChartSinhVien);
            pnlContent.Controls.Add(pnlChartTrangThai);
            pnlContent.Controls.Add(cardKetQua);
            pnlContent.Controls.Add(cardMonHoc);
            pnlContent.Controls.Add(cardLop);
            pnlContent.Controls.Add(cardSinhVien);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(0, 144);
            pnlContent.Margin = new Padding(3, 4, 3, 4);
            pnlContent.Name = "pnlContent";
            pnlContent.Padding = new Padding(25, 31, 25, 31);
            pnlContent.Size = new Size(1280, 813);
            pnlContent.TabIndex = 2;
            // 
            // pnlBangLop
            // 
            pnlBangLop.BackColor = Color.White;
            pnlBangLop.Controls.Add(dgvThongKeLop);
            pnlBangLop.Controls.Add(lblBangLopTitle);
            pnlBangLop.Location = new Point(25, 775);
            pnlBangLop.Margin = new Padding(3, 4, 3, 4);
            pnlBangLop.Name = "pnlBangLop";
            pnlBangLop.Size = new Size(1160, 388);
            pnlBangLop.TabIndex = 7;
            // 
            // dgvThongKeLop
            // 
            dgvThongKeLop.AllowUserToAddRows = false;
            dgvThongKeLop.AllowUserToDeleteRows = false;
            dgvThongKeLop.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvThongKeLop.BackgroundColor = Color.White;
            dgvThongKeLop.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(31, 47, 72);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvThongKeLop.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvThongKeLop.ColumnHeadersHeight = 42;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(52, 152, 219);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvThongKeLop.DefaultCellStyle = dataGridViewCellStyle2;
            dgvThongKeLop.EnableHeadersVisualStyles = false;
            dgvThongKeLop.Location = new Point(15, 69);
            dgvThongKeLop.Margin = new Padding(3, 4, 3, 4);
            dgvThongKeLop.Name = "dgvThongKeLop";
            dgvThongKeLop.ReadOnly = true;
            dgvThongKeLop.RowHeadersVisible = false;
            dgvThongKeLop.RowHeadersWidth = 51;
            dgvThongKeLop.RowTemplate.Height = 35;
            dgvThongKeLop.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvThongKeLop.Size = new Size(1130, 294);
            dgvThongKeLop.TabIndex = 1;
            // 
            // lblBangLopTitle
            // 
            lblBangLopTitle.AutoSize = true;
            lblBangLopTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblBangLopTitle.Location = new Point(20, 19);
            lblBangLopTitle.Name = "lblBangLopTitle";
            lblBangLopTitle.Size = new Size(277, 28);
            lblBangLopTitle.TabIndex = 0;
            lblBangLopTitle.Text = "Thống kê sinh viên theo lớp";
            // 
            // pnlTongQuan
            // 
            pnlTongQuan.BackColor = Color.White;
            pnlTongQuan.Controls.Add(lblDiemTrungBinh);
            pnlTongQuan.Controls.Add(lblTyLeDat);
            pnlTongQuan.Controls.Add(lblSoHocLai);
            pnlTongQuan.Controls.Add(lblSoThiLai);
            pnlTongQuan.Controls.Add(lblSoDat);
            pnlTongQuan.Controls.Add(lblDiemTrungBinhTitle);
            pnlTongQuan.Controls.Add(lblTyLeDatTitle);
            pnlTongQuan.Controls.Add(lblHocLaiTitle);
            pnlTongQuan.Controls.Add(lblThiLaiTitle);
            pnlTongQuan.Controls.Add(lblDatTitle);
            pnlTongQuan.Controls.Add(lblTongQuanTitle);
            pnlTongQuan.Location = new Point(25, 581);
            pnlTongQuan.Margin = new Padding(3, 4, 3, 4);
            pnlTongQuan.Name = "pnlTongQuan";
            pnlTongQuan.Size = new Size(1160, 169);
            pnlTongQuan.TabIndex = 6;
            // 
            // lblDiemTrungBinh
            // 
            lblDiemTrungBinh.AutoSize = true;
            lblDiemTrungBinh.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            lblDiemTrungBinh.ForeColor = Color.FromArgb(155, 89, 182);
            lblDiemTrungBinh.Location = new Point(870, 90);
            lblDiemTrungBinh.Name = "lblDiemTrungBinh";
            lblDiemTrungBinh.Size = new Size(83, 45);
            lblDiemTrungBinh.TabIndex = 6;
            lblDiemTrungBinh.Text = "0.00";
            // 
            // lblTyLeDat
            // 
            lblTyLeDat.AutoSize = true;
            lblTyLeDat.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            lblTyLeDat.ForeColor = Color.FromArgb(52, 152, 219);
            lblTyLeDat.Location = new Point(650, 90);
            lblTyLeDat.Name = "lblTyLeDat";
            lblTyLeDat.Size = new Size(66, 45);
            lblTyLeDat.TabIndex = 5;
            lblTyLeDat.Text = "0%";
            // 
            // lblSoHocLai
            // 
            lblSoHocLai.AutoSize = true;
            lblSoHocLai.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            lblSoHocLai.ForeColor = Color.FromArgb(220, 53, 69);
            lblSoHocLai.Location = new Point(440, 90);
            lblSoHocLai.Name = "lblSoHocLai";
            lblSoHocLai.Size = new Size(38, 45);
            lblSoHocLai.TabIndex = 4;
            lblSoHocLai.Text = "0";
            // 
            // lblSoThiLai
            // 
            lblSoThiLai.AutoSize = true;
            lblSoThiLai.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            lblSoThiLai.ForeColor = Color.FromArgb(255, 193, 7);
            lblSoThiLai.Location = new Point(230, 90);
            lblSoThiLai.Name = "lblSoThiLai";
            lblSoThiLai.Size = new Size(38, 45);
            lblSoThiLai.TabIndex = 3;
            lblSoThiLai.Text = "0";
            // 
            // lblSoDat
            // 
            lblSoDat.AutoSize = true;
            lblSoDat.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            lblSoDat.ForeColor = Color.FromArgb(40, 167, 69);
            lblSoDat.Location = new Point(20, 90);
            lblSoDat.Name = "lblSoDat";
            lblSoDat.Size = new Size(38, 45);
            lblSoDat.TabIndex = 2;
            lblSoDat.Text = "0";
            // 
            // lblDiemTrungBinhTitle
            // 
            lblDiemTrungBinhTitle.AutoSize = true;
            lblDiemTrungBinhTitle.Font = new Font("Segoe UI", 9F);
            lblDiemTrungBinhTitle.ForeColor = Color.Gray;
            lblDiemTrungBinhTitle.Location = new Point(870, 62);
            lblDiemTrungBinhTitle.Name = "lblDiemTrungBinhTitle";
            lblDiemTrungBinhTitle.Size = new Size(136, 20);
            lblDiemTrungBinhTitle.TabIndex = 7;
            lblDiemTrungBinhTitle.Text = "ĐIỂM TRUNG BÌNH";
            // 
            // lblTyLeDatTitle
            // 
            lblTyLeDatTitle.AutoSize = true;
            lblTyLeDatTitle.Font = new Font("Segoe UI", 9F);
            lblTyLeDatTitle.ForeColor = Color.Gray;
            lblTyLeDatTitle.Location = new Point(650, 62);
            lblTyLeDatTitle.Name = "lblTyLeDatTitle";
            lblTyLeDatTitle.Size = new Size(77, 20);
            lblTyLeDatTitle.TabIndex = 8;
            lblTyLeDatTitle.Text = "TỶ LỆ ĐẠT";
            // 
            // lblHocLaiTitle
            // 
            lblHocLaiTitle.AutoSize = true;
            lblHocLaiTitle.Font = new Font("Segoe UI", 9F);
            lblHocLaiTitle.ForeColor = Color.Gray;
            lblHocLaiTitle.Location = new Point(440, 62);
            lblHocLaiTitle.Name = "lblHocLaiTitle";
            lblHocLaiTitle.Size = new Size(65, 20);
            lblHocLaiTitle.TabIndex = 9;
            lblHocLaiTitle.Text = "HỌC LẠI";
            // 
            // lblThiLaiTitle
            // 
            lblThiLaiTitle.AutoSize = true;
            lblThiLaiTitle.Font = new Font("Segoe UI", 9F);
            lblThiLaiTitle.ForeColor = Color.Gray;
            lblThiLaiTitle.Location = new Point(230, 62);
            lblThiLaiTitle.Name = "lblThiLaiTitle";
            lblThiLaiTitle.Size = new Size(57, 20);
            lblThiLaiTitle.TabIndex = 10;
            lblThiLaiTitle.Text = "THI LẠI";
            // 
            // lblDatTitle
            // 
            lblDatTitle.AutoSize = true;
            lblDatTitle.Font = new Font("Segoe UI", 9F);
            lblDatTitle.ForeColor = Color.Gray;
            lblDatTitle.Location = new Point(20, 62);
            lblDatTitle.Name = "lblDatTitle";
            lblDatTitle.Size = new Size(38, 20);
            lblDatTitle.TabIndex = 11;
            lblDatTitle.Text = "ĐẠT";
            // 
            // lblTongQuanTitle
            // 
            lblTongQuanTitle.AutoSize = true;
            lblTongQuanTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTongQuanTitle.Location = new Point(20, 18);
            lblTongQuanTitle.Name = "lblTongQuanTitle";
            lblTongQuanTitle.Size = new Size(162, 28);
            lblTongQuanTitle.TabIndex = 0;
            lblTongQuanTitle.Text = "Tóm tắt học tập";
            // 
            // pnlChartSinhVien
            // 
            pnlChartSinhVien.BackColor = Color.White;
            pnlChartSinhVien.Controls.Add(chartSinhVienLop);
            pnlChartSinhVien.Controls.Add(lblChartSinhVienTitle);
            pnlChartSinhVien.Location = new Point(610, 212);
            pnlChartSinhVien.Margin = new Padding(3, 4, 3, 4);
            pnlChartSinhVien.Name = "pnlChartSinhVien";
            pnlChartSinhVien.Size = new Size(575, 350);
            pnlChartSinhVien.TabIndex = 5;
            // 
            // chartSinhVienLop
            // 
            chartArea1.Name = "Main";
            chartSinhVienLop.ChartAreas.Add(chartArea1);
            legend1.Enabled = false;
            legend1.Name = "Legend1";
            chartSinhVienLop.Legends.Add(legend1);
            chartSinhVienLop.Location = new Point(15, 65);
            chartSinhVienLop.Margin = new Padding(3, 4, 3, 4);
            chartSinhVienLop.Name = "chartSinhVienLop";
            chartSinhVienLop.Size = new Size(545, 269);
            chartSinhVienLop.TabIndex = 1;
            // 
            // lblChartSinhVienTitle
            // 
            lblChartSinhVienTitle.AutoSize = true;
            lblChartSinhVienTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblChartSinhVienTitle.ForeColor = Color.FromArgb(35, 45, 60);
            lblChartSinhVienTitle.Location = new Point(20, 19);
            lblChartSinhVienTitle.Name = "lblChartSinhVienTitle";
            lblChartSinhVienTitle.Size = new Size(199, 30);
            lblChartSinhVienTitle.TabIndex = 0;
            lblChartSinhVienTitle.Text = "Sinh viên theo lớp";
            // 
            // pnlChartTrangThai
            // 
            pnlChartTrangThai.BackColor = Color.White;
            pnlChartTrangThai.Controls.Add(chartTrangThai);
            pnlChartTrangThai.Controls.Add(lblChartTrangThaiTitle);
            pnlChartTrangThai.Location = new Point(25, 212);
            pnlChartTrangThai.Margin = new Padding(3, 4, 3, 4);
            pnlChartTrangThai.Name = "pnlChartTrangThai";
            pnlChartTrangThai.Size = new Size(565, 350);
            pnlChartTrangThai.TabIndex = 4;
            // 
            // chartTrangThai
            // 
            chartArea2.Name = "Main";
            chartTrangThai.ChartAreas.Add(chartArea2);
            legend2.Enabled = false;
            legend2.Name = "Legend1";
            chartTrangThai.Legends.Add(legend2);
            chartTrangThai.Location = new Point(15, 65);
            chartTrangThai.Margin = new Padding(3, 4, 3, 4);
            chartTrangThai.Name = "chartTrangThai";
            chartTrangThai.Size = new Size(535, 269);
            chartTrangThai.TabIndex = 1;
            // 
            // lblChartTrangThaiTitle
            // 
            lblChartTrangThaiTitle.AutoSize = true;
            lblChartTrangThaiTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblChartTrangThaiTitle.ForeColor = Color.FromArgb(35, 45, 60);
            lblChartTrangThaiTitle.Location = new Point(20, 19);
            lblChartTrangThaiTitle.Name = "lblChartTrangThaiTitle";
            lblChartTrangThaiTitle.Size = new Size(177, 30);
            lblChartTrangThaiTitle.TabIndex = 0;
            lblChartTrangThaiTitle.Text = "Kết quả học tập";
            // 
            // cardKetQua
            // 
            cardKetQua.BackColor = Color.White;
            cardKetQua.Controls.Add(lblIconKetQua);
            cardKetQua.Controls.Add(lblSoKetQua);
            cardKetQua.Controls.Add(lblTitleKetQua);
            cardKetQua.Location = new Point(910, 31);
            cardKetQua.Margin = new Padding(3, 4, 3, 4);
            cardKetQua.Name = "cardKetQua";
            cardKetQua.Size = new Size(275, 156);
            cardKetQua.TabIndex = 3;
            // 
            // lblIconKetQua
            // 
            lblIconKetQua.AutoSize = true;
            lblIconKetQua.Font = new Font("Segoe UI Emoji", 27F);
            lblIconKetQua.Location = new Point(205, 52);
            lblIconKetQua.Name = "lblIconKetQua";
            lblIconKetQua.Size = new Size(87, 60);
            lblIconKetQua.TabIndex = 2;
            lblIconKetQua.Text = "📈";
            // 
            // lblSoKetQua
            // 
            lblSoKetQua.AutoSize = true;
            lblSoKetQua.Font = new Font("Segoe UI", 27F, FontStyle.Bold);
            lblSoKetQua.ForeColor = Color.FromArgb(230, 126, 34);
            lblSoKetQua.Location = new Point(18, 60);
            lblSoKetQua.Name = "lblSoKetQua";
            lblSoKetQua.Size = new Size(53, 61);
            lblSoKetQua.TabIndex = 1;
            lblSoKetQua.Text = "0";
            // 
            // lblTitleKetQua
            // 
            lblTitleKetQua.AutoSize = true;
            lblTitleKetQua.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTitleKetQua.ForeColor = Color.Gray;
            lblTitleKetQua.Location = new Point(20, 22);
            lblTitleKetQua.Name = "lblTitleKetQua";
            lblTitleKetQua.Size = new Size(161, 23);
            lblTitleKetQua.TabIndex = 0;
            lblTitleKetQua.Text = "KẾT QUẢ HỌC TẬP";
            // 
            // cardMonHoc
            // 
            cardMonHoc.BackColor = Color.White;
            cardMonHoc.Controls.Add(lblIconMonHoc);
            cardMonHoc.Controls.Add(lblSoMonHoc);
            cardMonHoc.Controls.Add(lblTitleMonHoc);
            cardMonHoc.Location = new Point(615, 31);
            cardMonHoc.Margin = new Padding(3, 4, 3, 4);
            cardMonHoc.Name = "cardMonHoc";
            cardMonHoc.Size = new Size(275, 156);
            cardMonHoc.TabIndex = 2;
            // 
            // lblIconMonHoc
            // 
            lblIconMonHoc.AutoSize = true;
            lblIconMonHoc.Font = new Font("Segoe UI Emoji", 27F);
            lblIconMonHoc.Location = new Point(205, 52);
            lblIconMonHoc.Name = "lblIconMonHoc";
            lblIconMonHoc.Size = new Size(87, 60);
            lblIconMonHoc.TabIndex = 2;
            lblIconMonHoc.Text = "📚";
            // 
            // lblSoMonHoc
            // 
            lblSoMonHoc.AutoSize = true;
            lblSoMonHoc.Font = new Font("Segoe UI", 27F, FontStyle.Bold);
            lblSoMonHoc.ForeColor = Color.FromArgb(155, 89, 182);
            lblSoMonHoc.Location = new Point(18, 60);
            lblSoMonHoc.Name = "lblSoMonHoc";
            lblSoMonHoc.Size = new Size(53, 61);
            lblSoMonHoc.TabIndex = 1;
            lblSoMonHoc.Text = "0";
            // 
            // lblTitleMonHoc
            // 
            lblTitleMonHoc.AutoSize = true;
            lblTitleMonHoc.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTitleMonHoc.ForeColor = Color.Gray;
            lblTitleMonHoc.Location = new Point(20, 22);
            lblTitleMonHoc.Name = "lblTitleMonHoc";
            lblTitleMonHoc.Size = new Size(94, 23);
            lblTitleMonHoc.TabIndex = 0;
            lblTitleMonHoc.Text = "MÔN HỌC";
            // 
            // cardLop
            // 
            cardLop.BackColor = Color.White;
            cardLop.Controls.Add(lblIconLop);
            cardLop.Controls.Add(lblSoLop);
            cardLop.Controls.Add(lblTitleLop);
            cardLop.Location = new Point(320, 31);
            cardLop.Margin = new Padding(3, 4, 3, 4);
            cardLop.Name = "cardLop";
            cardLop.Size = new Size(275, 156);
            cardLop.TabIndex = 1;
            // 
            // lblIconLop
            // 
            lblIconLop.AutoSize = true;
            lblIconLop.Font = new Font("Segoe UI Emoji", 27F);
            lblIconLop.Location = new Point(205, 52);
            lblIconLop.Name = "lblIconLop";
            lblIconLop.Size = new Size(87, 60);
            lblIconLop.TabIndex = 2;
            lblIconLop.Text = "🏫";
            // 
            // lblSoLop
            // 
            lblSoLop.AutoSize = true;
            lblSoLop.Font = new Font("Segoe UI", 27F, FontStyle.Bold);
            lblSoLop.ForeColor = Color.FromArgb(40, 167, 69);
            lblSoLop.Location = new Point(18, 60);
            lblSoLop.Name = "lblSoLop";
            lblSoLop.Size = new Size(53, 61);
            lblSoLop.TabIndex = 1;
            lblSoLop.Text = "0";
            // 
            // lblTitleLop
            // 
            lblTitleLop.AutoSize = true;
            lblTitleLop.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTitleLop.ForeColor = Color.Gray;
            lblTitleLop.Location = new Point(20, 22);
            lblTitleLop.Name = "lblTitleLop";
            lblTitleLop.Size = new Size(123, 23);
            lblTitleLop.TabIndex = 0;
            lblTitleLop.Text = "TỔNG SỐ LỚP";
            // 
            // cardSinhVien
            // 
            cardSinhVien.BackColor = Color.White;
            cardSinhVien.Controls.Add(lblIconSinhVien);
            cardSinhVien.Controls.Add(lblSoSinhVien);
            cardSinhVien.Controls.Add(lblTitleSinhVien);
            cardSinhVien.Location = new Point(25, 31);
            cardSinhVien.Margin = new Padding(3, 4, 3, 4);
            cardSinhVien.Name = "cardSinhVien";
            cardSinhVien.Size = new Size(275, 156);
            cardSinhVien.TabIndex = 0;
            // 
            // lblIconSinhVien
            // 
            lblIconSinhVien.AutoSize = true;
            lblIconSinhVien.Font = new Font("Segoe UI Emoji", 27F);
            lblIconSinhVien.Location = new Point(205, 52);
            lblIconSinhVien.Name = "lblIconSinhVien";
            lblIconSinhVien.Size = new Size(87, 60);
            lblIconSinhVien.TabIndex = 2;
            lblIconSinhVien.Text = "👨‍🎓";
            // 
            // lblSoSinhVien
            // 
            lblSoSinhVien.AutoSize = true;
            lblSoSinhVien.Font = new Font("Segoe UI", 27F, FontStyle.Bold);
            lblSoSinhVien.ForeColor = Color.FromArgb(52, 152, 219);
            lblSoSinhVien.Location = new Point(18, 60);
            lblSoSinhVien.Name = "lblSoSinhVien";
            lblSoSinhVien.Size = new Size(53, 61);
            lblSoSinhVien.TabIndex = 1;
            lblSoSinhVien.Text = "0";
            // 
            // lblTitleSinhVien
            // 
            lblTitleSinhVien.AutoSize = true;
            lblTitleSinhVien.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTitleSinhVien.ForeColor = Color.Gray;
            lblTitleSinhVien.Location = new Point(20, 22);
            lblTitleSinhVien.Name = "lblTitleSinhVien";
            lblTitleSinhVien.Size = new Size(147, 23);
            lblTitleSinhVien.TabIndex = 0;
            lblTitleSinhVien.Text = "TỔNG SINH VIÊN";
            // 
            // sidebarTimer
            // 
            sidebarTimer.Tick += sidebarTimer_Tick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F);
            label1.ForeColor = Color.Gray;
            label1.Location = new Point(526, 34);
            label1.Name = "label1";
            label1.Size = new Size(215, 23);
            label1.TabIndex = 5;
            label1.Text = "Giảng Viên Hướng Dẫn :Hoàng Sơn Hải";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F);
            label2.ForeColor = Color.Gray;
            label2.Location = new Point(525, 92);
            label2.Name = "label2";
            label2.Size = new Size(215, 23);
            label2.TabIndex = 6;
            label2.Text = "Sinh Viên Thực Hiện : Lê Công Minh";
            // 
            // TrangChu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            BackColor = Color.FromArgb(244, 246, 249);
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(1280, 957);
            Controls.Add(pnlContent);
            Controls.Add(pnlHeader);
            Controls.Add(pnlSidebar);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(1100, 801);
            Name = "TrangChu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Trang chủ - Quản lý sinh viên";
            Load += TrangChu_Load;
            pnlSidebar.ResumeLayout(false);
            pnlSidebar.PerformLayout();
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlContent.ResumeLayout(false);
            pnlBangLop.ResumeLayout(false);
            pnlBangLop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvThongKeLop).EndInit();
            pnlTongQuan.ResumeLayout(false);
            pnlTongQuan.PerformLayout();
            pnlChartSinhVien.ResumeLayout(false);
            pnlChartSinhVien.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)chartSinhVienLop).EndInit();
            pnlChartTrangThai.ResumeLayout(false);
            pnlChartTrangThai.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)chartTrangThai).EndInit();
            cardKetQua.ResumeLayout(false);
            cardKetQua.PerformLayout();
            cardMonHoc.ResumeLayout(false);
            cardMonHoc.PerformLayout();
            cardLop.ResumeLayout(false);
            cardLop.PerformLayout();
            cardSinhVien.ResumeLayout(false);
            cardSinhVien.PerformLayout();
            ResumeLayout(false);

        }

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Label lblMenuTitle;
        private System.Windows.Forms.Button btnQuanLySinhVien;
        private System.Windows.Forms.Button btnQuanLyDiem;
        private System.Windows.Forms.Button btnQuanLyLop;
        private System.Windows.Forms.Button btnDangXuat;

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Button btnMenu;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblPhuDe;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.Label lblCapNhat;

        private System.Windows.Forms.Panel pnlContent;

        private System.Windows.Forms.Panel cardSinhVien;
        private System.Windows.Forms.Label lblTitleSinhVien;
        private System.Windows.Forms.Label lblSoSinhVien;
        private System.Windows.Forms.Label lblIconSinhVien;

        private System.Windows.Forms.Panel cardLop;
        private System.Windows.Forms.Label lblTitleLop;
        private System.Windows.Forms.Label lblSoLop;
        private System.Windows.Forms.Label lblIconLop;

        private System.Windows.Forms.Panel cardMonHoc;
        private System.Windows.Forms.Label lblTitleMonHoc;
        private System.Windows.Forms.Label lblSoMonHoc;
        private System.Windows.Forms.Label lblIconMonHoc;

        private System.Windows.Forms.Panel cardKetQua;
        private System.Windows.Forms.Label lblTitleKetQua;
        private System.Windows.Forms.Label lblSoKetQua;
        private System.Windows.Forms.Label lblIconKetQua;

        private System.Windows.Forms.Panel pnlChartTrangThai;
        private System.Windows.Forms.Label lblChartTrangThaiTitle;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartTrangThai;

        private System.Windows.Forms.Panel pnlChartSinhVien;
        private System.Windows.Forms.Label lblChartSinhVienTitle;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartSinhVienLop;

        private System.Windows.Forms.Panel pnlTongQuan;
        private System.Windows.Forms.Label lblTongQuanTitle;
        private System.Windows.Forms.Label lblDatTitle;
        private System.Windows.Forms.Label lblThiLaiTitle;
        private System.Windows.Forms.Label lblHocLaiTitle;
        private System.Windows.Forms.Label lblTyLeDatTitle;
        private System.Windows.Forms.Label lblDiemTrungBinhTitle;

        private System.Windows.Forms.Label lblSoDat;
        private System.Windows.Forms.Label lblSoThiLai;
        private System.Windows.Forms.Label lblSoHocLai;
        private System.Windows.Forms.Label lblTyLeDat;
        private System.Windows.Forms.Label lblDiemTrungBinh;

        private System.Windows.Forms.Panel pnlBangLop;
        private System.Windows.Forms.Label lblBangLopTitle;
        private System.Windows.Forms.DataGridView dgvThongKeLop;

        private System.Windows.Forms.Timer sidebarTimer;
        private Label label2;
        private Label label1;
    }
}