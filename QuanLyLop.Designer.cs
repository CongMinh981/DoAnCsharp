namespace QuanLySinhVienCS
{
    partial class QuanLyLop
    {
        private System.ComponentModel.IContainer components = null;

        public System.Windows.Forms.Panel pnlHeader;

        public System.Windows.Forms.Panel pnlTraCuu;
        public System.Windows.Forms.Label lblChonLop;
        public System.Windows.Forms.ComboBox cboLop;
        public System.Windows.Forms.Button btnTraCuu;
        public System.Windows.Forms.Button btnLamMoi;
        public System.Windows.Forms.Button btnDong;

        public System.Windows.Forms.Panel pnlThongTin;
        public System.Windows.Forms.Panel pnlCardLop;
        public System.Windows.Forms.Panel pnlCardKhoa;
        public System.Windows.Forms.Panel pnlCardSinhVien;

        public System.Windows.Forms.Label lblIconLop;
        public System.Windows.Forms.Label lblIconKhoa;
        public System.Windows.Forms.Label lblIconSinhVien;

        public System.Windows.Forms.Label lblTenLop;
        public System.Windows.Forms.Label lblKhoa;
        public System.Windows.Forms.Label lblSoSinhVien;

        public System.Windows.Forms.Label lblDanhSach;
        public System.Windows.Forms.DataGridView dgvSinhVien;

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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(QuanLyLop));
            pnlHeader = new Panel();
            lblMoTa = new Label();
            lblTieuDe = new Label();
            pnlTraCuu = new Panel();
            btnDong = new Button();
            btnLamMoi = new Button();
            btnTraCuu = new Button();
            cboLop = new ComboBox();
            lblChonLop = new Label();
            pnlThongTin = new Panel();
            pnlCardSinhVien = new Panel();
            lblSoSinhVien = new Label();
            lblIconSinhVien = new Label();
            pnlCardKhoa = new Panel();
            lblKhoa = new Label();
            lblIconKhoa = new Label();
            pnlCardLop = new Panel();
            lblTenLop = new Label();
            lblIconLop = new Label();
            lblDanhSach = new Label();
            dgvSinhVien = new DataGridView();
            pnlHeader.SuspendLayout();
            pnlTraCuu.SuspendLayout();
            pnlThongTin.SuspendLayout();
            pnlCardSinhVien.SuspendLayout();
            pnlCardKhoa.SuspendLayout();
            pnlCardLop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).BeginInit();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(30, 41, 59);
            pnlHeader.Controls.Add(lblMoTa);
            pnlHeader.Controls.Add(lblTieuDe);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1180, 105);
            pnlHeader.TabIndex = 0;
            // 
            // lblMoTa
            // 
            lblMoTa.AutoSize = true;
            lblMoTa.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblMoTa.ForeColor = SystemColors.Control;
            lblMoTa.Location = new Point(36, 68);
            lblMoTa.Name = "lblMoTa";
            lblMoTa.Size = new Size(275, 23);
            lblMoTa.TabIndex = 1;
            lblMoTa.Text = "Tra cứu lớp và danh sách sinh viên";
            // 
            // lblTieuDe
            // 
            lblTieuDe.AutoSize = true;
            lblTieuDe.Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold);
            lblTieuDe.ForeColor = SystemColors.Control;
            lblTieuDe.Location = new Point(32, 20);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(288, 50);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "Quản lý lớp học";
            // 
            // pnlTraCuu
            // 
            pnlTraCuu.Controls.Add(btnDong);
            pnlTraCuu.Controls.Add(btnLamMoi);
            pnlTraCuu.Controls.Add(btnTraCuu);
            pnlTraCuu.Controls.Add(cboLop);
            pnlTraCuu.Controls.Add(lblChonLop);
            pnlTraCuu.Location = new Point(28, 125);
            pnlTraCuu.Name = "pnlTraCuu";
            pnlTraCuu.Size = new Size(1124, 82);
            pnlTraCuu.TabIndex = 1;
            // 
            // btnDong
            // 
            btnDong.Location = new Point(708, 20);
            btnDong.Name = "btnDong";
            btnDong.Size = new Size(115, 38);
            btnDong.TabIndex = 4;
            btnDong.Text = "Đóng";
            btnDong.UseVisualStyleBackColor = true;
            btnDong.Click += btnDong_Click;
            // 
            // btnLamMoi
            // 
            btnLamMoi.Location = new Point(575, 20);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(115, 38);
            btnLamMoi.TabIndex = 3;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = true;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // btnTraCuu
            // 
            btnTraCuu.Location = new Point(442, 20);
            btnTraCuu.Name = "btnTraCuu";
            btnTraCuu.Size = new Size(115, 38);
            btnTraCuu.TabIndex = 2;
            btnTraCuu.Text = "Tra cứu";
            btnTraCuu.UseVisualStyleBackColor = true;
            btnTraCuu.Click += btnTraCuu_Click;
            // 
            // cboLop
            // 
            cboLop.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLop.FormattingEnabled = true;
            cboLop.Location = new Point(112, 25);
            cboLop.Name = "cboLop";
            cboLop.Size = new Size(310, 28);
            cboLop.TabIndex = 1;
            cboLop.SelectedIndexChanged += cboLop_SelectedIndexChanged;
            // 
            // lblChonLop
            // 
            lblChonLop.AutoSize = true;
            lblChonLop.Location = new Point(22, 30);
            lblChonLop.Name = "lblChonLop";
            lblChonLop.Size = new Size(72, 20);
            lblChonLop.TabIndex = 0;
            lblChonLop.Text = "Chọn lớp:";
            // 
            // pnlThongTin
            // 
            pnlThongTin.Controls.Add(pnlCardSinhVien);
            pnlThongTin.Controls.Add(pnlCardKhoa);
            pnlThongTin.Controls.Add(pnlCardLop);
            pnlThongTin.Location = new Point(28, 225);
            pnlThongTin.Name = "pnlThongTin";
            pnlThongTin.Size = new Size(1124, 95);
            pnlThongTin.TabIndex = 2;
            // 
            // pnlCardSinhVien
            // 
            pnlCardSinhVien.Controls.Add(lblSoSinhVien);
            pnlCardSinhVien.Controls.Add(lblIconSinhVien);
            pnlCardSinhVien.Location = new Point(770, 0);
            pnlCardSinhVien.Name = "pnlCardSinhVien";
            pnlCardSinhVien.Size = new Size(354, 95);
            pnlCardSinhVien.TabIndex = 2;
            // 
            // lblSoSinhVien
            // 
            lblSoSinhVien.Location = new Point(78, 25);
            lblSoSinhVien.Name = "lblSoSinhVien";
            lblSoSinhVien.Size = new Size(255, 45);
            lblSoSinhVien.TabIndex = 1;
            lblSoSinhVien.Text = "Số sinh viên:";
            lblSoSinhVien.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblIconSinhVien
            // 
            lblIconSinhVien.AutoSize = true;
            lblIconSinhVien.Location = new Point(22, 28);
            lblIconSinhVien.Name = "lblIconSinhVien";
            lblIconSinhVien.Size = new Size(18, 20);
            lblIconSinhVien.TabIndex = 0;
            lblIconSinhVien.Text = "●";
            // 
            // pnlCardKhoa
            // 
            pnlCardKhoa.Controls.Add(lblKhoa);
            pnlCardKhoa.Controls.Add(lblIconKhoa);
            pnlCardKhoa.Location = new Point(385, 0);
            pnlCardKhoa.Name = "pnlCardKhoa";
            pnlCardKhoa.Size = new Size(350, 95);
            pnlCardKhoa.TabIndex = 1;
            // 
            // lblKhoa
            // 
            lblKhoa.Location = new Point(78, 25);
            lblKhoa.Name = "lblKhoa";
            lblKhoa.Size = new Size(255, 45);
            lblKhoa.TabIndex = 1;
            lblKhoa.Text = "Khoa:";
            lblKhoa.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblIconKhoa
            // 
            lblIconKhoa.AutoSize = true;
            lblIconKhoa.Location = new Point(22, 28);
            lblIconKhoa.Name = "lblIconKhoa";
            lblIconKhoa.Size = new Size(22, 20);
            lblIconKhoa.TabIndex = 0;
            lblIconKhoa.Text = "◆";
            // 
            // pnlCardLop
            // 
            pnlCardLop.Controls.Add(lblTenLop);
            pnlCardLop.Controls.Add(lblIconLop);
            pnlCardLop.Location = new Point(0, 0);
            pnlCardLop.Name = "pnlCardLop";
            pnlCardLop.Size = new Size(350, 95);
            pnlCardLop.TabIndex = 0;
            // 
            // lblTenLop
            // 
            lblTenLop.Location = new Point(78, 25);
            lblTenLop.Name = "lblTenLop";
            lblTenLop.Size = new Size(255, 45);
            lblTenLop.TabIndex = 1;
            lblTenLop.Text = "Tên lớp:";
            lblTenLop.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblIconLop
            // 
            lblIconLop.AutoSize = true;
            lblIconLop.Location = new Point(22, 28);
            lblIconLop.Name = "lblIconLop";
            lblIconLop.Size = new Size(22, 20);
            lblIconLop.TabIndex = 0;
            lblIconLop.Text = "▣";
            // 
            // lblDanhSach
            // 
            lblDanhSach.AutoSize = true;
            lblDanhSach.Location = new Point(28, 340);
            lblDanhSach.Name = "lblDanhSach";
            lblDanhSach.Size = new Size(204, 20);
            lblDanhSach.TabIndex = 3;
            lblDanhSach.Text = "Danh sách sinh viên trong lớp";
            // 
            // dgvSinhVien
            // 
            dgvSinhVien.ColumnHeadersHeight = 29;
            dgvSinhVien.Location = new Point(28, 375);
            dgvSinhVien.Name = "dgvSinhVien";
            dgvSinhVien.RowHeadersWidth = 51;
            dgvSinhVien.Size = new Size(1124, 305);
            dgvSinhVien.TabIndex = 4;
            // 
            // QuanLyLop
            // 
            ClientSize = new Size(1180, 720);
            Controls.Add(dgvSinhVien);
            Controls.Add(lblDanhSach);
            Controls.Add(pnlThongTin);
            Controls.Add(pnlTraCuu);
            Controls.Add(pnlHeader);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MinimumSize = new Size(1000, 650);
            Name = "QuanLyLop";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý lớp";
            Load += QuanLyLop_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlTraCuu.ResumeLayout(false);
            pnlTraCuu.PerformLayout();
            pnlThongTin.ResumeLayout(false);
            pnlCardSinhVien.ResumeLayout(false);
            pnlCardSinhVien.PerformLayout();
            pnlCardKhoa.ResumeLayout(false);
            pnlCardKhoa.PerformLayout();
            pnlCardLop.ResumeLayout(false);
            pnlCardLop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        public System.Windows.Forms.Label lblMoTa;
        public System.Windows.Forms.Label lblTieuDe;
    }
}