using System;
using OpenCvSharp;

namespace Helper
{
    public static class ImageHelper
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

        
    }
}







