using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

using OpenCvSharp;
using OpenCvSharp.Extensions;

using CvPoint = OpenCvSharp.Point;

namespace QuanLySinhVienCS
{
    public partial class FaceID : Form
    {
        private VideoCapture camera;
        private System.Windows.Forms.Timer cameraTimer;
        private FaceRecognitionService faceService;

        private bool isClosing = false;
        private bool isInitialized = false;
        private bool isAuthenticating = false;
        private bool processingFrame = false;
        private bool successHandled = false;

        // Challenge
        private readonly Random random = new Random();
        private int yeuCauHienTai = 0;
        private bool daXacNhanYeuCau = false;

        private CvPoint tamMatBatDau = new CvPoint(-1, -1);
        private int kichThuocMatBatDau = 0;
        private DateTime thoiDiemBatDauYeuCau;

        // Xác thực sau challenge
        private bool dangXacNhan = false;
        private DateTime thoiDiemXacNhan;

        // Ngưỡng và thời gian
        private const int NGUONG_X = 20;
        private const int NGUONG_SIZE = 18;
        private const int THOI_GIAN_YEU_CAU_MS = 5000;
        private const int THOI_GIAN_XAC_NHAN_MS = 2000;

        public bool DangNhapThanhCong
        {
            get;
            private set;
        }

        // Models
        private string ModelsFolder => Path.Combine(Application.StartupPath, "Models");
        private string YuNetModel => Path.Combine(ModelsFolder, "face_detection_yunet_2023mar.onnx");
        private string SFaceModel => Path.Combine(ModelsFolder, "face_recognition_sface_2021dec.onnx");

        private string ReferenceFacesFolder => Path.Combine(Application.StartupPath, "ReferenceFaces");
        private string AdminImage1 => Path.Combine(ReferenceFacesFolder, "admin_test.jpg");
        private string AdminImage2 => Path.Combine(ReferenceFacesFolder, "admin_test1.jpg");

        public FaceID()
        {
            InitializeComponent();

            DangNhapThanhCong = false;
            cameraTimer = new System.Windows.Forms.Timer();
            cameraTimer.Interval = 100; 
            cameraTimer.Tick += CameraTimer_Tick;
        }

        // Load Form
        private void FaceID_Load(object sender, EventArgs e)
        {
            if (isInitialized)
                return;

            isInitialized = true;
            DangNhapThanhCong = false;

            lblTrangThai.Text = "Đang kiểm tra Face ID...";
            lblDiem.Text = "Khuôn mặt: Đang chờ...";

            try
            {
                if (!File.Exists(YuNetModel))
                    throw new FileNotFoundException("Không tìm thấy YuNet:\n" + YuNetModel);

                if (!File.Exists(SFaceModel))
                    throw new FileNotFoundException("Không tìm thấy SFace:\n" + SFaceModel);

                if (!Directory.Exists(ReferenceFacesFolder))
                    throw new DirectoryNotFoundException("Không tìm thấy thư mục:\n" + ReferenceFacesFolder);

                if (!File.Exists(AdminImage1))
                    throw new FileNotFoundException("Không tìm thấy:\nadmin_test.jpg");

                if (!File.Exists(AdminImage2))
                    throw new FileNotFoundException("Không tìm thấy:\nadmin_test1.jpg");

                lblTrangThai.Text = "Đang tải YuNet + SFace...";
                Application.DoEvents();

                faceService = new FaceRecognitionService(YuNetModel, SFaceModel, ReferenceFacesFolder);

                lblTrangThai.Text = "YuNet + SFace OK.";
                Application.DoEvents();

                MoCamera();

                if (camera == null || !camera.IsOpened())
                    throw new Exception("Không thể mở camera.");

                isAuthenticating = true;
                successHandled = false;
                ResetChallenge();

                lblTrangThai.Text = "Camera OK - Đang nhận diện...";
                lblDiem.Text = "Đưa khuôn mặt vào camera.";

                cameraTimer.Start();
            }
            catch (Exception ex)
            {
                isInitialized = false;
                lblTrangThai.Text = "Không thể khởi động Face ID.";
                lblDiem.Text = "Khuôn mặt: Lỗi.";

                MessageBox.Show(this, "Không thể khởi động Face ID.\n\n" + ex.GetType().Name + "\n\n" + ex.Message,
                    "Lỗi Face ID", MessageBoxButtons.OK, MessageBoxIcon.Error);

                DongTatCa();
            }
        }

        // Camera
        private void MoCamera()
        {
            if (isClosing)
                return;

            DongCamera();

            VideoCapture newCamera = new VideoCapture(0, VideoCaptureAPIs.DSHOW);

            if (!newCamera.IsOpened())
            {
                newCamera.Dispose();
                throw new Exception("Không thể mở camera số 0.");
            }

            newCamera.Set(VideoCaptureProperties.FrameWidth, 640);
            newCamera.Set(VideoCaptureProperties.FrameHeight, 480);

            try
            {
                newCamera.Set(VideoCaptureProperties.BufferSize, 1);
            }
            catch
            {
            }

            camera = newCamera;
        }

