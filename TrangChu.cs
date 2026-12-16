using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace QuanLySinhVienCS
{
    public partial class TrangChu : Form
    {
        private bool dangTaiDuLieu = false;
        private bool sidebarDangMo = false;

        private const int SIDEBAR_MO = 230;
        private const int SIDEBAR_DONG = 0;

        public TrangChu()
        {
            InitializeComponent();

            pnlSidebar.Width = SIDEBAR_DONG;
            sidebarDangMo = false;

            sidebarTimer.Interval = 10;
        }

        // Load dashboard
        private void TrangChu_Load(object sender, EventArgs e)
        {
            pnlSidebar.Width = SIDEBAR_DONG;
            sidebarDangMo = false;

            TaiDuLieuDashboard();
        }

        // Menu 3 gạch
        private void btnMenu_Click(object sender, EventArgs e)
        {
            if (sidebarDangMo)
            {
                sidebarDangMo = false;
            }
            else
            {
                sidebarDangMo = true;
            }

            sidebarTimer.Start();
        }

        // Animation sidebar
        private void sidebarTimer_Tick(object sender, EventArgs e)
        {
            if (sidebarDangMo)
            {
                if (pnlSidebar.Width < SIDEBAR_MO)
                {
                    pnlSidebar.Width += 20;

                    if (pnlSidebar.Width >= SIDEBAR_MO)
                    {
                        pnlSidebar.Width = SIDEBAR_MO;
                        sidebarTimer.Stop();
                    }
                }
            }
            else
            {
                if (pnlSidebar.Width > SIDEBAR_DONG)
                {
                    pnlSidebar.Width -= 20;

                    if (pnlSidebar.Width <= SIDEBAR_DONG)
                    {
                        pnlSidebar.Width = SIDEBAR_DONG;
                        sidebarTimer.Stop();
                    }
                }
            }
        }

        // Load dữ liệu
        private void TaiDuLieuDashboard()
        {
            if (dangTaiDuLieu)
                return;

            dangTaiDuLieu = true;

            try
            {
                using (SqlConnection conn = KetNoiCSDL.TaoKetNoi())
                {
                    conn.Open();

                    int tongSinhVien = ExecuteCount(
                        conn,
                        "SELECT COUNT(*) FROM SinhVien"
                    );

                    int tongLop = ExecuteCount(
                        conn,
                        "SELECT COUNT(*) FROM Lop"
                    );

                    int tongMonHoc = ExecuteCount(
                        conn,
                        "SELECT COUNT(*) FROM MonHoc"
                    );

                    int tongKetQua = ExecuteCount(
                        conn,
                        "SELECT COUNT(*) FROM KetQuaHocTap"
                    );

                    int soDat = ExecuteCount(
                        conn,
                        @"SELECT COUNT(*)
                          FROM KetQuaHocTap
                          WHERE TrangThai = N'Đạt'"
                    );

                    int soThiLai = ExecuteCount(
                        conn,
                        @"SELECT COUNT(*)
                          FROM KetQuaHocTap
                          WHERE TrangThai = N'Thi lại'"
                    );

                    int soHocLai = ExecuteCount(
                        conn,
                        @"SELECT COUNT(*)
                          FROM KetQuaHocTap
                          WHERE TrangThai = N'Học lại'"
                    );

                    double tyLeDat = 0;

                    if (tongKetQua > 0)
                    {
                        tyLeDat =
                            (double)soDat /
                            tongKetQua *
                            100;
                    }

                    double diemTB = ExecuteDouble(
                        conn,
                        @"SELECT ISNULL(
                            AVG(CAST(DiemLan1 AS FLOAT)), 0)
                          FROM KetQuaHocTap
                          WHERE DiemLan1 IS NOT NULL"
                    );

                    lblSoSinhVien.Text =
                        tongSinhVien.ToString("N0");

                    lblSoLop.Text =
                        tongLop.ToString("N0");

                    lblSoMonHoc.Text =
                        tongMonHoc.ToString("N0");

                    lblSoKetQua.Text =
                        tongKetQua.ToString("N0");

                    lblSoDat.Text =
                        soDat.ToString("N0");

                    lblSoThiLai.Text =
                        soThiLai.ToString("N0");

                    lblSoHocLai.Text =
                        soHocLai.ToString("N0");

                    lblTyLeDat.Text =
                        tyLeDat.ToString("0.0") + "%";

                    lblDiemTrungBinh.Text =
                        diemTB.ToString("0.00");

                    LoadChartTrangThai(
                        soDat,
                        soThiLai,
                        soHocLai
                    );

                    LoadChartSinhVienTheoLop(conn);

                    LoadBangLop(conn);

                    lblCapNhat.Text =
                        "Cập nhật lúc: " +
                        DateTime.Now.ToString(
                            "dd/MM/yyyy HH:mm:ss"
                        );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    "Không thể tải dữ liệu Dashboard.\n\n" +
                    ex.Message,
                    "Lỗi CSDL",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            finally
            {
                dangTaiDuLieu = false;
            }
        }

        private int ExecuteCount(
            SqlConnection conn,
            string sql)
        {
            using (SqlCommand cmd =
                new SqlCommand(sql, conn))
            {
                object value =
                    cmd.ExecuteScalar();

                if (value == null ||
                    value == DBNull.Value)
                    return 0;

                return Convert.ToInt32(value);
            }
        }

        private double ExecuteDouble(
            SqlConnection conn,
            string sql)
        {
            using (SqlCommand cmd =
                new SqlCommand(sql, conn))
            {
                object value =
                    cmd.ExecuteScalar();

                if (value == null ||
                    value == DBNull.Value)
                    return 0;

                return Convert.ToDouble(value);
            }
        }
        private void LoadChartTrangThai(int dat, int thiLai, int hocLai)
        {
            chartTrangThai.Series.Clear();
            chartTrangThai.ChartAreas.Clear();

            ChartArea area = new ChartArea("Main");
            area.BackColor = Color.White;
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisY.MajorGrid.Enabled = true;
            area.AxisY.MajorGrid.LineColor = Color.FromArgb(240, 242, 245);
            area.AxisY.Minimum = 0;
            chartTrangThai.ChartAreas.Add(area);

            string[] labels = { "Đạt", "Thi lại", "Học lại" };
            int[] values = { dat, thiLai, hocLai };
            Color[] colors = { Color.FromArgb(40, 167, 69), Color.FromArgb(255, 193, 7), Color.FromArgb(220, 53, 69) };

            for (int i = 0; i < 3; i++)
            {
                Series s = new Series(labels[i]);
                s.ChartType = SeriesChartType.Column;
                s.IsValueShownAsLabel = true;
                s.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                s.Color = colors[i];
                s["PointWidth"] = "0.5";
                s.Points.AddXY(labels[i], values[i]);
                chartTrangThai.Series.Add(s);
            }
        }
        private void LoadChartSinhVienTheoLop(Microsoft.Data.SqlClient.SqlConnection conn)
        {
            chartSinhVienLop.Series.Clear();
            chartSinhVienLop.ChartAreas.Clear();

            ChartArea area = new ChartArea("Main");
            area.BackColor = Color.White;
            area.AxisX.Interval = 1;
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisY.MajorGrid.Enabled = true;
            area.AxisY.MajorGrid.LineColor = Color.FromArgb(240, 242, 245);
            area.AxisY.Minimum = 0;
            area.AxisY.Interval = 1;

            area.AxisX.LabelStyle.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            area.AxisY.LabelStyle.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            area.BorderColor = Color.Transparent;

            chartSinhVienLop.ChartAreas.Add(area);

            Series series = new Series("Số lượng sinh viên");
            series.ChartType = SeriesChartType.Column;

            series.IsValueShownAsLabel = false;

            series.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            series["PointWidth"] = "0.45";

            Dictionary<string, int> dictLop = new Dictionary<string, int>();

            string sql = @"SELECT Lop, COUNT(*) AS SoSinhVien 
                   FROM SinhVien 
                   WHERE Lop IS NOT NULL AND LTRIM(RTRIM(Lop)) <> '' 
                   GROUP BY Lop 
                   ORDER BY SoSinhVien DESC";

            using (Microsoft.Data.SqlClient.SqlCommand cmd = new Microsoft.Data.SqlClient.SqlCommand(sql, conn))
            {
                using (Microsoft.Data.SqlClient.SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string lop = reader["Lop"].ToString().Trim();
                        int soLuong = Convert.ToInt32(reader["SoSinhVien"]);

                        if (dictLop.ContainsKey(lop))
                            dictLop[lop] += soLuong;
                        else
                            dictLop.Add(lop, soLuong);
                    }
                }
            }

            foreach (var item in dictLop)
            {
                int pointIndex = series.Points.AddXY(item.Key, item.Value);

                series.Points[pointIndex].Label = item.Value.ToString();
                series.Points[pointIndex].LabelForeColor = Color.FromArgb(50, 50, 50);

                series.Points[pointIndex].Color = Color.FromArgb(23, 162, 184);
                series.Points[pointIndex].BorderWidth = 0;
            }

            chartSinhVienLop.Series.Add(series);
        }

        // Bảng lớp
        private void LoadBangLop(
            SqlConnection conn)
        {
            string sql = @"
                SELECT
                    L.MaLop,
                    L.TenLop,
                    L.Khoa,
                    L.GiaoVienChuNhiem,
                    COUNT(S.MaSinhVien) AS SoSinhVien
                FROM Lop L
                LEFT JOIN SinhVien S
                    ON S.Lop = L.MaLop
                GROUP BY
                    L.MaLop,
                    L.TenLop,
                    L.Khoa,
                    L.GiaoVienChuNhiem
                ORDER BY
                    SoSinhVien DESC";

            using (SqlDataAdapter adapter =
                new SqlDataAdapter(sql, conn))
            {
                DataTable table =
                    new DataTable();

                adapter.Fill(table);

                dgvThongKeLop.DataSource =
                    table;
            }

            if (dgvThongKeLop.Columns.Count > 0)
            {
                dgvThongKeLop.Columns["MaLop"]
                    .HeaderText = "Mã lớp";

                dgvThongKeLop.Columns["TenLop"]
                    .HeaderText = "Tên lớp";

                dgvThongKeLop.Columns["Khoa"]
                    .HeaderText = "Khoa";

                dgvThongKeLop.Columns["GiaoVienChuNhiem"]
                    .HeaderText = "Giáo viên chủ nhiệm";

                dgvThongKeLop.Columns["SoSinhVien"]
                    .HeaderText = "Số sinh viên";
            }

            dgvThongKeLop.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvThongKeLop.ReadOnly = true;
            dgvThongKeLop.AllowUserToAddRows = false;
            dgvThongKeLop.AllowUserToDeleteRows = false;
            dgvThongKeLop.RowHeadersVisible = false;

            dgvThongKeLop.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
        }

        // Làm mới
        private void btnLamMoi_Click(
            object sender,
            EventArgs e)
        {
            TaiDuLieuDashboard();
        }

        // Quản lý sinh viên
        private void btnQuanLySinhVien_Click(
            object sender,
            EventArgs e)
        {
            sidebarDangMo = false;
            sidebarTimer.Start();

            using (QuanLySinhVien form =
                new QuanLySinhVien())
            {
                form.ShowDialog(this);
            }

            TaiDuLieuDashboard();
        }

        // Quản lý điểm
        private void btnQuanLyDiem_Click(
            object sender,
            EventArgs e)
        {
            sidebarDangMo = false;
            sidebarTimer.Start();

            using (QuanLyDiem form =
                new QuanLyDiem())
            {
                form.ShowDialog(this);
            }

            TaiDuLieuDashboard();
        }

        // Quản lý lớp
        private void btnQuanLyLop_Click(
            object sender,
            EventArgs e)
        {
            sidebarDangMo = false;
            sidebarTimer.Start();

            using (QuanLyLop form =
                new QuanLyLop())
            {
                form.ShowDialog(this);
            }

            TaiDuLieuDashboard();
        }

        // Đăng xuất
        private void btnDangXuat_Click(
            object sender,
            EventArgs e)
        {
            DialogResult result =
                MessageBox.Show(
                    this,
                    "Bạn có chắc muốn đăng xuất?",
                    "Đăng xuất",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

            if (result == DialogResult.Yes)
            {
                DangXuatVeDangNhap();
            }
        }

        private void DangXuatVeDangNhap()
        {
            sidebarDangMo = false;
            sidebarTimer.Stop();

            DangNhap formDangNhap =
                new DangNhap();

            Hide();

            formDangNhap.ShowDialog();

            Close();
        }

        protected override void OnFormClosing(
            FormClosingEventArgs e)
        {
            sidebarTimer.Stop();
            base.OnFormClosing(e);
        }
    }
}