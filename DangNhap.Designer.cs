namespace QuanLySinhVienCS
{
    partial class DangNhap
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel pnlLeft;
        private System.Windows.Forms.Panel pnlRight;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Label lblLogoSub;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubTitle;
        private System.Windows.Forms.Label lblTenDangNhap;
        private System.Windows.Forms.Label lblMatKhau;
        private System.Windows.Forms.Label lblFooter;
        private System.Windows.Forms.Label lblIconUser;
        private System.Windows.Forms.Label lblIconLock;
        private System.Windows.Forms.TextBox txtTenDangNhap;
        private System.Windows.Forms.TextBox txtMatKhau;
        private System.Windows.Forms.Button btnDangNhap;
        private System.Windows.Forms.Button btnThoat;
        private System.Windows.Forms.Panel pnlUser;
        private System.Windows.Forms.Panel pnlPassword;
        private System.Windows.Forms.Panel pnlLine1;
        private System.Windows.Forms.Panel pnlLine2;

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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DangNhap));
            pnlLeft = new Panel();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            lblFooter = new Label();
            lblDescription = new Label();
            lblWelcome = new Label();
            lblLogoSub = new Label();
            lblLogo = new Label();
            pnlRight = new Panel();
            btnThoat = new Button();
            btnDangNhap = new Button();
            pnlPassword = new Panel();
            txtMatKhau = new TextBox();
            lblIconLock = new Label();
            pnlLine2 = new Panel();
            pnlUser = new Panel();
            txtTenDangNhap = new TextBox();
            lblIconUser = new Label();
            pnlLine1 = new Panel();
            lblMatKhau = new Label();
            lblTenDangNhap = new Label();
            lblSubTitle = new Label();
            lblTitle = new Label();
            pnlLeft.SuspendLayout();
            pnlRight.SuspendLayout();
            pnlPassword.SuspendLayout();
            pnlUser.SuspendLayout();
            SuspendLayout();
            // 
            // pnlLeft
            // 
            pnlLeft.BackColor = Color.FromArgb(25, 39, 67);
            pnlLeft.Controls.Add(label3);
            pnlLeft.Controls.Add(label2);
            pnlLeft.Controls.Add(label1);
            pnlLeft.Controls.Add(lblFooter);
            pnlLeft.Controls.Add(lblDescription);
            pnlLeft.Controls.Add(lblWelcome);
            pnlLeft.Controls.Add(lblLogoSub);
            pnlLeft.Controls.Add(lblLogo);
            pnlLeft.Dock = DockStyle.Left;
            pnlLeft.Location = new Point(0, 0);
            pnlLeft.Margin = new Padding(3, 4, 3, 4);
            pnlLeft.Name = "pnlLeft";
            pnlLeft.Size = new Size(360, 700);
            pnlLeft.TabIndex = 0;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            label3.ForeColor = Color.White;
            label3.Location = new Point(12, 606);
            label3.Name = "label3";
            label3.Size = new Size(102, 20);
            label3.TabIndex = 7;
            label3.Text = "Lớp : UD28.13";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            label2.ForeColor = Color.White;
            label2.Location = new Point(3, 568);
            label2.Name = "label2";
            label2.Size = new Size(258, 20);
            label2.TabIndex = 6;
            label2.Text = "Sinh Viên Thực Hiện : Lê Công Minh ";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.Location = new Point(3, 509);
            label1.Name = "label1";
            label1.Size = new Size(282, 20);
            label1.TabIndex = 5;
            label1.Text = "Giảng Viên Hướng Dẫn : Hoàng Sơn Hải";
            // 
            // lblFooter
            // 
            lblFooter.AutoSize = true;
            lblFooter.Font = new Font("Segoe UI", 8.5F);
            lblFooter.ForeColor = Color.FromArgb(160, 174, 196);
            lblFooter.Location = new Point(42, 644);
            lblFooter.Name = "lblFooter";
            lblFooter.Size = new Size(239, 20);
            lblFooter.TabIndex = 4;
            lblFooter.Text = "Hệ Thống Quản Lý Sinh Viên   2026";
            // 
            // lblDescription
            // 
            lblDescription.Font = new Font("Segoe UI", 10.5F);
            lblDescription.ForeColor = Color.FromArgb(190, 201, 220);
            lblDescription.Location = new Point(36, 365);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(293, 112);
            lblDescription.TabIndex = 3;
            lblDescription.Text = "Quản lý sinh viên, lớp học và kết quả học tập trên một hệ thống tập trung, nhanh chóng và dễ sử dụng.";
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI Semibold", 16F, FontStyle.Bold);
            lblWelcome.ForeColor = Color.White;
            lblWelcome.Location = new Point(34, 294);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(247, 37);
            lblWelcome.TabIndex = 2;
            lblWelcome.Text = "Chào mừng trở lại!";
            // 
            // lblLogoSub
            // 
            lblLogoSub.AutoSize = true;
            lblLogoSub.Font = new Font("Segoe UI", 9.5F);
            lblLogoSub.ForeColor = Color.FromArgb(150, 185, 230);
            lblLogoSub.Location = new Point(39, 218);
            lblLogoSub.Name = "lblLogoSub";
            lblLogoSub.Size = new Size(0, 21);
            lblLogoSub.TabIndex = 1;
            // 
            // lblLogo
            // 
            lblLogo.AutoSize = true;
            lblLogo.Font = new Font("Segoe UI Semibold", 30F, FontStyle.Bold);
            lblLogo.ForeColor = Color.White;
            lblLogo.Location = new Point(32, 145);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(311, 67);
            lblLogo.TabIndex = 0;
            lblLogo.Text = "QUẢN LÝ SV";
            // 
            // pnlRight
            // 
            pnlRight.BackColor = Color.Honeydew;
            pnlRight.Controls.Add(btnThoat);
            pnlRight.Controls.Add(btnDangNhap);
            pnlRight.Controls.Add(pnlPassword);
            pnlRight.Controls.Add(pnlUser);
            pnlRight.Controls.Add(lblMatKhau);
            pnlRight.Controls.Add(lblTenDangNhap);
            pnlRight.Controls.Add(lblSubTitle);
            pnlRight.Controls.Add(lblTitle);
            pnlRight.Dock = DockStyle.Fill;
            pnlRight.Location = new Point(360, 0);
            pnlRight.Margin = new Padding(3, 4, 3, 4);
            pnlRight.Name = "pnlRight";
            pnlRight.Size = new Size(540, 700);
            pnlRight.TabIndex = 1;
            // 
            // btnThoat
            // 
            btnThoat.BackColor = Color.White;
            btnThoat.Cursor = Cursors.Hand;
            btnThoat.FlatAppearance.BorderColor = Color.FromArgb(220, 225, 232);
            btnThoat.FlatStyle = FlatStyle.Flat;
            btnThoat.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            btnThoat.ForeColor = Color.FromArgb(90, 100, 115);
            btnThoat.Location = new Point(88, 528);
            btnThoat.Margin = new Padding(3, 4, 3, 4);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(365, 60);
            btnThoat.TabIndex = 8;
            btnThoat.Text = "Thoát ứng dụng";
            btnThoat.UseVisualStyleBackColor = false;
            btnThoat.Click += btnThoat_Click;
            // 
            // btnDangNhap
            // 
            btnDangNhap.BackColor = Color.FromArgb(39, 120, 221);
            btnDangNhap.Cursor = Cursors.Hand;
            btnDangNhap.FlatAppearance.BorderSize = 0;
            btnDangNhap.FlatStyle = FlatStyle.Flat;
            btnDangNhap.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            btnDangNhap.ForeColor = Color.White;
            btnDangNhap.Location = new Point(88, 448);
            btnDangNhap.Margin = new Padding(3, 4, 3, 4);
            btnDangNhap.Name = "btnDangNhap";
            btnDangNhap.Size = new Size(365, 62);
            btnDangNhap.TabIndex = 7;
            btnDangNhap.Text = "Đăng nhập";
            btnDangNhap.UseVisualStyleBackColor = false;
            btnDangNhap.Click += btnDangNhap_Click;
            // 
            // pnlPassword
            // 
            pnlPassword.BackColor = Color.FromArgb(248, 250, 253);
            pnlPassword.Controls.Add(txtMatKhau);
            pnlPassword.Controls.Add(lblIconLock);
            pnlPassword.Controls.Add(pnlLine2);
            pnlPassword.Location = new Point(88, 359);
            pnlPassword.Margin = new Padding(3, 4, 3, 4);
            pnlPassword.Name = "pnlPassword";
            pnlPassword.Size = new Size(365, 64);
            pnlPassword.TabIndex = 6;
            // 
            // txtMatKhau
            // 
            txtMatKhau.BackColor = Color.FromArgb(248, 250, 253);
            txtMatKhau.BorderStyle = BorderStyle.None;
            txtMatKhau.Font = new Font("Segoe UI", 11F);
            txtMatKhau.ForeColor = Color.FromArgb(35, 45, 60);
            txtMatKhau.Location = new Point(49, 14);
            txtMatKhau.Margin = new Padding(3, 4, 3, 4);
            txtMatKhau.Name = "txtMatKhau";
            txtMatKhau.PasswordChar = '●';
            txtMatKhau.Size = new Size(300, 25);
            txtMatKhau.TabIndex = 1;
            txtMatKhau.KeyDown += txtMatKhau_KeyDown;
            // 
            // lblIconLock
            // 
            lblIconLock.AutoSize = true;
            lblIconLock.Font = new Font("Segoe UI Symbol", 15F);
            lblIconLock.ForeColor = Color.FromArgb(120, 130, 145);
            lblIconLock.Location = new Point(14, 11);
            lblIconLock.Name = "lblIconLock";
            lblIconLock.Size = new Size(37, 35);
            lblIconLock.TabIndex = 0;
            lblIconLock.Text = "●";
            // 
            // pnlLine2
            // 
            pnlLine2.BackColor = Color.FromArgb(220, 225, 232);
            pnlLine2.Location = new Point(49, 52);
            pnlLine2.Margin = new Padding(3, 4, 3, 4);
            pnlLine2.Name = "pnlLine2";
            pnlLine2.Size = new Size(300, 1);
            pnlLine2.TabIndex = 2;
            // 
            // pnlUser
            // 
            pnlUser.BackColor = Color.FromArgb(248, 250, 253);
            pnlUser.Controls.Add(txtTenDangNhap);
            pnlUser.Controls.Add(lblIconUser);
            pnlUser.Controls.Add(pnlLine1);
            pnlUser.Location = new Point(88, 262);
            pnlUser.Margin = new Padding(3, 4, 3, 4);
            pnlUser.Name = "pnlUser";
            pnlUser.Size = new Size(365, 64);
            pnlUser.TabIndex = 5;
            // 
            // txtTenDangNhap
            // 
            txtTenDangNhap.BackColor = Color.FromArgb(248, 250, 253);
            txtTenDangNhap.BorderStyle = BorderStyle.None;
            txtTenDangNhap.Font = new Font("Segoe UI", 11F);
            txtTenDangNhap.ForeColor = Color.FromArgb(35, 45, 60);
            txtTenDangNhap.Location = new Point(49, 14);
            txtTenDangNhap.Margin = new Padding(3, 4, 3, 4);
            txtTenDangNhap.Name = "txtTenDangNhap";
            txtTenDangNhap.Size = new Size(300, 25);
            txtTenDangNhap.TabIndex = 1;
            // 
            // lblIconUser
            // 
            lblIconUser.AutoSize = true;
            lblIconUser.Font = new Font("Segoe UI Symbol", 15F);
            lblIconUser.ForeColor = Color.FromArgb(120, 130, 145);
            lblIconUser.Location = new Point(14, 10);
            lblIconUser.Name = "lblIconUser";
            lblIconUser.Size = new Size(37, 35);
            lblIconUser.TabIndex = 0;
            lblIconUser.Text = "●";
            // 
            // pnlLine1
            // 
            pnlLine1.BackColor = Color.FromArgb(220, 225, 232);
            pnlLine1.Location = new Point(49, 52);
            pnlLine1.Margin = new Padding(3, 4, 3, 4);
            pnlLine1.Name = "pnlLine1";
            pnlLine1.Size = new Size(300, 1);
            pnlLine1.TabIndex = 2;
            // 
            // lblMatKhau
            // 
            lblMatKhau.AutoSize = true;
            lblMatKhau.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblMatKhau.ForeColor = Color.FromArgb(55, 65, 80);
            lblMatKhau.Location = new Point(88, 330);
            lblMatKhau.Name = "lblMatKhau";
            lblMatKhau.Size = new Size(77, 21);
            lblMatKhau.TabIndex = 4;
            lblMatKhau.Text = "Mật khẩu";
            // 
            // lblTenDangNhap
            // 
            lblTenDangNhap.AutoSize = true;
            lblTenDangNhap.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblTenDangNhap.ForeColor = Color.FromArgb(55, 65, 80);
            lblTenDangNhap.Location = new Point(88, 234);
            lblTenDangNhap.Name = "lblTenDangNhap";
            lblTenDangNhap.Size = new Size(116, 21);
            lblTenDangNhap.TabIndex = 3;
            lblTenDangNhap.Text = "Tên đăng nhập";
            // 
            // lblSubTitle
            // 
            lblSubTitle.AutoSize = true;
            lblSubTitle.Font = new Font("Segoe UI", 10F);
            lblSubTitle.ForeColor = Color.FromArgb(125, 135, 150);
            lblSubTitle.Location = new Point(84, 190);
            lblSubTitle.Name = "lblSubTitle";
            lblSubTitle.Size = new Size(289, 23);
            lblSubTitle.TabIndex = 2;
            lblSubTitle.Text = "Đăng nhập để tiếp tục vào hệ thống";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI Semibold", 25F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(30, 40, 55);
            lblTitle.Location = new Point(78, 106);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(235, 57);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Đăng nhập";
            // 
            // DangNhap
            // 
            AcceptButton = btnDangNhap;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(900, 700);
            Controls.Add(pnlRight);
            Controls.Add(pnlLeft);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "DangNhap";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Đăng nhập - Quản lý sinh viên";
            Load += DangNhap_Load;
            pnlLeft.ResumeLayout(false);
            pnlLeft.PerformLayout();
            pnlRight.ResumeLayout(false);
            pnlRight.PerformLayout();
            pnlPassword.ResumeLayout(false);
            pnlPassword.PerformLayout();
            pnlUser.ResumeLayout(false);
            pnlUser.PerformLayout();
            ResumeLayout(false);

        }

        private Label label2;
        private Label label1;
        private Label label3;
    }
}