using System;
using System.IO;
using System.Linq;
using OpenCvSharp;
using OpenCvSharp.Detail;


namespace Function
{
    public static class Functions
    {
        public static (Mat color, Mat gray) ConvertImgColor(string ImagePath)
        {
            if (string.IsNullOrEmpty(ImagePath))
            {
                throw new InvalidOperationException("Image path not set.");
            }

            Mat imgColor = Cv2.ImRead(ImagePath, ImreadModes.Color);
            Mat imgGray = Cv2.ImRead(ImagePath, ImreadModes.Grayscale);

            if (imgColor.Empty() || imgGray.Empty())
            {
                throw new Exception("Failed to load Image.");
            }

            return (imgColor, imgGray);
        }

        private static Dictionary<string, object> ParseFeatures(string features)
        {
            var dict = new Dictionary<string, object>();

            if (string.IsNullOrEmpty(features))
            {
                return dict;
            }
            var pairs = features.Split(',');
            foreach (var pair in pairs)
            {
                var keyValue = pair.Contains('=') ? pair.Split('=') : pair.Split(':');
                if (keyValue.Length == 2)
                {
                    var key = keyValue[0].Trim();
                    var value = keyValue[1].Trim();

                    dict[key] = value;

                }
            }

            return dict;
        }


        public static Dictionary<string, object> SetDataFeatures(
            string remarks,
            string ela,
            string noise,
            string resamp
        )
        {
            var features = new Dictionary<string, object>
            {
                { "remarks", remarks}
            };

            var allParsed = new List<Dictionary<string, object>>
            {
                ParseFeatures(ela),
                ParseFeatures(noise),
                ParseFeatures(resamp)
            };

            foreach (var dict in allParsed)
            {
                foreach (var kvp in dict)
                {
                    features[kvp.Key] = kvp.Value;
                }
            }
            return features;
        }



        public static class TestResult
        {
            public static void Print(string file, string frequencyFeatures, double elapsed, double totalElapsed)
            {
                Console.WriteLine($"Processing: {file}");
                // Console.WriteLine($"Spatial: {spatialFeatures}");
                Console.WriteLine($"Frequency: {frequencyFeatures}");
                Console.WriteLine($"Time elapsed: {elapsed:0.000} seconds");
                Console.WriteLine($"Total elapsed so far: {totalElapsed:0.000} seconds");
                Console.WriteLine("-------------0------------");
            }
        }



    }





}







