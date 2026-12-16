using System;
using System.Collections.Generic;
using System.IO;
using OpenCvSharp;
using OpenCvSharp.Dnn;

namespace QuanLySinhVienCS
{
    public class FaceRecognitionResult
    {
        public bool HasFace { get; set; }
        public bool IsMatch { get; set; }
        public double Similarity { get; set; }
        public Rect FaceRect { get; set; }

        public FaceRecognitionResult()
        {
            FaceRect = new Rect();
            Similarity = 0;
        }
    }

    internal class DetectedFace
    {
        public Rect Rect { get; set; }
        public Point2f[] Landmarks { get; set; }
        public float Confidence { get; set; }

        public DetectedFace()
        {
            Rect = new Rect();
            Landmarks = new Point2f[5];
            Confidence = 0;
        }
    }

    public class FaceRecognitionService : IDisposable
    {
        private FaceDetectorYN faceDetector;
        private Net sfaceNet;

        private List<float[]> referenceFeatures =
            new List<float[]>();

        private bool disposed = false;

        private const int DETECTOR_WIDTH = 640;
        private const int DETECTOR_HEIGHT = 480;

        private const int SFACE_WIDTH = 112;
        private const int SFACE_HEIGHT = 112;

        private const double COSINE_THRESHOLD = 0.363;

        private const float DETECTION_THRESHOLD = 0.60f;
        private const float NMS_THRESHOLD = 0.30f;
        private const int TOP_K = 5000;

        private static readonly Point2f[] SFaceLandmarks =
        {
            new Point2f(38.2946f, 51.6963f),
            new Point2f(73.5318f, 51.5014f),
            new Point2f(56.0252f, 71.7366f),
            new Point2f(41.5493f, 92.3655f),
            new Point2f(70.7299f, 92.2041f)
        };

        public FaceRecognitionService(
            string yunetModelPath,
            string sfaceModelPath,
            string referenceFolderPath)
        {
            if (!File.Exists(yunetModelPath))
                throw new FileNotFoundException(
                    "Không tìm thấy mô hình YuNet.",
                    yunetModelPath);

            if (!File.Exists(sfaceModelPath))
                throw new FileNotFoundException(
                    "Không tìm thấy mô hình SFace.",
                    sfaceModelPath);

            if (!Directory.Exists(referenceFolderPath))
                throw new DirectoryNotFoundException(
                    "Không tìm thấy thư mục ReferenceFaces:\n" +
                    referenceFolderPath);

            faceDetector = FaceDetectorYN.Create(
                yunetModelPath,
                "",
                new OpenCvSharp.Size(
                    DETECTOR_WIDTH,
                    DETECTOR_HEIGHT),
                DETECTION_THRESHOLD,
                NMS_THRESHOLD,
                TOP_K);

            if (faceDetector == null)
                throw new Exception(
                    "Không thể khởi tạo YuNet.");

            sfaceNet = Net.ReadNetFromONNX(
                sfaceModelPath);

            if (sfaceNet == null || sfaceNet.Empty())
                throw new Exception(
                    "Không thể tải mô hình SFace ONNX.");

            LoadReferenceFaces(referenceFolderPath);

            if (referenceFeatures.Count == 0)
            {
                throw new Exception(
                    "Không tạo được Face Embedding từ ảnh mẫu.");
            }
        }

        private void LoadReferenceFaces(
            string referenceFolderPath)
        {
            referenceFeatures.Clear();

            string[] allowedFiles =
            {
                Path.Combine(
                    referenceFolderPath,
                    "admin_test.jpg"),

                Path.Combine(
                    referenceFolderPath,
                    "admin_test1.jpg")
            };

            foreach (string imagePath in allowedFiles)
            {
                if (!File.Exists(imagePath))
                    continue;

                using (Mat image =
                       Cv2.ImRead(
                           imagePath,
                           ImreadModes.Color))
                {
                    if (image.Empty())
                        continue;

                    DetectedFace face =
                        DetectFace(image);

                    if (face == null)
                        continue;

                    float[] feature =
                        ExtractFeature(
                            image,
                            face);

                    if (feature != null &&
                        feature.Length > 0)
                    {
                        referenceFeatures.Add(
                            feature);
                    }
                }
            }
        }

