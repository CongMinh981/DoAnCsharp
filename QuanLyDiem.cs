    using System;
    using System.Data;
    using Microsoft.Data.SqlClient;
    using System.Globalization;
    using System.Windows.Forms;

    namespace QuanLySinhVienCS
    {
        public partial class QuanLyDiem : Form
        {
            private int maKetQuaDangChon = 0;

            public QuanLyDiem()
            {
                InitializeComponent();
            }

            // FORM LOAD          

            private void QuanLyDiem_Load(object sender, EventArgs e)
            {
                TaiDanhSachDiem();

                XoaTrangNhap();

                dgvDiem.ClearSelection();
            }

             
            // TẢI DANH SÁCH ĐIỂM

            private void TaiDanhSachDiem()
            {
                string tuKhoa = txtTimKiem.Text.Trim();

                string trangThai = "";

                // XỬ LÝ LỌC TRẠNG THÁI

                if (cboLocTrangThai.SelectedItem != null)
                {
                    string luaChon =
                        cboLocTrangThai.SelectedItem.ToString();

                    if (luaChon != "Tất cả")
                    {
                        trangThai = luaChon;
                    }
                }

                try
                {
                    using (SqlConnection conn =
                           KetNoiCSDL.TaoKetNoi())
                    {
                        string sql = @"
                    SELECT
                        k.MaKetQua,
                        k.MaSinhVien,
                        s.HoTen,
                        s.Lop,
                        k.MaMonHoc,
                        k.TenMonHoc,
                        k.SoTinChi,
                        k.DiemLan1,
                        k.DiemThiLai,
                        k.TrangThai,
                        k.HocKy,
                        k.NamHoc
                    FROM KetQuaHocTap k
                    INNER JOIN SinhVien s
                        ON k.MaSinhVien = s.MaSinhVien
                    WHERE
                        (
                            @TuKhoa = ''
                            OR k.MaSinhVien LIKE @TuKhoaTim
                            OR s.HoTen LIKE @TuKhoaTim
                        )
                        AND
                        (
                            @TrangThai = ''
                            OR k.TrangThai = @TrangThai
                        )
                    ORDER BY
                        k.MaSinhVien,
                        k.MaKetQua";

                        SqlCommand cmd =
                            new SqlCommand(sql, conn);

                        cmd.Parameters.AddWithValue(
                            "@TuKhoa",
                            tuKhoa);

                        cmd.Parameters.AddWithValue(
                            "@TuKhoaTim",
                            "%" + tuKhoa + "%");

                        cmd.Parameters.AddWithValue(
                            "@TrangThai",
                            trangThai);

                        SqlDataAdapter da =
                            new SqlDataAdapter(cmd);

                        DataTable dt =
                            new DataTable();

                        da.Fill(dt);

                        dgvDiem.DataSource = dt;

                        CauHinhDataGridView();

                        CapNhatThongKe(dt);

                        // Không có dữ liệu
                        if (dt.Rows.Count == 0)
                        {
                            dgvDiem.DataSource = dt;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Lỗi tải danh sách điểm:\n\n" +
                        ex.Message,
                        "Lỗi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }

            // CẤU HÌNH DATAGRIDVIEW
             
            private void CauHinhDataGridView()
            {
                if (dgvDiem.Columns.Count == 0)
                    return;

                dgvDiem.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill;

                dgvDiem.SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect;

                dgvDiem.MultiSelect = false;

                dgvDiem.ReadOnly = true;

                dgvDiem.AllowUserToAddRows = false;

                dgvDiem.RowHeadersVisible = false;

                // Header tiếng Việt

                if (dgvDiem.Columns.Contains("MaKetQua"))
                    dgvDiem.Columns["MaKetQua"].HeaderText =
                        "Mã KQ";

                if (dgvDiem.Columns.Contains("MaSinhVien"))
                    dgvDiem.Columns["MaSinhVien"].HeaderText =
                        "Mã SV";

                if (dgvDiem.Columns.Contains("HoTen"))
                    dgvDiem.Columns["HoTen"].HeaderText =
                        "Họ tên";

                if (dgvDiem.Columns.Contains("Lop"))
                    dgvDiem.Columns["Lop"].HeaderText =
                        "Lớp";

                if (dgvDiem.Columns.Contains("MaMonHoc"))
                    dgvDiem.Columns["MaMonHoc"].HeaderText =
                        "Mã môn";

                if (dgvDiem.Columns.Contains("TenMonHoc"))
                    dgvDiem.Columns["TenMonHoc"].HeaderText =
                        "Tên môn học";

                if (dgvDiem.Columns.Contains("SoTinChi"))
                    dgvDiem.Columns["SoTinChi"].HeaderText =
                        "Số tín chỉ";

                if (dgvDiem.Columns.Contains("DiemLan1"))
                    dgvDiem.Columns["DiemLan1"].HeaderText =
                        "Điểm lần 1";

                if (dgvDiem.Columns.Contains("DiemThiLai"))
                    dgvDiem.Columns["DiemThiLai"].HeaderText =
                        "Điểm thi lại";

                if (dgvDiem.Columns.Contains("TrangThai"))
                    dgvDiem.Columns["TrangThai"].HeaderText =
                        "Trạng thái";

                if (dgvDiem.Columns.Contains("HocKy"))
                    dgvDiem.Columns["HocKy"].HeaderText =
                        "Học kỳ";

                if (dgvDiem.Columns.Contains("NamHoc"))
                    dgvDiem.Columns["NamHoc"].HeaderText =
                        "Năm học";

                // Độ rộng một số cột

                if (dgvDiem.Columns.Contains("MaKetQua"))
                    dgvDiem.Columns["MaKetQua"].FillWeight = 45;

                if (dgvDiem.Columns.Contains("MaSinhVien"))
                    dgvDiem.Columns["MaSinhVien"].FillWeight = 60;

                if (dgvDiem.Columns.Contains("HoTen"))
                    dgvDiem.Columns["HoTen"].FillWeight = 120;

                if (dgvDiem.Columns.Contains("TenMonHoc"))
                    dgvDiem.Columns["TenMonHoc"].FillWeight = 130;

                if (dgvDiem.Columns.Contains("TrangThai"))
                    dgvDiem.Columns["TrangThai"].FillWeight = 80;
            }

            // THỐNG KÊ
             
            private void CapNhatThongKe(DataTable dt)
            {
                double tongDiem = 0;
                int soMon = 0;

                int soThiLai = 0;
                int soHocLai = 0;

                foreach (DataRow row in dt.Rows)
                {
                    if (row["DiemLan1"] != DBNull.Value)
                    {
                        double diem;

                        if (double.TryParse(
                            row["DiemLan1"].ToString(),
                            NumberStyles.Any,
                            CultureInfo.InvariantCulture,
                            out diem))
                        {
                            tongDiem += diem;
                            soMon++;
                        }
                    }

                    string trangThai = "";

                    if (row["TrangThai"] != DBNull.Value)
                    {
                        trangThai =
                            row["TrangThai"].ToString();
                    }

                    if (trangThai == "Thi lại")
                        soThiLai++;

                    if (trangThai == "Học lại")
                        soHocLai++;
                }

                double diemTB = 0;

                if (soMon > 0)
                    diemTB = tongDiem / soMon;

                lblTongSoMon.Text =
                    "Tổng số môn: " + soMon;

                lblDiemTB.Text =
                    "Điểm TB lần 1: " +
                    diemTB.ToString("0.00");

                lblSoThiLai.Text =
                    "Số môn thi lại: " +
                    soThiLai;

                lblSoHocLai.Text =
                    "Số môn học lại: " +
                    soHocLai;
            }

            // TÌM KIẾM
             
            private void btnTimKiem_Click(object sender, EventArgs e)
            {
                TaiDanhSachDiem();
            }

            private void txtTimKiem_KeyDown(
                object sender,
                KeyEventArgs e)
            {
                if (e.KeyCode == Keys.Enter)
                {
                    TaiDanhSachDiem();

                    e.SuppressKeyPress = true;
                }
            }

            // LỌC TRẠNG THÁI
             
            private void cboLocTrangThai_SelectedIndexChanged(
                object sender,
                EventArgs e)
            {
                TaiDanhSachDiem();
            }

            // CHỌN DÒNG ĐIỂM
             
            private void dgvDiem_CellClick(
                object sender,
                DataGridViewCellEventArgs e)
            {
                if (e.RowIndex < 0)
                    return;

                DataGridViewRow row =
                    dgvDiem.Rows[e.RowIndex];

                try
                {
                    maKetQuaDangChon =
                        Convert.ToInt32(
                            row.Cells["MaKetQua"].Value);

                    txtMaSinhVien.Text =
                        row.Cells["MaSinhVien"].Value?.ToString();

                    txtMaMonHoc.Text =
                        row.Cells["MaMonHoc"].Value?.ToString();

                    txtTenMonHoc.Text =
                        row.Cells["TenMonHoc"].Value?.ToString();

                    txtSoTinChi.Text =
                        row.Cells["SoTinChi"].Value?.ToString();

                    if (row.Cells["DiemLan1"].Value != DBNull.Value)
                    {
                        txtDiemLan1.Text =
                            row.Cells["DiemLan1"].Value?.ToString();
                    }
                    else
                    {
                        txtDiemLan1.Clear();
                    }

                    if (row.Cells["DiemThiLai"].Value != DBNull.Value)
                    {
                        txtDiemThiLai.Text =
                            row.Cells["DiemThiLai"].Value?.ToString();
                    }
                    else
                    {
                        txtDiemThiLai.Clear();
                    }

                    cboHocKy.Text =
                        row.Cells["HocKy"].Value?.ToString();

                    txtNamHoc.Text =
                        row.Cells["NamHoc"].Value?.ToString();

                    lblTrangThai.Text =
                        "Trạng thái: " +
                        row.Cells["TrangThai"].Value?.ToString();
                }
                catch
                {
                    maKetQuaDangChon = 0;
                }
            }
             
            // KIỂM TRA SINH VIÊN
             
            private bool SinhVienTonTai(string maSinhVien)
            {
                using (SqlConnection conn =
                       KetNoiCSDL.TaoKetNoi())
                {
                    string sql = @"
                        SELECT COUNT(*)
                        FROM SinhVien
                        WHERE MaSinhVien = @MaSinhVien";

                    SqlCommand cmd =
                        new SqlCommand(sql, conn);

                    cmd.Parameters.AddWithValue(
                        "@MaSinhVien",
                        maSinhVien);

                    conn.Open();

                    int count =
                        Convert.ToInt32(
                            cmd.ExecuteScalar());

                    return count > 0;
                }
            }

             
            // TÍNH TRẠNG THÁI
             
            private string TinhTrangThai(
                double diemLan1,
                double? diemThiLai)
            {
                // Nếu có điểm thi lại
                if (diemThiLai.HasValue)
                {
                    if (diemThiLai.Value >= 5)
                        return "Đạt";

                    if (diemThiLai.Value >= 4)
                        return "Thi lại";

                    return "Học lại";
                }

                // Chưa thi lại

                if (diemLan1 >= 5)
                    return "Đạt";

                if (diemLan1 >= 4)
                    return "Thi lại";

                return "Học lại";
            }

             
            // KIỂM TRA DỮ LIỆU NHẬP
             
            private bool KiemTraDuLieu(
                out double diemLan1,
                out double? diemThiLai,
                out int soTinChi)
            {
                diemLan1 = 0;
                diemThiLai = null;
                soTinChi = 0;

                string maSV =
                    txtMaSinhVien.Text.Trim();

                string maMon =
                    txtMaMonHoc.Text.Trim();

                string tenMon =
                    txtTenMonHoc.Text.Trim();

                string tinChi =
                    txtSoTinChi.Text.Trim();

                string diem1 =
                    txtDiemLan1.Text.Trim();

                string diemThi =
                    txtDiemThiLai.Text.Trim();

                string hocKy =
                    cboHocKy.Text.Trim();

                string namHoc =
                    txtNamHoc.Text.Trim();

                if (maSV == "")
                {
                    MessageBox.Show(
                        "Vui lòng nhập mã sinh viên!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    txtMaSinhVien.Focus();

                    return false;
                }

                if (maMon == "")
                {
                    MessageBox.Show(
                        "Vui lòng nhập mã môn học!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    txtMaMonHoc.Focus();

                    return false;
                }

                if (tenMon == "")
                {
                    MessageBox.Show(
                        "Vui lòng nhập tên môn học!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    txtTenMonHoc.Focus();

                    return false;
                }

                if (!int.TryParse(tinChi, out soTinChi) ||
                    soTinChi <= 0)
                {
                    MessageBox.Show(
                        "Số tín chỉ phải là số nguyên lớn hơn 0!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    txtSoTinChi.Focus();

                    return false;
                }

                if (!double.TryParse(
                    diem1.Replace(',', '.'),
                    NumberStyles.Any,
                    CultureInfo.InvariantCulture,
                    out diemLan1))
                {
                    MessageBox.Show(
                        "Điểm lần 1 không hợp lệ!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    txtDiemLan1.Focus();

                    return false;
                }

                if (diemLan1 < 0 || diemLan1 > 10)
                {
                    MessageBox.Show(
                        "Điểm lần 1 phải từ 0 đến 10!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    txtDiemLan1.Focus();

                    return false;
                }

                // Điểm thi lại có thể bỏ trống
                if (diemThi != "")
                {
                    double temp;

                    if (!double.TryParse(
                        diemThi.Replace(',', '.'),
                        NumberStyles.Any,
                        CultureInfo.InvariantCulture,
                        out temp))
                    {
                        MessageBox.Show(
                            "Điểm thi lại không hợp lệ!",
                            "Thông báo",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);

                        txtDiemThiLai.Focus();

                        return false;
                    }

                    if (temp < 0 || temp > 10)
                    {
                        MessageBox.Show(
                            "Điểm thi lại phải từ 0 đến 10!",
                            "Thông báo",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);

                        txtDiemThiLai.Focus();

                        return false;
                    }

                    diemThiLai = temp;
                }

                if (hocKy == "")
                {
                    MessageBox.Show(
                        "Vui lòng chọn học kỳ!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    cboHocKy.Focus();

                    return false;
                }

                if (namHoc == "")
                {
                    MessageBox.Show(
                        "Vui lòng nhập năm học!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    txtNamHoc.Focus();

                    return false;
                }

                return true;
            }

            // THÊM ĐIỂM

            private void btnThem_Click(object sender, EventArgs e)
            {
                double diemLan1;
                double? diemThiLai;
                int soTinChi;

                if (!KiemTraDuLieu(
                    out diemLan1,
                    out diemThiLai,
                    out soTinChi))
                {
                    return;
                }

                string maSV =
                    txtMaSinhVien.Text.Trim();

                if (!SinhVienTonTai(maSV))
                {
                    MessageBox.Show(
                        "Mã sinh viên không tồn tại trong bảng SinhVien!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    txtMaSinhVien.Focus();

                    return;
                }

                string trangThai =
                    TinhTrangThai(
                        diemLan1,
                        diemThiLai);

                try
                {
                    using (SqlConnection conn =
                           KetNoiCSDL.TaoKetNoi())
                    {
                        string sql = @"
                            INSERT INTO KetQuaHocTap
                            (
                                MaSinhVien,
                                MaMonHoc,
                                TenMonHoc,
                                SoTinChi,
                                DiemLan1,
                                DiemThiLai,
                                TrangThai,
                                HocKy,
                                NamHoc
                            )
                            VALUES
                            (
                                @MaSinhVien,
                                @MaMonHoc,
                                @TenMonHoc,
                                @SoTinChi,
                                @DiemLan1,
                                @DiemThiLai,
                                @TrangThai,
                                @HocKy,
                                @NamHoc
                            )";

                        SqlCommand cmd =
                            new SqlCommand(sql, conn);

                        cmd.Parameters.AddWithValue(
                            "@MaSinhVien",
                            maSV);

                        cmd.Parameters.AddWithValue(
                            "@MaMonHoc",
                            txtMaMonHoc.Text.Trim());

                        cmd.Parameters.AddWithValue(
                            "@TenMonHoc",
                            txtTenMonHoc.Text.Trim());

                        cmd.Parameters.AddWithValue(
                            "@SoTinChi",
                            soTinChi);

                        cmd.Parameters.Add(
                            "@DiemLan1",
                            SqlDbType.Decimal).Value =
                            diemLan1;

                        if (diemThiLai.HasValue)
                        {
                            cmd.Parameters.Add(
                                "@DiemThiLai",
                                SqlDbType.Decimal).Value =
                                diemThiLai.Value;
                        }
                        else
                        {
                            cmd.Parameters.Add(
                                "@DiemThiLai",
                                SqlDbType.Decimal).Value =
                                DBNull.Value;
                        }

                        cmd.Parameters.AddWithValue(
                            "@TrangThai",
                            trangThai);

                        cmd.Parameters.AddWithValue(
                            "@HocKy",
                            cboHocKy.Text.Trim());

                        cmd.Parameters.AddWithValue(
                            "@NamHoc",
                            txtNamHoc.Text.Trim());

                        conn.Open();

                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show(
                        "Thêm điểm thành công!\n" +
                        "Trạng thái: " + trangThai,
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    TaiDanhSachDiem();

                    XoaTrangNhap();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Không thể thêm điểm.\n\n" +
                        ex.Message,
                        "Lỗi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }

            // SỬA ĐIỂM
             
            private void btnSua_Click(object sender, EventArgs e)
            {
                if (maKetQuaDangChon <= 0)
                {
                    MessageBox.Show(
                        "Vui lòng chọn kết quả điểm cần sửa!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                double diemLan1;
                double? diemThiLai;
                int soTinChi;

                if (!KiemTraDuLieu(
                    out diemLan1,
                    out diemThiLai,
                    out soTinChi))
                {
                    return;
                }

                string maSV =
                    txtMaSinhVien.Text.Trim();

                if (!SinhVienTonTai(maSV))
                {
                    MessageBox.Show(
                        "Mã sinh viên không tồn tại!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                string trangThai =
                    TinhTrangThai(
                        diemLan1,
                        diemThiLai);

                try
                {
                    using (SqlConnection conn =
                           KetNoiCSDL.TaoKetNoi())
                    {
                        string sql = @"
                            UPDATE KetQuaHocTap
                            SET
                                MaSinhVien = @MaSinhVien,
                                MaMonHoc = @MaMonHoc,
                                TenMonHoc = @TenMonHoc,
                                SoTinChi = @SoTinChi,
                                DiemLan1 = @DiemLan1,
                                DiemThiLai = @DiemThiLai,
                                TrangThai = @TrangThai,
                                HocKy = @HocKy,
                                NamHoc = @NamHoc
                            WHERE MaKetQua = @MaKetQua";

                        SqlCommand cmd =
                            new SqlCommand(sql, conn);

                        cmd.Parameters.AddWithValue(
                            "@MaKetQua",
                            maKetQuaDangChon);

                        cmd.Parameters.AddWithValue(
                            "@MaSinhVien",
                            maSV);

                        cmd.Parameters.AddWithValue(
                            "@MaMonHoc",
                            txtMaMonHoc.Text.Trim());

                        cmd.Parameters.AddWithValue(
                            "@TenMonHoc",
                            txtTenMonHoc.Text.Trim());

                        cmd.Parameters.AddWithValue(
                            "@SoTinChi",
                            soTinChi);

                        cmd.Parameters.Add(
                            "@DiemLan1",
                            SqlDbType.Decimal).Value =
                            diemLan1;

                        if (diemThiLai.HasValue)
                        {
                            cmd.Parameters.Add(
                                "@DiemThiLai",
                                SqlDbType.Decimal).Value =
                                diemThiLai.Value;
                        }
                        else
                        {
                            cmd.Parameters.Add(
                                "@DiemThiLai",
                                SqlDbType.Decimal).Value =
                                DBNull.Value;
                        }

                        cmd.Parameters.AddWithValue(
                            "@TrangThai",
                            trangThai);

                        cmd.Parameters.AddWithValue(
                            "@HocKy",
                            cboHocKy.Text.Trim());

                        cmd.Parameters.AddWithValue(
                            "@NamHoc",
                            txtNamHoc.Text.Trim());

                        conn.Open();

                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show(
                        "Cập nhật điểm thành công!\n" +
                        "Trạng thái mới: " +
                        trangThai,
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    TaiDanhSachDiem();

                    XoaTrangNhap();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Không thể cập nhật điểm.\n\n" +
                        ex.Message,
                        "Lỗi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
             
            // XÓA ĐIỂM
             
            private void btnXoa_Click(object sender, EventArgs e)
            {
                if (maKetQuaDangChon <= 0)
                {
                    MessageBox.Show(
                        "Vui lòng chọn kết quả cần xóa!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                DialogResult result =
                    MessageBox.Show(
                        "Bạn có chắc chắn muốn xóa kết quả này không?",
                        "Xác nhận xóa",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                if (result != DialogResult.Yes)
                    return;

                try
                {
                    using (SqlConnection conn =
                           KetNoiCSDL.TaoKetNoi())
                    {
                        string sql = @"
                            DELETE FROM KetQuaHocTap
                            WHERE MaKetQua = @MaKetQua";

                        SqlCommand cmd =
                            new SqlCommand(sql, conn);

                        cmd.Parameters.AddWithValue(
                            "@MaKetQua",
                            maKetQuaDangChon);

                        conn.Open();

                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show(
                        "Xóa kết quả thành công!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    TaiDanhSachDiem();

                    XoaTrangNhap();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Không thể xóa kết quả.\n\n" +
                        ex.Message,
                        "Lỗi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }

            // LÀM MỚI
             
            private void btnLamMoi_Click(object sender, EventArgs e)
            {
                txtTimKiem.Clear();

                XoaTrangNhap();

                if (cboLocTrangThai.Items.Count > 0)
                {
                    cboLocTrangThai.SelectedIndex = 0;
                }

                TaiDanhSachDiem();
            }
             
            // XÓA TRẮNG FORM NHẬP             

            private void XoaTrangNhap()
            {
                maKetQuaDangChon = 0;

                txtMaSinhVien.Clear();
                txtMaMonHoc.Clear();
                txtTenMonHoc.Clear();
                txtSoTinChi.Clear();
                txtDiemLan1.Clear();
                txtDiemThiLai.Clear();
                txtNamHoc.Clear();

                cboHocKy.SelectedIndex = -1;

                lblTrangThai.Text =
                    "Trạng thái: Chưa xác định";
            }

            // ĐÓNG FORM

            private void btnDong_Click(object sender, EventArgs e)
            {
                DialogResult ketQua = MessageBox.Show(
                    "Bạn có muốn đóng màn hình quản lý không?",
                    "Xác nhận",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (ketQua == DialogResult.Yes)
                {
                    this.Close();
                }
            }
        }
    }