        // Timer Tick
        private void CameraTimer_Tick(object sender, EventArgs e)
        {
            if (isClosing || !isAuthenticating || successHandled || processingFrame)
                return;

            processingFrame = true;

            try
            {
                XuLyFrame();
            }
            catch (Exception ex)
            {
                if (!isClosing)
                {
                    lblTrangThai.Text = "Lỗi xử lý camera.";
                    lblDiem.Text = ex.GetType().Name + ": " + ex.Message;
                }
            }
            finally
            {
                processingFrame = false;
            }
        }

        // Xử lý Frame
        private void XuLyFrame()
        {
            if (isClosing || camera == null || !camera.IsOpened())
                return;

            using (Mat frame = new Mat())
            {
                if (!camera.Read(frame) || frame.Empty())
                    return;

                FaceRecognitionResult result = faceService?.Verify(frame);

                // Không tìm thấy khuôn mặt
                if (result == null || !result.HasFace)
                {
                    ResetChallenge();
                    lblTrangThai.Text = "Đưa khuôn mặt vào camera.";
                    lblDiem.Text = "Khuôn mặt: Đang tìm...";
                    HienThiFrame(frame);
                    return;
                }

                Rect rect = result.FaceRect;
                Scalar boxColor = result.IsMatch ? new Scalar(0, 255, 0) : new Scalar(0, 0, 255);

                // Vẽ khung và chữ lên hình
                if (rect.Width > 0 && rect.Height > 0)
                {
                    Cv2.Rectangle(frame, rect, boxColor, 3);
                    Cv2.PutText(frame, result.IsMatch ? "ADMIN" : "FACE",
                        new CvPoint(rect.X, Math.Max(25, rect.Y - 10)),
                        HersheyFonts.HersheySimplex, 0.8, boxColor, 2);
                }

                lblDiem.Text = "Độ tương đồng: " + result.Similarity.ToString("0.0") + " / 100";

                // Sai người nhận diện
                if (!result.IsMatch)
                {
                    ResetChallenge();
                    lblTrangThai.Text = "Khuôn mặt không khớp.";
                    HienThiFrame(frame);
                    return;
                }

                // Đang đếm ngược xác thực cuối
                if (dangXacNhan)
                {
                    double giay = (DateTime.Now - thoiDiemXacNhan).TotalSeconds;
                    if (giay > 2.0) giay = 2.0;

                    lblTrangThai.Text = "✓ Đúng yêu cầu - đang xác thực.";
                    lblDiem.Text = "Xác thực: " + giay.ToString("0.0") + " / 2.0 giây";
                    HienThiFrame(frame);

                    if ((DateTime.Now - thoiDiemXacNhan).TotalMilliseconds >= THOI_GIAN_XAC_NHAN_MS)
                    {
                        XuLyDangNhapThanhCong();
                    }
                    return;
                }

                // Đã vượt qua challenge -> chuyển sang xác thực
                if (daXacNhanYeuCau)
                {
                    BatDauXacNhan();
                    HienThiFrame(frame);
                    return;
                }

                // Tạo challenge mới nếu chưa có
                if (yeuCauHienTai == 0)
                {
                    TaoYeuCau(rect);
                    HienThiFrame(frame);
                    return;
                }

                // Kiểm tra xem user đã làm đúng challenge chưa
                if (KiemTraYeuCau(rect))
                {
                    daXacNhanYeuCau = true;
                    BatDauXacNhan();
                    HienThiFrame(frame);
                    return;
                }

                // Kiểm tra thời gian hết hạn challenge
                double giayConLai = (THOI_GIAN_YEU_CAU_MS - (DateTime.Now - thoiDiemBatDauYeuCau).TotalMilliseconds) / 1000.0;
                if (giayConLai <= 0)
                {
                    TaoYeuCau(rect);
                    HienThiFrame(frame);
                    return;
                }

                lblTrangThai.Text = "✓ Đúng khuôn mặt - " + LayTenYeuCau();
                lblDiem.Text = "Thời gian còn: " + Math.Ceiling(giayConLai).ToString("0") + " giây";
                HienThiFrame(frame);
            }
        }

        // Bắt đầu đếm ngược xác thực
        private void BatDauXacNhan()
        {
            if (dangXacNhan)
                return;

            dangXacNhan = true;
            thoiDiemXacNhan = DateTime.Now;

            lblTrangThai.Text = "✓ Đúng yêu cầu - đang xác thực.";
            lblDiem.Text = "Xác thực: 0.0 / 2.0 giây";
        }