        public FaceRecognitionResult Verify(Mat frame)
        {
            FaceRecognitionResult result =
                new FaceRecognitionResult();

            if (disposed ||
                frame == null ||
                frame.Empty())
            {
                return result;
            }

            try
            {
                DetectedFace detectedFace =
                    DetectFace(frame);

                if (detectedFace == null)
                    return result;

                result.HasFace = true;
                result.FaceRect =
                    detectedFace.Rect;

                float[] currentFeature =
                    ExtractFeature(
                        frame,
                        detectedFace);

                if (currentFeature == null ||
                    currentFeature.Length == 0)
                {
                    return result;
                }

                double bestCosine = -1;

                foreach (float[] referenceFeature
                         in referenceFeatures)
                {
                    double cosine =
                        CosineSimilarity(
                            referenceFeature,
                            currentFeature);

                    if (cosine > bestCosine)
                    {
                        bestCosine = cosine;
                    }
                }

                if (bestCosine < 0)
                    return result;

                double displayScore =
                    bestCosine * 100.0;

                if (displayScore < 0)
                    displayScore = 0;

                if (displayScore > 100)
                    displayScore = 100;

                result.Similarity =
                    displayScore;

                result.IsMatch =
                    bestCosine >= COSINE_THRESHOLD;
            }
            catch
            {
                result.HasFace = false;
                result.IsMatch = false;
                result.Similarity = 0;
            }

            return result;
        }

        private DetectedFace DetectFace(Mat original)
        {
            if (original == null ||
                original.Empty())
            {
                return null;
            }

            using (Mat input =
                   CreateLetterbox(
                       original,
                       DETECTOR_WIDTH,
                       DETECTOR_HEIGHT,
                       out double scale,
                       out int padX,
                       out int padY))
            using (Mat faces = new Mat())
            {
                int detected =
                    faceDetector.Detect(
                        input,
                        faces);

                if (detected <= 0 ||
                    faces.Empty() ||
                    faces.Rows <= 0)
                {
                    return null;
                }

                int bestIndex = -1;
                float bestConfidence = 0;

                int rowCount = faces.Rows;

                for (int i = 0;
                     i < rowCount;
                     i++)
                {
                    float confidence =
                        faces.At<float>(
                            i,
                            14);

                    if (confidence >
                        bestConfidence)
                    {
                        bestConfidence =
                            confidence;

                        bestIndex = i;
                    }
                }

                if (bestIndex < 0)
                    return null;

                float fx =
                    faces.At<float>(
                        bestIndex,
                        0);

                float fy =
                    faces.At<float>(
                        bestIndex,
                        1);

                float fw =
                    faces.At<float>(
                        bestIndex,
                        2);

                float fh =
                    faces.At<float>(
                        bestIndex,
                        3);

                int x =
                    (int)Math.Round(
                        (fx - padX) / scale);

                int y =
                    (int)Math.Round(
                        (fy - padY) / scale);

                int width =
                    (int)Math.Round(
                        fw / scale);

                int height =
                    (int)Math.Round(
                        fh / scale);

                x = Math.Max(
                    0,
                    Math.Min(
                        x,
                        original.Width - 1));

                y = Math.Max(
                    0,
                    Math.Min(
                        y,
                        original.Height - 1));

                width = Math.Min(
                    width,
                    original.Width - x);

                height = Math.Min(
                    height,
                    original.Height - y);

                if (width < 30 ||
                    height < 30)
                {
                    return null;
                }

                Point2f[] landmarks =
                    new Point2f[5];

                for (int j = 0;
                     j < 5;
                     j++)
                {
                    float lx =
                        faces.At<float>(
                            bestIndex,
                            4 + j * 2);

                    float ly =
                        faces.At<float>(
                            bestIndex,
                            5 + j * 2);

                    float originalX =
                        (float)(
                            (lx - padX) /
                            scale);

                    float originalY =
                        (float)(
                            (ly - padY) /
                            scale);

                    originalX =
                        Math.Max(
                            0,
                            Math.Min(
                                original.Width - 1,
                                originalX));

                    originalY =
                        Math.Max(
                            0,
                            Math.Min(
                                original.Height - 1,
                                originalY));

                    landmarks[j] =
                        new Point2f(
                            originalX,
                            originalY);
                }

                return new DetectedFace
                {
                    Rect =
                        new Rect(
                            x,
                            y,
                            width,
                            height),

                    Landmarks =
                        landmarks,

                    Confidence =
                        bestConfidence
                };
            }
        }

