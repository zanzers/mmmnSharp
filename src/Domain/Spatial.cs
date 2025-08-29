using System;
using OpenCvSharp;
using Function;


namespace Spatial;

public static class SpatialDomain
{
    public static string ImagePath { get; set; } = string.Empty;
    public static string Origin { get; set; } = string.Empty;
    private static string tempjpeg = System.IO.Path.GetTempFileName() + ".jpg";


    public static Dictionary<string, object> SpatialAnalyze(string path, string remarks)
    {

        ImagePath = path;
        Origin = remarks;

        var (imgColor, imgGray) = Function.Functions.ConvertImgColor(path);

        string ela = Ela(imgColor);
        string noise = Noise(imgGray);
        string resamp = Resampling(imgGray);
       

        return Function.Functions.SetDataFeatures(remarks, ela, noise, resamp);
    }


    private static string Ela(Mat imgColor)
    {


        Cv2.ImWrite(tempjpeg, imgColor, new int[] { (int)ImwriteFlags.JpegQuality, 90 });
        using var compressed = Cv2.ImRead(tempjpeg, ImreadModes.Color);

        using var diff = new Mat();
        Cv2.Absdiff(imgColor, compressed, diff);

        Scalar mean = Cv2.Mean(diff);

        return 
            $"ELA_Val0={mean.Val0:0.00},ELA_Val1={mean.Val1:0.00},ELA_Val2={mean.Val2:0.00}";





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

        return $"Gaussian Variance (σ²):{gaussianvariance:0.00},Poisson VMR (σ²/μ):{possionVMR:0.00},Speckle Ratio (σ²/μ²):{speckleRation:0.00}Salt & Pepper Ratio:{saltPepperRatio:P2}";
        


    }
        private static string Resampling(Mat imgGray)
        {
            // Convert to float and get gradients
            Mat imgFloat = new Mat();
            imgGray.ConvertTo(imgFloat, MatType.CV_32F);

            Mat diffX = new Mat();
            Mat diffY = new Mat();
            Cv2.Sobel(imgFloat, diffX, MatType.CV_32F, 1, 0, 3);
            Cv2.Sobel(imgFloat, diffY, MatType.CV_32F, 0, 1, 3);

            Scalar meanX, stddevX, meanY, stddevY;
            Cv2.MeanStdDev(diffX, out meanX, out stddevX);
            Cv2.MeanStdDev(diffY, out meanY, out stddevY);

            double varX = stddevX.Val0 * stddevX.Val0;
            double varY = stddevY.Val0 * stddevY.Val0;

            // Instead of full size, take a smaller window for autocorrelation
            int winSize = diffX.Rows / 4; // quarter size (tunable)
            int winSizeCols = diffX.Cols / 4;

            Mat template = new Mat(diffX, new Rect(0, 0, winSizeCols, winSize));

            var result = new Dictionary<string, (double mean, double std)>();

            foreach (var mode in new[] {
                TemplateMatchModes.CCorrNormed,
                TemplateMatchModes.CCoeffNormed,
                TemplateMatchModes.SqDiffNormed
            })
            {
                using var autocorr = new Mat();
                Cv2.MatchTemplate(diffX, template, autocorr, mode);

                Cv2.MeanStdDev(autocorr, out Scalar meanAuto, out Scalar stdAuto);
                result[mode.ToString()] = (meanAuto.Val0, stdAuto.Val0);

                Console.WriteLine($"{mode}: Mean={meanAuto.Val0:F6}, Std={stdAuto.Val0:F6}, Size={autocorr.Rows}x{autocorr.Cols}");
            }

            var ccorr  = result["CCorrNormed"];
            var ccoeff = result["CCoeffNormed"];
            var sqdiff = result["SqDiffNormed"];

            return
                $"Resampling_VarX={varX:F2}," +
                $"Resampling_VarY={varY:F2}," +
                $"CCorrNormed_Mean={ccorr.mean:F4}, CCorrNormed_Std={ccorr.std:F4}," +
                $"CCoeffNormed_Mean={ccoeff.mean:F4}, CCoeffNormed_Std={ccoeff.std:F4}," +
                $"SqDiffNormed_Mean={sqdiff.mean:F4}, SqDiffNormed_Std={sqdiff.std:F4}";
        }




}
