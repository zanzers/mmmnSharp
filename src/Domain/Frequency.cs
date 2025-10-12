using System;
using OpenCvSharp;
using Function;


namespace Frequency;

public static class FrequencyDomain
{

    private static string ImagePath { get; set; } = string.Empty;
    private static string Origin { get; set; } = string.Empty;

    public static string FrequencyAnalyze(string path, string remarks)
    {

        ImagePath = path;
        Origin = remarks;

        var (imgColor, imgGray) = Function.Functions.ConvertImgColor(path);

        string cyclos = Cyclostationary(imgGray);

        return cyclos;
    }








    public static string Cyclostationary(Mat imgGray)
    {
        using var imgFloat = new Mat();
        imgGray.ConvertTo(imgFloat, MatType.CV_32F);


        var dft = new Mat();
        Cv2.Dft(imgFloat, dft, DftFlags.ComplexOutput);

        var planes = dft.Split();
        var mag = new Mat();
        Cv2.Magnitude(planes[0], planes[1], mag);
        Cv2.Add(mag, Scalar.All(1), mag);
        Cv2.Log(mag, mag);


        Cv2.Normalize(mag, mag, 0, 1, NormTypes.MinMax);

        //  Shifted correlations (periodicity check)
        double[] shifts = { 1, 2, 4 };
        List<double> shiftCorrs = new();
        foreach (int shift in shifts)
        {

            var rolled = Roll(mag, shift, 0);
            var corr = new Mat();
            Cv2.MatchTemplate(mag, rolled, corr, TemplateMatchModes.CCorrNormed);

            Cv2.MinMaxLoc(corr, out _, out double maxVal);
            shiftCorrs.Add(maxVal);
        }

        // 2. Radial energy profile
        Mat radialMask = Mat.Zeros(mag.Size(), MatType.CV_8UC1);
        int cx = mag.Cols / 2, cy = mag.Rows / 2;
        List<double> radialMeans = new();
        int maxRadius = Math.Min(cx, cy);

        for (int r = 5; r < maxRadius; r += 10)
        {
            radialMask.SetTo(0);
            Cv2.Circle(radialMask, new Point(cx, cy), r, Scalar.All(255), 1);
            Scalar meanVal = Cv2.Mean(mag, radialMask);
            radialMeans.Add(meanVal.Val0);
        }

        // 3. Angular energy profile
        List<double> angularMeans = new();
        int sectors = 8;
        for (int i = 0; i < sectors; i++)
        {
            double angleStart = i * (360.0 / sectors);
            double angleEnd = (i + 1) * (360.0 / sectors);

            Mat mask = Mat.Zeros(mag.Size(), MatType.CV_8UC1);
            Cv2.Ellipse(
                     mask,
                     new RotatedRect(new Point2f(cx, cy),
                         new Size2f(maxRadius * 2, maxRadius * 2),
                         (float)((angleStart + angleEnd) / 2)),
                     Scalar.All(255), -1);


            Scalar meanVal = Cv2.Mean(mag, mask);
            angularMeans.Add(meanVal.Val0);
        }

        // Stats: summarize features
        double meanShift = shiftCorrs.Average();
        double stdShift = Math.Sqrt(shiftCorrs.Select(v => Math.Pow(v - meanShift, 2)).Average());

        double meanRadial = radialMeans.Average();
        double stdRadial = Math.Sqrt(radialMeans.Select(v => Math.Pow(v - meanRadial, 2)).Average());

        double meanAngular = angularMeans.Average();
        double stdAngular = Math.Sqrt(angularMeans.Select(v => Math.Pow(v - meanAngular, 2)).Average());

        return $"ShiftCorrMean={meanShift:F4}, ShiftCorrStd={stdShift:F4}, " +
               $"RadialMean={meanRadial:F4}, RadialStd={stdRadial:F4}, " +
               $"AngularMean={meanAngular:F4}, AngularStd={stdAngular:F4}";
    }


    public static Mat Roll(Mat src, int shiftX, int shiftY)
    {
        Mat dst = Mat.Zeros(src.Size(), src.Type());

        int rows = src.Rows;
        int cols = src.Cols;

        int x = ((shiftX % cols) + cols) % cols;
        int y = ((shiftY % rows) + rows) % rows;

        // Split into 4 quadrants and rearrange
        Mat src1 = new Mat(src, new Rect(0, 0, cols - x, rows - y));
        Mat src2 = new Mat(src, new Rect(cols - x, 0, x, rows - y));
        Mat src3 = new Mat(src, new Rect(0, rows - y, cols - x, y));
        Mat src4 = new Mat(src, new Rect(cols - x, rows - y, x, y));

        src1.CopyTo(new Mat(dst, new Rect(x, y, cols - x, rows - y)));
        src2.CopyTo(new Mat(dst, new Rect(0, y, x, rows - y)));
        src3.CopyTo(new Mat(dst, new Rect(x, 0, cols - x, y)));
        src4.CopyTo(new Mat(dst, new Rect(0, 0, x, y)));

        return dst;
    }





}
