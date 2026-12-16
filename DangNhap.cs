using System;
using Microsoft.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLySinhVienCS
{
    public partial class DangNhap : Form
    {
        private bool dangChuyenTrang = false;

        private readonly string connectionString =
            @"Data Source=.\SQLEXPRESS;Initial Catalog=QuanLySinhVien;Integrated Security=True;TrustServerCertificate=True";

        public DangNhap()
        {
            InitializeComponent();
        }

        private void DangNhap_Load(object sender, EventArgs e)
        {
            txtTenDangNhap.Focus();
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            if (dangChuyenTrang)
                return;

            string taiKhoan = txtTenDangNhap.Text.Trim();
            string matKhau = txtMatKhau.Text;

            if (string.IsNullOrWhiteSpace(taiKhoan))
            {
                MessageBox.Show(
                    "Vui lòng nhập tên đăng nhập.",
                    "Đăng nhập",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtTenDangNhap.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(matKhau))
            {
                MessageBox.Show(
                    "Vui lòng nhập mật khẩu.",
                    "Đăng nhập",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtMatKhau.Focus();
                return;
            }

            try
            {
                string tenDangNhapDB = "";
                string matKhauDB = "";

                using (SqlConnection conn =
                    new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sql = @"
                        SELECT TenDangNhap, MatKhau
                        FROM TaiKhoan
                        WHERE TenDangNhap = @TenDangNhap";

                    using (SqlCommand cmd =
                        new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue(
                            "@TenDangNhap",
                            taiKhoan);

                        using (SqlDataReader reader =
                            cmd.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                MessageBox.Show(
                                    "Tên đăng nhập không tồn tại.",
                                    "Đăng nhập",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);

                                txtMatKhau.Clear();
                                txtTenDangNhap.Focus();
                                return;
                            }

                            tenDangNhapDB =
                                reader["TenDangNhap"].ToString();

                            matKhauDB =
                                reader["MatKhau"].ToString();
                        }
                    }
                }

                if (matKhau != matKhauDB)
                {
                    MessageBox.Show(
                        "Mật khẩu không đúng.",
                        "Đăng nhập",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    txtMatKhau.Clear();
                    txtMatKhau.Focus();
                    return;
                }

                if (tenDangNhapDB.Equals(
                    "admin",
                    StringComparison.OrdinalIgnoreCase))
                {
                    MoFaceID();
                    return;
                }

                MoThongTinSinhVien(tenDangNhapDB);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    "Không thể kiểm tra tài khoản.\n\n" +
                    ex.GetType().Name +
                    "\n\n" +
                    ex.Message,
                    "Lỗi đăng nhập",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void MoFaceID()
        {
            if (dangChuyenTrang)
                return;

            try
            {
                dangChuyenTrang = true;

                Hide();

                FaceID faceID = new FaceID();

                faceID.FormClosed += FaceID_FormClosed;

                faceID.Show();
            }
            catch (Exception ex)
            {
                dangChuyenTrang = false;

                Show();

                MessageBox.Show(
                    this,
                    "Không thể mở Face ID.\n\n" +
                    ex.GetType().Name +
                    "\n\n" +
                    ex.Message,
                    "Lỗi Face ID",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void FaceID_FormClosed(
            object sender,
            FormClosedEventArgs e)
        {
            FaceID faceID = sender as FaceID;

            if (faceID == null)
                return;

            bool thanhCong =
                faceID.DangNhapThanhCong;

            try
            {
                faceID.Dispose();
            }
            catch
            {
            }

            if (thanhCong)
            {
                ClearLogin();

                try
                {
                    TrangChu trangChu =
                        new TrangChu();

                    trangChu.FormClosed +=
                        TrangChu_FormClosed;

                    trangChu.Show();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        this,
                        "Không thể mở TrangChu.\n\n" +
                        ex.Message,
                        "Lỗi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                    Close();
                }

                return;
            }

            dangChuyenTrang = false;

            ClearLogin();

            if (!IsDisposed && !Disposing)
            {
                Show();
                txtTenDangNhap.Focus();
            }
        }

        private void TrangChu_FormClosed(
            object sender,
            FormClosedEventArgs e)
        {
            try
            {
                Form trangChu =
                    sender as Form;

                if (trangChu != null)
                    trangChu.Dispose();
            }
            catch
            {
            }

            ClearLogin();

            if (!IsDisposed && !Disposing)
            {
                Close();
            }
        }

        private void MoThongTinSinhVien(
            string maSinhVien)
        {
            try
            {
                if (!SinhVienTonTai(maSinhVien))
                {
                    MessageBox.Show(
                        "Tài khoản " +
                        maSinhVien +
                        " chưa được liên kết với sinh viên.",
                        "Đăng nhập",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    ClearLogin();
                    return;
                }

                dangChuyenTrang = true;

                ClearLogin();

                Hide();

                ThongTinSinhVien thongTin =
                    new ThongTinSinhVien(maSinhVien);

                thongTin.FormClosed +=
                    ThongTinSinhVien_FormClosed;

                thongTin.Show();
            }
            catch (Exception ex)
            {
                dangChuyenTrang = false;

                MessageBox.Show(
                    this,
                    "Không thể mở thông tin sinh viên.\n\n" +
                    ex.GetType().Name +
                    "\n\n" +
                    ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                ClearLogin();

                if (!IsDisposed && !Disposing)
                    Show();
            }
        }

        private bool SinhVienTonTai(
            string maSinhVien)
        {
            using (SqlConnection conn =
                new SqlConnection(connectionString))
            {
                conn.Open();

                string sql = @"
                    SELECT COUNT(*)
                    FROM SinhVien
                    WHERE MaSinhVien = @MaSinhVien";

                using (SqlCommand cmd =
                    new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue(
                        "@MaSinhVien",
                        maSinhVien);

                    int count =
                        Convert.ToInt32(
                            cmd.ExecuteScalar());

                    return count > 0;
                }
            }
        }

        private void ThongTinSinhVien_FormClosed(
            object sender,
            FormClosedEventArgs e)
        {
            try
            {
                Form form =
                    sender as Form;

                if (form != null)
                    form.Dispose();
            }
            catch
            {
            }

            ClearLogin();

            if (!IsDisposed && !Disposing)
                Close();
        }

        private void ClearLogin()
        {
            try
            {
                txtTenDangNhap.Clear();
                txtMatKhau.Clear();
            }
            catch
            {
            }
        }

        private void btnThoat_Click(
            object sender,
            EventArgs e)
        {
            DialogResult result =
                MessageBox.Show(
                    this,
                    "Bạn có chắc chắn muốn thoát ứng dụng không?",
                    "Xác nhận thoát",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
                Application.Exit();
        }

        private void txtMatKhau_KeyDown(
            object sender,
            KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnDangNhap.PerformClick();
            }
        }
    }
}