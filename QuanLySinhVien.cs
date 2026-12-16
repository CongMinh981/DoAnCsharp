using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLySinhVienCS
{
    public partial class QuanLySinhVien : Form
    {
        public QuanLySinhVien()
        {
            InitializeComponent();
            Load += QuanLySinhVien_Load;
        }

        private void QuanLySinhVien_Load(object sender, EventArgs e)
        {
            cboGioiTinh.Items.Clear();
            cboGioiTinh.Items.Add("Nam");
            cboGioiTinh.Items.Add("Nữ");
            cboGioiTinh.SelectedIndex = 0;

            CaiDatGiaoDien();
            HienThiDanhSachSinhVien();
        }

        private void CaiDatGiaoDien()
        {
            dgvSinhVien.EnableHeadersVisualStyles = false;
            dgvSinhVien.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 41, 59);
            dgvSinhVien.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvSinhVien.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI Semibold", 10F);

            dgvSinhVien.DefaultCellStyle.Font =
                new Font("Segoe UI", 9.5F);

            dgvSinhVien.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(219, 234, 254);

            dgvSinhVien.DefaultCellStyle.SelectionForeColor =
                Color.FromArgb(15, 23, 42);

            dgvSinhVien.RowTemplate.Height = 34;

            dgvSinhVien.BorderStyle = BorderStyle.None;
            dgvSinhVien.CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal;

            dgvSinhVien.GridColor = Color.FromArgb(226, 232, 240);
            dgvSinhVien.BackgroundColor = Color.White;

            dgvSinhVien.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvSinhVien.AllowUserToAddRows = false;
            dgvSinhVien.AllowUserToDeleteRows = false;
            dgvSinhVien.ReadOnly = true;
            dgvSinhVien.MultiSelect = false;
            dgvSinhVien.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvSinhVien.RowHeadersVisible = false;

            btnThem.BackColor = Color.FromArgb(37, 99, 235);
            btnSua.BackColor = Color.FromArgb(245, 158, 11);
            btnXoa.BackColor = Color.FromArgb(220, 38, 38);
            btnLamMoi.BackColor = Color.FromArgb(16, 185, 129);
            btnDong.BackColor = Color.FromArgb(71, 85, 105);

            Button[] buttons =
            {
                btnThem,
                btnSua,
                btnXoa,
                btnLamMoi,
                btnDong,
                btnTimKiem
            };

            foreach (Button button in buttons)
            {
                button.FlatStyle = FlatStyle.Flat;
                button.FlatAppearance.BorderSize = 0;
                button.ForeColor = Color.White;
                button.Cursor = Cursors.Hand;
            }

            txtMaSinhVien.BackColor = Color.White;
            txtHoTen.BackColor = Color.White;
            txtLop.BackColor = Color.White;
            txtKhoa.BackColor = Color.White;
            txtSoDienThoai.BackColor = Color.White;
            txtEmail.BackColor = Color.White;
            txtDiaChi.BackColor = Color.White;
            txtTimKiem.BackColor = Color.White;

            dtpNgaySinh.Format = DateTimePickerFormat.Short;
        }

        // Load dữ liệu

        private void HienThiDanhSachSinhVien()
        {
            try
            {
                using (SqlConnection ketNoi = KetNoiCSDL.TaoKetNoi())
                {
                    string sql = @"
                        SELECT
                            MaSinhVien AS [Mã sinh viên],
                            HoTen AS [Họ tên],
                            NgaySinh AS [Ngày sinh],
                            GioiTinh AS [Giới tính],
                            Lop AS [Lớp],
                            Khoa AS [Khoa],
                            SoDienThoai AS [Số điện thoại],
                            Email AS [Email],
                            DiaChi AS [Địa chỉ]
                        FROM SinhVien
                        ORDER BY MaSinhVien";

                    SqlDataAdapter adapter =
                        new SqlDataAdapter(sql, ketNoi);

                    DataTable bangDuLieu = new DataTable();

                    adapter.Fill(bangDuLieu);

                    dgvSinhVien.DataSource = bangDuLieu;

                    CapNhatThongKe(bangDuLieu);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể tải danh sách sinh viên!\n\n" +
                    ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void CapNhatThongKe(DataTable bangDuLieu)
        {
            int tong = bangDuLieu.Rows.Count;
            int nam = 0;
            int nu = 0;

            foreach (DataRow row in bangDuLieu.Rows)
            {
                string gioiTinh =
                    row["Giới tính"]?.ToString().Trim();

                if (gioiTinh == "Nam")
                    nam++;

                if (gioiTinh == "Nữ")
                    nu++;
            }

            lblSoSinhVien.Text = tong.ToString("N0");
            lblSoNam.Text = nam.ToString("N0");
            lblSoNu.Text = nu.ToString("N0");
        }

        // Kiểm tra dữ liệu

        private bool KiemTraDuLieu()
        {
            if (string.IsNullOrWhiteSpace(txtMaSinhVien.Text))
            {
                MessageBox.Show(
                    "Vui lòng nhập mã sinh viên!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtMaSinhVien.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show(
                    "Vui lòng nhập họ tên sinh viên!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtHoTen.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtLop.Text))
            {
                MessageBox.Show(
                    "Vui lòng nhập lớp!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtLop.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtKhoa.Text))
            {
                MessageBox.Show(
                    "Vui lòng nhập khoa!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtKhoa.Focus();
                return false;
            }

            return true;
        }

        // Thêm

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!KiemTraDuLieu())
                return;

            try
            {
                using (SqlConnection ketNoi = KetNoiCSDL.TaoKetNoi())
                {
                    string sql = @"
                        INSERT INTO SinhVien
                        (
                            MaSinhVien,
                            HoTen,
                            NgaySinh,
                            GioiTinh,
                            Lop,
                            Khoa,
                            SoDienThoai,
                            Email,
                            DiaChi
                        )
                        VALUES
                        (
                            @MaSinhVien,
                            @HoTen,
                            @NgaySinh,
                            @GioiTinh,
                            @Lop,
                            @Khoa,
                            @SoDienThoai,
                            @Email,
                            @DiaChi
                        )";

                    using (SqlCommand lenh =
                        new SqlCommand(sql, ketNoi))
                    {
                        GanThamSo(lenh);

                        ketNoi.Open();
                        lenh.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "Thêm sinh viên thành công!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                HienThiDanhSachSinhVien();
                LamMoi();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627)
                {
                    MessageBox.Show(
                        "Mã sinh viên đã tồn tại!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show(
                        "Lỗi SQL: " + ex.Message,
                        "Lỗi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Có lỗi xảy ra: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void GanThamSo(SqlCommand lenh)
        {
            lenh.Parameters.AddWithValue(
                "@MaSinhVien",
                txtMaSinhVien.Text.Trim());

            lenh.Parameters.AddWithValue(
                "@HoTen",
                txtHoTen.Text.Trim());

            lenh.Parameters.AddWithValue(
                "@NgaySinh",
                dtpNgaySinh.Value.Date);

            lenh.Parameters.AddWithValue(
                "@GioiTinh",
                cboGioiTinh.Text);

            lenh.Parameters.AddWithValue(
                "@Lop",
                txtLop.Text.Trim());

            lenh.Parameters.AddWithValue(
                "@Khoa",
                txtKhoa.Text.Trim());

            lenh.Parameters.AddWithValue(
                "@SoDienThoai",
                txtSoDienThoai.Text.Trim());

            lenh.Parameters.AddWithValue(
                "@Email",
                txtEmail.Text.Trim());

            lenh.Parameters.AddWithValue(
                "@DiaChi",
                txtDiaChi.Text.Trim());
        }

        // Sửa

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!KiemTraDuLieu())
                return;

            DialogResult ketQua = MessageBox.Show(
                "Bạn có chắc chắn muốn sửa thông tin sinh viên này không?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (ketQua != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection ketNoi = KetNoiCSDL.TaoKetNoi())
                {
                    string sql = @"
                        UPDATE SinhVien
                        SET
                            HoTen = @HoTen,
                            NgaySinh = @NgaySinh,
                            GioiTinh = @GioiTinh,
                            Lop = @Lop,
                            Khoa = @Khoa,
                            SoDienThoai = @SoDienThoai,
                            Email = @Email,
                            DiaChi = @DiaChi
                        WHERE MaSinhVien = @MaSinhVien";

                    using (SqlCommand lenh =
                        new SqlCommand(sql, ketNoi))
                    {
                        GanThamSo(lenh);

                        ketNoi.Open();

                        int soDong =
                            lenh.ExecuteNonQuery();

                        if (soDong == 0)
                        {
                            MessageBox.Show(
                                "Không tìm thấy sinh viên cần sửa!",
                                "Thông báo",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);

                            return;
                        }
                    }
                }

                MessageBox.Show(
                    "Sửa thông tin sinh viên thành công!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                HienThiDanhSachSinhVien();
                LamMoi();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Có lỗi xảy ra: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Xóa

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaSinhVien.Text))
            {
                MessageBox.Show(
                    "Vui lòng chọn sinh viên cần xóa!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            DialogResult ketQua = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa sinh viên " +
                txtMaSinhVien.Text + " không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (ketQua != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection ketNoi = KetNoiCSDL.TaoKetNoi())
                {
                    string sql = @"
                        DELETE FROM SinhVien
                        WHERE MaSinhVien = @MaSinhVien";

                    using (SqlCommand lenh =
                        new SqlCommand(sql, ketNoi))
                    {
                        lenh.Parameters.AddWithValue(
                            "@MaSinhVien",
                            txtMaSinhVien.Text.Trim());

                        ketNoi.Open();

                        int soDong =
                            lenh.ExecuteNonQuery();

                        if (soDong == 0)
                        {
                            MessageBox.Show(
                                "Không tìm thấy sinh viên cần xóa!",
                                "Thông báo",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);

                            return;
                        }
                    }
                }

                MessageBox.Show(
                    "Xóa sinh viên thành công!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                HienThiDanhSachSinhVien();
                LamMoi();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Có lỗi xảy ra: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Tìm kiếm

        private void txtTimKiem_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnTimKiem.PerformClick();
            }
        }
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtTimKiem.Text.Trim();

            if (string.IsNullOrWhiteSpace(tuKhoa))
            {
                HienThiDanhSachSinhVien();
                return;
            }

            try
            {
                using (SqlConnection ketNoi = KetNoiCSDL.TaoKetNoi())
                {
                    string sql = @"
                        SELECT
                            MaSinhVien AS [Mã sinh viên],
                            HoTen AS [Họ tên],
                            NgaySinh AS [Ngày sinh],
                            GioiTinh AS [Giới tính],
                            Lop AS [Lớp],
                            Khoa AS [Khoa],
                            SoDienThoai AS [Số điện thoại],
                            Email AS [Email],
                            DiaChi AS [Địa chỉ]
                        FROM SinhVien
                        WHERE
                            MaSinhVien LIKE @TuKhoa
                            OR HoTen LIKE @TuKhoa
                            OR Lop LIKE @TuKhoa
                            OR Khoa LIKE @TuKhoa
                            OR SoDienThoai LIKE @TuKhoa
                        ORDER BY MaSinhVien";

                    using (SqlCommand lenh =
                        new SqlCommand(sql, ketNoi))
                    {
                        lenh.Parameters.AddWithValue(
                            "@TuKhoa",
                            "%" + tuKhoa + "%");

                        SqlDataAdapter adapter =
                            new SqlDataAdapter(lenh);

                        DataTable bangDuLieu =
                            new DataTable();

                        adapter.Fill(bangDuLieu);

                        dgvSinhVien.DataSource =
                            bangDuLieu;

                        CapNhatThongKe(bangDuLieu);

                        if (bangDuLieu.Rows.Count == 0)
                        {
                            MessageBox.Show(
                                "Không tìm thấy sinh viên phù hợp!",
                                "Thông báo",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi tìm kiếm: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Chọn sinh viên

        private void dgvSinhVien_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow dong =
                dgvSinhVien.Rows[e.RowIndex];

            txtMaSinhVien.Text =
                dong.Cells["Mã sinh viên"].Value?.ToString();

            txtHoTen.Text =
                dong.Cells["Họ tên"].Value?.ToString();

            if (dong.Cells["Ngày sinh"].Value != null &&
                dong.Cells["Ngày sinh"].Value != DBNull.Value)
            {
                dtpNgaySinh.Value =
                    Convert.ToDateTime(
                        dong.Cells["Ngày sinh"].Value);
            }

            cboGioiTinh.Text =
                dong.Cells["Giới tính"].Value?.ToString();

            txtLop.Text =
                dong.Cells["Lớp"].Value?.ToString();

            txtKhoa.Text =
                dong.Cells["Khoa"].Value?.ToString();

            txtSoDienThoai.Text =
                dong.Cells["Số điện thoại"].Value?.ToString();

            txtEmail.Text =
                dong.Cells["Email"].Value?.ToString();

            txtDiaChi.Text =
                dong.Cells["Địa chỉ"].Value?.ToString();

            txtMaSinhVien.ReadOnly = true;
        }

        // Làm mới

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoi();
            HienThiDanhSachSinhVien();
        }

        private void LamMoi()
        {
            txtMaSinhVien.Clear();
            txtHoTen.Clear();

            dtpNgaySinh.Value =
                DateTime.Now;

            cboGioiTinh.SelectedIndex = 0;

            txtLop.Clear();
            txtKhoa.Clear();
            txtSoDienThoai.Clear();
            txtEmail.Clear();
            txtDiaChi.Clear();
            txtTimKiem.Clear();

            txtMaSinhVien.ReadOnly = false;
            txtMaSinhVien.Focus();
        }

        // Đóng

        private void btnDong_Click(object sender, EventArgs e)
        {
            DialogResult ketQua = MessageBox.Show(
                "Bạn có muốn đóng màn hình quản lý không?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (ketQua == DialogResult.Yes)
                Close();
        }
    }
}