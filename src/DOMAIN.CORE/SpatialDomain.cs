using System;
using OpenCvSharp;

namespace DOMAIN.CORE
{
    public static class SpatialDomain
    {
        public static string ImagePath { get; set; } = string.Empty;
        private static string tempjpeg = System.IO.Path.GetTempFileName() + ".jpg";

        public static string SpatialAnalyze(string path)
        {
            ImagePath = path;
            string ela = Ela();
            return ela;
        }

        private static string Ela()
        {
            using var img = Cv2.ImRead(ImagePath, ImreadModes.Color);

            Cv2.ImWrite(tempjpeg, img, new int[] { (int)ImwriteFlags.JpegQuality, 90 });
            using var compressed = Cv2.ImRead(tempjpeg, ImreadModes.Color);

            using var diff = new Mat();
            Cv2.Absdiff(img, compressed, diff);

            Scalar mean = Cv2.Mean(diff);
            string result = $"ELA MeanDiff = {mean.Val0:0.00}, {mean.Val1:0.00}, {mean.Val2:0.00}";
            Console.WriteLine(result);

            return result;
        }
    }
}
