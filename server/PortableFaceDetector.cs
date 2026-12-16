#if NET8_0_OR_GREATER
using System;
using System.IO;
using OpenCvSharp;

namespace UrduYoshlarServer
{
    internal static class PortableFaceDetector
    {
        private static CascadeClassifier classifier;
        private static readonly object sync = new object();

        public static void Initialize(string modelPath)
        {
            if (!File.Exists(modelPath)) throw new FileNotFoundException("Face detector model missing", modelPath);
            classifier = new CascadeClassifier(modelPath);
            if (classifier.Empty()) throw new InvalidOperationException("Face detector model could not be loaded.");
        }

        public static int Detect(byte[] bytes, out string error)
        {
            error = "";
            try
            {
                if (classifier == null) throw new InvalidOperationException("Face detector has not been initialized.");
                using (var image = Cv2.ImDecode(bytes, ImreadModes.Grayscale))
                {
                    if (image.Empty()) throw new InvalidOperationException("Invalid image.");
                    using (var resized = new Mat())
                    {
                        var scale = Math.Min(1.0, 1024.0 / Math.Max(image.Width, image.Height));
                        if (scale < 1) Cv2.Resize(image, resized, new Size(), scale, scale);
                        else image.CopyTo(resized);
                        lock (sync)
                            return classifier.DetectMultiScale(resized, 1.1, 4, HaarDetectionTypes.ScaleImage, new Size(30, 30)).Length;
                    }
                }
            }
            catch (Exception)
            {
                error = "Rasmni tekshirib bo'lmadi. Iltimos, JPG yoki PNG inson rasmini yuklang.";
                return -1;
            }
        }
    }
}
#endif
