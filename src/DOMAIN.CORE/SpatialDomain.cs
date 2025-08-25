using System;
using OpenCvSharp;

namespace DOMAIN.CORE
{
    public static class SpatialDomain
    {
        public static string ImagePath { get; set; } = string.Empty;
        private static string tempjpeg = System.IO.Path.GetTempFileName() + ".jpg";
        private static Mat? imgColor;
        private static Mat? imgGray;

        public static string SpatialAnalyze(string path)
        {
            ImagePath = path;
            PrepareImg();

            string ela = Ela(imgColor!);
            string noise = Noise(imgGray!);
            return ela + "\n" + noise;

        }


        private static string Ela(Mat imgColor)
        {


            Cv2.ImWrite(tempjpeg, imgColor, new int[] { (int)ImwriteFlags.JpegQuality, 90 });
            using var compressed = Cv2.ImRead(tempjpeg, ImreadModes.Color);

            using var diff = new Mat();
            Cv2.Absdiff(imgColor, compressed, diff);

            Scalar mean = Cv2.Mean(diff);
            string result = $"ELA MeanDiff = {mean.Val0:0.00}, {mean.Val1:0.00}, {mean.Val2:0.00}";
            Console.WriteLine(result);

            return result;
        }

        private static string Noise(Mat imgGray)
        {
            Scalar mean, stdDev;
            Cv2.MeanStdDev(imgGray, out mean, out stdDev);
            double variance = stdDev.Val0 * stdDev.Val0;


            double gaussianvariance = variance;
            double possionVMR = variance / (mean.Val0 + 1e-5);
            double speckleRation = variance / (Math.Pow(mean.Val0, 2) + 1e-5);

            Mat zeroMask = new Mat();
            Mat whiteMask = new Mat();
            Cv2.Compare(imgGray, 0, zeroMask, CmpType.EQ);
            Cv2.Compare(imgGray, 255, whiteMask, CmpType.EQ);


            int spCount = Cv2.CountNonZero(zeroMask) + Cv2.CountNonZero(whiteMask);
            int TotalPixels = imgGray.Rows * imgGray.Cols;
            double saltPepperRatio = (double)spCount / TotalPixels;
             
            string result =
                $"Gaussian Variance (σ²): {gaussianvariance:0.00}\n" +
                $"Poisson VMR (σ²/μ): {possionVMR:0.00}\n" +
                $"Speckle Ratio (σ²/μ²): {speckleRation:0.00}\n" +
                $"Salt & Pepper Ratio: {saltPepperRatio:P2}";

            return result;
        }

        private static void PrepareImg()
        {
            if (string.IsNullOrEmpty(ImagePath))
            {
                throw new InvalidOperationException("Image path not set.");
            }

            imgColor = Cv2.ImRead(ImagePath, ImreadModes.Color);
            imgGray = Cv2.ImRead(ImagePath, ImreadModes.Grayscale);

            if (imgColor.Empty() || imgGray.Empty())
            {
                throw new Exception("Failed to load Image.");
            }
        }
    }
        



}
