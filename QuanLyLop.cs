using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLySinhVienCS
{
    public partial class QuanLyLop : Form
    {
        public QuanLyLop()
        {
            InitializeComponent();
            ApplyModernStyles(); 
        }

        private void ApplyModernStyles()
        {
            
            this.BackColor = Color.FromArgb(241, 245, 249);
            this.Font = new Font("Segoe UI", 9.5F);

            pnlHeader.BackColor = Color.White;
            pnlTraCuu.BackColor = Color.White;
            pnlThongTin.BackColor = Color.Transparent;
            pnlCardLop.BackColor = Color.White;
            pnlCardKhoa.BackColor = Color.White;
            pnlCardSinhVien.BackColor = Color.White;

            lblTieuDe.Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.FromArgb(15, 23, 42);

            lblMoTa.Font = new Font("Segoe UI", 10F);
            lblMoTa.ForeColor = Color.FromArgb(100, 116, 139);

            lblChonLop.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblChonLop.ForeColor = Color.FromArgb(51, 65, 85);

            cboLop.Font = new Font("Segoe UI", 10F);
            cboLop.ForeColor = Color.FromArgb(15, 23, 42);

            StyleButton(btnTraCuu, Color.FromArgb(37, 99, 235), Color.White);
            StyleButton(btnLamMoi, Color.FromArgb(16, 185, 129), Color.White);
            StyleButton(btnDong, Color.FromArgb(71, 85, 105), Color.White);

            lblIconLop.Font = new Font("Segoe UI Symbol", 20F);
            lblIconLop.ForeColor = Color.FromArgb(37, 99, 235);
            lblTenLop.Font = new Font("Segoe UI Semibold", 11.5F, FontStyle.Bold);
            lblTenLop.ForeColor = Color.FromArgb(15, 23, 42);

            lblIconKhoa.Font = new Font("Segoe UI Symbol", 20F);
            lblIconKhoa.ForeColor = Color.FromArgb(16, 185, 129);
            lblKhoa.Font = new Font("Segoe UI Semibold", 11.5F, FontStyle.Bold);
            lblKhoa.ForeColor = Color.FromArgb(15, 23, 42);

            lblIconSinhVien.Font = new Font("Segoe UI Symbol", 20F);
            lblIconSinhVien.ForeColor = Color.FromArgb(245, 158, 11);
            lblSoSinhVien.Font = new Font("Segoe UI Semibold", 11.5F, FontStyle.Bold);
            lblSoSinhVien.ForeColor = Color.FromArgb(15, 23, 42);

            lblDanhSach.Font = new Font("Segoe UI Semibold", 12.5F, FontStyle.Bold);
            lblDanhSach.ForeColor = Color.FromArgb(15, 23, 42);
        }

        private void StyleButton(Button btn, Color bgColor, Color fgColor)
        {
            btn.BackColor = bgColor;
            btn.ForeColor = fgColor;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Cursor = Cursors.Hand;
            btn.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        }

        private void QuanLyLop_Load(object sender, EventArgs e)
        {
            TaiDanhSachLop();
            dgvSinhVien.ClearSelection();
        }

        private void TaiDanhSachLop()
        {
            try
            {
                using (SqlConnection conn = KetNoiCSDL.TaoKetNoi())
                {
                    string sql = @"
                        SELECT DISTINCT Lop
                        FROM SinhVien
                        WHERE Lop IS NOT NULL
                        AND LTRIM(RTRIM(Lop)) <> ''
                        ORDER BY Lop";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        cboLop.DataSource = null;
                        cboLop.Items.Clear();

                        foreach (DataRow row in dt.Rows)
                        {
                            cboLop.Items.Add(row["Lop"].ToString());
                        }

                        if (cboLop.Items.Count > 0)
                            cboLop.SelectedIndex = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể tải danh sách lớp:\n\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void cboLop_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboLop.SelectedItem == null)
                return;

            string lop = cboLop.SelectedItem.ToString();

            if (string.IsNullOrWhiteSpace(lop))
                return;

            HienThiThongTinLop(lop);
            TaiDanhSachSinhVienTheoLop(lop);
        }

        private void btnTraCuu_Click(object sender, EventArgs e)
        {
            if (cboLop.SelectedItem == null)
            {
                MessageBox.Show(
                    "Vui lòng chọn lớp!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            string lop = cboLop.SelectedItem.ToString();

            HienThiThongTinLop(lop);
            TaiDanhSachSinhVienTheoLop(lop);
        }

        private void HienThiThongTinLop(string lop)
        {
            try
            {
                using (SqlConnection conn = KetNoiCSDL.TaoKetNoi())
                {
                    string sql = @"
                        SELECT
                            Lop,
                            MAX(Khoa) AS Khoa,
                            COUNT(*) AS SoSinhVien
                        FROM SinhVien
                        WHERE Lop = @Lop
                        GROUP BY Lop";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Lop", lop);

                        conn.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                lblTenLop.Text = "Tên lớp: " + reader["Lop"].ToString();
                                lblKhoa.Text = "Khoa: " + reader["Khoa"].ToString();
                                lblSoSinhVien.Text = "Số sinh viên: " + reader["SoSinhVien"].ToString();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể tải thông tin lớp:\n\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void TaiDanhSachSinhVienTheoLop(string lop)
        {
            try
            {
                using (SqlConnection conn = KetNoiCSDL.TaoKetNoi())
                {
                    string sql = @"
                        SELECT
                            MaSinhVien,
                            HoTen,
                            NgaySinh,
                            GioiTinh,
                            Lop,
                            Khoa,
                            SoDienThoai,
                            Email,
                            DiaChi
                        FROM SinhVien
                        WHERE Lop = @Lop
                        ORDER BY MaSinhVien";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Lop", lop);

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);

                            dgvSinhVien.DataSource = dt;
                            CauHinhDgvSinhVien();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể tải danh sách sinh viên:\n\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void CauHinhDgvSinhVien()
        {
            dgvSinhVien.EnableHeadersVisualStyles = false;

            dgvSinhVien.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 41, 59);
            dgvSinhVien.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvSinhVien.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 10F);
            dgvSinhVien.ColumnHeadersHeight = 40;

            dgvSinhVien.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            dgvSinhVien.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dgvSinhVien.DefaultCellStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);

            dgvSinhVien.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);

            dgvSinhVien.RowTemplate.Height = 34;
            dgvSinhVien.BorderStyle = BorderStyle.None;
            dgvSinhVien.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvSinhVien.GridColor = Color.FromArgb(226, 232, 240);
            dgvSinhVien.BackgroundColor = Color.White;
            dgvSinhVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSinhVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSinhVien.MultiSelect = false;
            dgvSinhVien.ReadOnly = true;
            dgvSinhVien.AllowUserToAddRows = false;
            dgvSinhVien.AllowUserToDeleteRows = false;
            dgvSinhVien.RowHeadersVisible = false;

            string[] headers =
            {
                "MaSinhVien", "HoTen", "NgaySinh", "GioiTinh", "Lop", "Khoa", "SoDienThoai", "Email", "DiaChi"
            };

            string[] titles =
            {
                "Mã sinh viên", "Họ tên", "Ngày sinh", "Giới tính", "Lớp", "Khoa", "Số điện thoại", "Email", "Địa chỉ"
            };

            for (int i = 0; i < headers.Length; i++)
            {
                if (dgvSinhVien.Columns.Contains(headers[i]))
                {
                    dgvSinhVien.Columns[headers[i]].HeaderText = titles[i];
                }
            }

            if (dgvSinhVien.Columns.Contains("NgaySinh"))
            {
                dgvSinhVien.Columns["NgaySinh"].DefaultCellStyle.Format = "dd/MM/yyyy";
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            TaiDanhSachLop();
            dgvSinhVien.DataSource = null;

            lblTenLop.Text = "Tên lớp:";
            lblKhoa.Text = "Khoa:";
            lblSoSinhVien.Text = "Số sinh viên:";
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            DialogResult ketQua = MessageBox.Show(
                "Bạn có muốn đóng màn hình quản lý không?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (ketQua == DialogResult.Yes)
            {
                Close();
            }
        }
    }
}