        private Mat CreateLetterbox(
            Mat source,
            int targetWidth,
            int targetHeight,
            out double scale,
            out int padX,
            out int padY)
        {
            scale =
                Math.Min(
                    (double)targetWidth /
                    source.Width,

                    (double)targetHeight /
                    source.Height);

            int newWidth =
                Math.Max(
                    1,
                    (int)Math.Round(
                        source.Width * scale));

            int newHeight =
                Math.Max(
                    1,
                    (int)Math.Round(
                        source.Height * scale));

            padX =
                (targetWidth - newWidth) / 2;

            padY =
                (targetHeight - newHeight) / 2;

            Mat canvas =
                new Mat(
                    targetHeight,
                    targetWidth,
                    MatType.CV_8UC3,
                    new Scalar(0, 0, 0));

            using (Mat resized = new Mat())
            {
                Cv2.Resize(
                    source,
                    resized,
                    new OpenCvSharp.Size(
                        newWidth,
                        newHeight));

                Rect roi =
                    new Rect(
                        padX,
                        padY,
                        newWidth,
                        newHeight);

                using (Mat destination =
                       new Mat(canvas, roi))
                {
                    resized.CopyTo(
                        destination);
                }
            }

            return canvas;
        }

        private float[] ExtractFeature(
            Mat image,
            DetectedFace face)
        {
            if (image == null ||
                image.Empty() ||
                face == null ||
                face.Landmarks == null ||
                face.Landmarks.Length != 5)
            {
                return null;
            }

            using (Mat aligned =
                   AlignFace(
                       image,
                       face.Landmarks))

            using (Mat blob =
                   CvDnn.BlobFromImage(
                       aligned,
                       1.0,
                       new OpenCvSharp.Size(
                           SFACE_WIDTH,
                           SFACE_HEIGHT),
                       new Scalar(0, 0, 0),
                       true,
                       false))
            {
                sfaceNet.SetInput(blob);

                using (Mat output =
                       sfaceNet.Forward())
                {
                    if (output == null ||
                        output.Empty())
                    {
                        return null;
                    }

                    float[] feature;

                    bool ok =
                        output.GetArray(
                            out feature);

                    if (!ok ||
                        feature == null ||
                        feature.Length == 0)
                    {
                        return null;
                    }

                    double norm = 0;

                    for (int i = 0;
                         i < feature.Length;
                         i++)
                    {
                        norm +=
                            feature[i] *
                            feature[i];
                    }

                    norm =
                        Math.Sqrt(norm);

                    if (norm < 1e-12)
                        return null;

                    float[] normalized =
                        new float[
                            feature.Length];

                    for (int i = 0;
                         i < feature.Length;
                         i++)
                    {
                        normalized[i] =
                            (float)(
                                feature[i] /
                                norm);
                    }

                    return normalized;
                }
            }
        }

        private Mat AlignFace(
            Mat image,
            Point2f[] landmarks)
        {
            if (landmarks == null ||
                landmarks.Length != 5)
            {
                throw new ArgumentException(
                    "SFace yêu cầu đúng 5 landmarks.");
            }

            using (InputArray src =
                   InputArray.Create(
                       landmarks))

            using (InputArray dst =
                   InputArray.Create(
                       SFaceLandmarks))

            using (Mat transform =
                   Cv2.EstimateAffinePartial2D(
                       src,
                       dst,
                       null,
                       RobustEstimationAlgorithms.LMEDS))
            {
                if (transform == null ||
                    transform.Empty())
                {
                    throw new Exception(
                        "Không thể căn chỉnh khuôn mặt.");
                }

                Mat aligned =
                    new Mat();

                Cv2.WarpAffine(
                    image,
                    aligned,
                    transform,
                    new OpenCvSharp.Size(
                        SFACE_WIDTH,
                        SFACE_HEIGHT),
                    InterpolationFlags.Linear,
                    BorderTypes.Constant,
                    new Scalar(0, 0, 0));

                return aligned;
            }
        }

        private double CosineSimilarity(
            float[] feature1,
            float[] feature2)
        {
            if (feature1 == null ||
                feature2 == null ||
                feature1.Length !=
                feature2.Length)
            {
                return 0;
            }

            double dot = 0;
            double norm1 = 0;
            double norm2 = 0;

            for (int i = 0;
                 i < feature1.Length;
                 i++)
            {
                double a = feature1[i];
                double b = feature2[i];

                dot += a * b;
                norm1 += a * a;
                norm2 += b * b;
            }

            if (norm1 < 1e-12 ||
                norm2 < 1e-12)
            {
                return 0;
            }

            double similarity =
                dot /
                (Math.Sqrt(norm1) *
                 Math.Sqrt(norm2));

            if (similarity > 1)
                similarity = 1;

            if (similarity < -1)
                similarity = -1;

            return similarity;
        }

        public void Dispose()
        {
            if (disposed)
                return;

            disposed = true;

            try
            {
                referenceFeatures.Clear();
                referenceFeatures = null;
            }
            catch
            {
            }

            try
            {
                sfaceNet?.Dispose();
                sfaceNet = null;
            }
            catch
            {
            }

            try
            {
                faceDetector?.Dispose();
                faceDetector = null;
            }
            catch
            {
            }
        }
    }
}