        // Tạo yêu cầu ngẫu nhiên
        private void TaoYeuCau(Rect rect)
        {
            yeuCauHienTai = random.Next(1, 4);
            daXacNhanYeuCau = false;
            dangXacNhan = false;

            tamMatBatDau = new CvPoint(rect.X + rect.Width / 2, rect.Y + rect.Height / 2);
            kichThuocMatBatDau = rect.Width + rect.Height;
            thoiDiemBatDauYeuCau = DateTime.Now;

            lblTrangThai.Text = "✓ Đúng khuôn mặt - " + LayTenYeuCau();
            lblDiem.Text = "Hãy thực hiện yêu cầu.";
        }

        // Kiểm tra điều kiện challenge
        private bool KiemTraYeuCau(Rect rect)
        {
            if (tamMatBatDau.X < 0)
                return false;

            int tamX = rect.X + rect.Width / 2;
            int tamY = rect.Y + rect.Height / 2;
            int kichThuoc = rect.Width + rect.Height;

            int dx = tamX - tamMatBatDau.X;
            int dy = tamY - tamMatBatDau.Y;
            int dSize = kichThuoc - kichThuocMatBatDau;

            if (yeuCauHienTai == 1) return dx <= -NGUONG_X; // Trái
            if (yeuCauHienTai == 2) return dx >= NGUONG_X;  // Phải
            if (yeuCauHienTai == 3) return dSize >= NGUONG_SIZE; // Lại gần

            return false;
        }

        // Lấy tên yêu cầu hiển thị
        private string LayTenYeuCau()
        {
            switch (yeuCauHienTai)
            {
                case 1: return "👉 Quay đầu sang TRÁI.";
                case 2: return "👉 Quay đầu sang PHẢI.";
                case 3: return "👉 Đưa mặt LẠI GẦN.";
                default: return "Đang chuẩn bị...";
            }
        }

        // Reset dữ liệu challenge
        private void ResetChallenge()
        {
            yeuCauHienTai = 0;
            daXacNhanYeuCau = false;
            dangXacNhan = false;
            thoiDiemXacNhan = DateTime.MinValue;
            tamMatBatDau = new CvPoint(-1, -1);
            kichThuocMatBatDau = 0;
            thoiDiemBatDauYeuCau = DateTime.MinValue;
        }

        // Hiển thị frame lên giao diện
        private void HienThiFrame(Mat frame)
        {
            if (frame == null || frame.Empty() || isClosing || IsDisposed || Disposing)
                return;

            Bitmap bitmap = null;

            try
            {
                bitmap = BitmapConverter.ToBitmap(frame);
                Image oldImage = picCamera.Image;
                picCamera.Image = bitmap;
                bitmap = null;
                oldImage?.Dispose();
            }
            catch
            {
                bitmap?.Dispose();
            }
        }

        // Đăng nhập thành công
        private void XuLyDangNhapThanhCong()
        {
            if (isClosing || successHandled)
                return;

            successHandled = true;
            DangNhapThanhCong = true;
            isAuthenticating = false;
            dangXacNhan = false;

            try { cameraTimer?.Stop(); } catch { }

            lblTrangThai.Text = "✓ Đã xác thực Admin.";
            lblDiem.Text = "Face ID + xác nhận yêu cầu: Đạt";

            DongCamera();

            MessageBox.Show(this, "Xin chào Admin!", "Face ID", MessageBoxButtons.OK, MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
            Close();
        }

        // Nút Hủy
        private void btnHuy_Click(object sender, EventArgs e)
        {
            DangNhapThanhCong = false;
            Close();
        }

        // Form Closing
        private void FaceID_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (isClosing)
                return;

            isClosing = true;
            isAuthenticating = false;
            ResetChallenge();

            try { cameraTimer?.Stop(); } catch { }

            DongCamera();

            try
            {
                if (picCamera != null)
                {
                    Image image = picCamera.Image;
                    picCamera.Image = null;
                    image?.Dispose();
                }
            }
            catch
            {
            }

            DongFaceService();

            try
            {
                cameraTimer?.Dispose();
                cameraTimer = null;
            }
            catch
            {
            }
        }

        // Đóng Camera
        private void DongCamera()
        {
            VideoCapture localCamera = camera;
            camera = null;

            if (localCamera == null)
                return;

            try { if (localCamera.IsOpened()) localCamera.Release(); } catch { }
            try { localCamera.Dispose(); } catch { }
        }

        // Đóng Face Service
        private void DongFaceService()
        {
            FaceRecognitionService service = faceService;
            faceService = null;

            if (service == null)
                return;

            try { service.Dispose(); } catch { }
        }

        // Đóng tất cả tài nguyên
        private void DongTatCa()
        {
            try { cameraTimer?.Stop(); } catch { }
            DongCamera();

            try
            {
                if (picCamera != null)
                {
                    Image image = picCamera.Image;
                    picCamera.Image = null;
                    image?.Dispose();
                }
            }
            catch
            {
            }

            DongFaceService();
        }
    }
}