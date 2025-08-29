using System;
using OpenCvSharp;
using Helper;
using System.Reflection.Emit;


namespace DOMAIN.CORE
{
    public static class SpatialDomain
    {
        public static string ImagePath { get; set; } = string.Empty;
        public static string Origin { get; set; } = string.Empty;
        private static string tempjpeg = System.IO.Path.GetTempFileName() + ".jpg";


        public static string SpatialAnalyze(string path, string remarks)
        {
     
            ImagePath = path;
            Origin = remarks;

            var (imgColor, imgGray) = Helper.Helpers.ConvertImgColor(path);
            
            string ela = Ela(imgColor);
            string noise = Noise(imgGray);
            string resamp = Resampling(imgGray);
            return ela + "\n" + noise + "\n" + resamp;

        }


        private static string Ela(Mat imgColor)
        {


            Cv2.ImWrite(tempjpeg, imgColor, new int[] { (int)ImwriteFlags.JpegQuality, 90 });
            using var compressed = Cv2.ImRead(tempjpeg, ImreadModes.Color);

            using var diff = new Mat();
            Cv2.Absdiff(imgColor, compressed, diff);

            Scalar mean = Cv2.Mean(diff);
            
            string elaFeatures = $"ELA_Val0={mean.Val0:0.00},ELA_Val1={mean.Val1:0.00},ELA_Val2={mean.Val2:0.00}";

            return elaFeatures;

            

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

            string NoiseFeatures = $"Gaussian Variance (σ²)= {gaussianvariance:0.00},Poisson VMR (σ²/μ)={possionVMR:0.00},Speckle Ratio (σ²/μ²)={speckleRation:0.00}Salt & Pepper Ratio={saltPepperRatio:P2}";


            // Speckle Ratio (σ²/μ²)={speckleRation:0.00}Salt & Pepper Ratio={saltPepperRatio:P2}
            var features =(new Dictionary<string, object>
            {
                { "Remarks", Origin},
                { "Gaussian Variance (σ²)", gaussianvariance},
                {"Poisson VMR (σ²/μ)", possionVMR},
                {"Speckle Ratio (σ²/μ²)", speckleRation},
                {"Pepper Ratio (σ²/μ²)", $"{saltPepperRatio:P2}"},
            });

            
            var allFeatures = new List<Dictionary<string, object>> { features };
            Helper.FeatureExcelWriter.WriteFeatures(allFeatures);


            return NoiseFeatures;
        

        }


        private static string Resampling(Mat imgGray)
        {

            Mat imgFloat = new Mat();
            Mat diffX = new Mat();
            Mat diffY = new Mat();
            imgGray.ConvertTo(imgFloat, MatType.CV_32F);

            Cv2.Sobel(imgFloat, diffX, MatType.CV_32F, 1, 0, 3);
            Cv2.Sobel(imgFloat, diffY, MatType.CV_32F, 0, 1, 3);

            Scalar meanX, stddevX, meanY, stddevY;
            Cv2.MeanStdDev(diffX, out meanX, out stddevX);
            Cv2.MeanStdDev(diffY, out meanY, out stddevY);

            double varX = stddevX.Val0 * stddevX.Val0;
            double varY = stddevY.Val0 * stddevY.Val0;

            Mat autocorr = new Mat();
            Mat shifted = new Mat();

            Cv2.CopyMakeBorder(diffX, shifted, 0, 0, 1, 0, BorderTypes.Replicate);
            Mat cropped = new Mat(shifted, new Rect(0, 0, diffX.Cols, diffY.Rows));
            Cv2.MatchTemplate(diffX, cropped, autocorr, TemplateMatchModes.CCorrNormed);


            Scalar meanAuto, stdAuto;
            Cv2.MeanStdDev(autocorr, out meanAuto, out stdAuto);

            return 
                $"Resampling_VarX={varX:F2}," +
                $"Resampling_VarY={varY:F2}," +
                $"Resampling_AutoMean={meanAuto.Val0:F4}," +
                $"Resampling_AutoStd={stdAuto.Val0:F4}";


        
        }


       
    }




}
