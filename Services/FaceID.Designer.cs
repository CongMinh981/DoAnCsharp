namespace QuanLySinhVienCS
{
    partial class FaceID
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FaceID));
            lblTieuDe = new Label();
            picCamera = new PictureBox();
            lblTrangThaiTieuDe = new Label();
            lblTrangThai = new Label();
            lblDiem = new Label();
            btnHuy = new Button();
            ((System.ComponentModel.ISupportInitialize)picCamera).BeginInit();
            SuspendLayout();
            // 
            // lblTieuDe
            // 
            lblTieuDe.AutoSize = true;
            lblTieuDe.BackColor = Color.Honeydew;
            lblTieuDe.Font = new Font("Microsoft Sans Serif", 18F, FontStyle.Bold);
            lblTieuDe.Location = new Point(250, 25);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(309, 36);
            lblTieuDe.TabIndex = 5;
            lblTieuDe.Text = "XÁC THỰC FACE ID";
            // 
            // picCamera
            // 
            picCamera.BorderStyle = BorderStyle.FixedSingle;
            picCamera.Location = new Point(100, 88);
            picCamera.Margin = new Padding(3, 4, 3, 4);
            picCamera.Name = "picCamera";
            picCamera.Size = new Size(600, 500);
            picCamera.SizeMode = PictureBoxSizeMode.Zoom;
            picCamera.TabIndex = 4;
            picCamera.TabStop = false;
            // 
            // lblTrangThaiTieuDe
            // 
            lblTrangThaiTieuDe.AutoSize = true;
            lblTrangThaiTieuDe.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold);
            lblTrangThaiTieuDe.Location = new Point(100, 612);
            lblTrangThaiTieuDe.Name = "lblTrangThaiTieuDe";
            lblTrangThaiTieuDe.Size = new Size(100, 20);
            lblTrangThaiTieuDe.TabIndex = 3;
            lblTrangThaiTieuDe.Text = "Trạng thái:";
            // 
            // lblTrangThai
            // 
            lblTrangThai.AutoSize = true;
            lblTrangThai.Font = new Font("Microsoft Sans Serif", 10F);
            lblTrangThai.Location = new Point(206, 612);
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Size = new Size(197, 20);
            lblTrangThai.TabIndex = 2;
            lblTrangThai.Text = "Đang khởi động camera...";
            // 
            // lblDiem
            // 
            lblDiem.AutoSize = true;
            lblDiem.Font = new Font("Microsoft Sans Serif", 11F, FontStyle.Bold);
            lblDiem.Location = new Point(100, 656);
            lblDiem.Name = "lblDiem";
            lblDiem.Size = new Size(222, 24);
            lblDiem.TabIndex = 1;
            lblDiem.Text = "Khuôn mặt: Đang tìm...";
            // 
            // btnHuy
            // 
            btnHuy.BackgroundImage = (Image)resources.GetObject("btnHuy.BackgroundImage");
            btnHuy.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold);
            btnHuy.Location = new Point(590, 644);
            btnHuy.Margin = new Padding(3, 4, 3, 4);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(110, 56);
            btnHuy.TabIndex = 0;
            btnHuy.Text = "HỦY";
            btnHuy.UseVisualStyleBackColor = true;
            btnHuy.Click += btnHuy_Click;
            // 
            // FaceID
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Honeydew;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 738);
            Controls.Add(btnHuy);
            Controls.Add(lblDiem);
            Controls.Add(lblTrangThai);
            Controls.Add(lblTrangThaiTieuDe);
            Controls.Add(picCamera);
            Controls.Add(lblTieuDe);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "FaceID";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Face ID - Quản lý sinh viên";
            FormClosing += FaceID_FormClosing;
            Load += FaceID_Load;
            ((System.ComponentModel.ISupportInitialize)picCamera).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.PictureBox picCamera;
        private System.Windows.Forms.Label lblTrangThaiTieuDe;
        private System.Windows.Forms.Label lblTrangThai;
        private System.Windows.Forms.Label lblDiem;
        private System.Windows.Forms.Button btnHuy;
    }
}