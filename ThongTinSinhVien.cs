using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace QuanLySinhVienCS
{
    public partial class ThongTinSinhVien : Form
    {
        private string maSinhVien;

        public ThongTinSinhVien()
        {
            InitializeComponent();

            maSinhVien = "";
        }

        public ThongTinSinhVien(string maSinhVien)
        {
            InitializeComponent();

            this.maSinhVien = maSinhVien;
        }

        private void ThongTinSinhVien_Load(
            object sender,
            EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(maSinhVien))
            {
                return;
            }

            try
            {
                LoadThongTinSinhVien();
                LoadKetQuaHocTap();
                LoadThongTinLop();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    "Không thể tải thông tin sinh viên.\n\n" +
                    ex.GetType().Name +
                    "\n\n" +
                    ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void LoadThongTinSinhVien()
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
    DiaChi,
    Anh
FROM SinhVien
WHERE MaSinhVien = @MaSinhVien";

            using (SqlConnection conn =
                   KetNoiCSDL.TaoKetNoi())
            {
                conn.Open();

                using (SqlCommand cmd =
                       new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue(
                        "@MaSinhVien",
                        maSinhVien);

                    using (SqlDataReader reader =
                           cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            MessageBox.Show(
                                this,
                                "Không tìm thấy sinh viên " +
                                maSinhVien,
                                "Thông báo",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);

                            return;
                        }

                        lblMaSinhVien.Text =
                            reader["MaSinhVien"].ToString();

                        lblHoTen.Text =
                            reader["HoTen"].ToString();

                        if (reader["NgaySinh"] != DBNull.Value)
                        {
                            DateTime ngaySinh =
                                Convert.ToDateTime(
                                    reader["NgaySinh"]);

                            lblNgaySinh.Text =
                                ngaySinh.ToString("dd/MM/yyyy");
                        }
                        else
                        {
                            lblNgaySinh.Text = "";
                        }

                        lblGioiTinh.Text =
                            reader["GioiTinh"] == DBNull.Value
                                ? ""
                                : reader["GioiTinh"].ToString();

                        lblLop.Text =
                            reader["Lop"] == DBNull.Value
                                ? ""
                                : reader["Lop"].ToString();

                        lblKhoa.Text =
                            reader["Khoa"] == DBNull.Value
                                ? ""
                                : reader["Khoa"].ToString();

                        lblSoDienThoai.Text =
                            reader["SoDienThoai"] == DBNull.Value
                                ? ""
                                : reader["SoDienThoai"].ToString();

                        lblEmail.Text =
                            reader["Email"] == DBNull.Value
                                ? ""
                                : reader["Email"].ToString();

                        lblDiaChi.Text =
                            reader["DiaChi"] == DBNull.Value
                                ? ""
                                : reader["DiaChi"].ToString();

                        LoadAnhSinhVien(reader);
                    }
                }
            }
        }

        private void LoadAnhSinhVien(
            SqlDataReader reader)
        {
            if (picAnhSinhVien.Image != null)
            {
                picAnhSinhVien.Image.Dispose();
                picAnhSinhVien.Image = null;
            }

            if (reader["Anh"] == DBNull.Value)
            {
                return;
            }

            byte[] imageBytes =
                (byte[])reader["Anh"];

            if (imageBytes.Length == 0)
            {
                return;
            }

            using (MemoryStream ms =
                   new MemoryStream(imageBytes))
            {
                using (Image image =
                       Image.FromStream(ms))
                {
                    picAnhSinhVien.Image =
                        new Bitmap(image);
                }
            }
        }

        private void LoadKetQuaHocTap()
        {
            string sql = @"
SELECT
    MaMonHoc,
    TenMonHoc,
    SoTinChi,
    DiemLan1,
    DiemThiLai,
    TrangThai,
    HocKy,
    NamHoc
FROM KetQuaHocTap
WHERE MaSinhVien = @MaSinhVien
ORDER BY NamHoc, HocKy, MaMonHoc";

            using (SqlConnection conn =
                   KetNoiCSDL.TaoKetNoi())
            {
                conn.Open();

                using (SqlCommand cmd =
                       new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue(
                        "@MaSinhVien",
                        maSinhVien);

                    using (SqlDataAdapter adapter =
                           new SqlDataAdapter(cmd))
                    {
                        DataTable table =
                            new DataTable();

                        adapter.Fill(table);

                        dgvKetQua.DataSource =
                            table;

                        int dat = 0;
                        int thiLai = 0;
                        int hocLai = 0;

                        foreach (DataRow row in table.Rows)
                        {
                            string trangThai =
                                row["TrangThai"] ==
                                DBNull.Value
                                    ? ""
                                    : row["TrangThai"]
                                        .ToString();

                            if (trangThai == "Đạt")
                            {
                                dat++;
                            }
                            else if (trangThai == "Thi lại")
                            {
                                thiLai++;
                            }
                            else if (trangThai == "Học lại")
                            {
                                hocLai++;
                            }
                        }

                        lblDat.Text =
                            "Đạt: " + dat;

                        lblThiLai.Text =
                            "Thi lại: " + thiLai;

                        lblHocLai.Text =
                            "Học lại: " + hocLai;
                    }
                }
            }
        }

        private void LoadThongTinLop()
        {
            string sql = @"
SELECT
    l.MaLop,
    l.TenLop,
    l.Khoa,
    l.GiaoVienChuNhiem
FROM Lop l
INNER JOIN SinhVien sv
    ON sv.Lop = l.MaLop
WHERE sv.MaSinhVien = @MaSinhVien";

            using (SqlConnection conn =
                   KetNoiCSDL.TaoKetNoi())
            {
                conn.Open();

                using (SqlCommand cmd =
                       new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue(
                        "@MaSinhVien",
                        maSinhVien);

                    using (SqlDataReader reader =
                           cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            lblMaLop.Text =
                                reader["MaLop"].ToString();

                            lblTenLop.Text =
                                reader["TenLop"].ToString();

                            lblKhoaLop.Text =
                                reader["Khoa"].ToString();

                            lblGiaoVien.Text =
                                reader["GiaoVienChuNhiem"]
                                .ToString();
                        }
                    }
                }
            }
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            DialogResult ketQua = MessageBox.Show(
                "Bạn có muốn đóng màn hình thông tin sinh viên không?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (ketQua == DialogResult.Yes)
            {
                DangNhap formDangNhap =
                new DangNhap();

                Hide();

                formDangNhap.ShowDialog();

                Close();
            }

        }
    }
}