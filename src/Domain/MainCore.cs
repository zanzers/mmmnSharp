using System;
using System.IO;
using System.Diagnostics;
using DOMAIN.CORE;

class Program
{
    static void Main(string[] args)
    {
        string datasetsFolder = "datasets/";

        if (!Directory.Exists(datasetsFolder))
        {
            Console.WriteLine($"Folder not found: {datasetsFolder}");
            return;
        }

        foreach (var subFolder in Directory.GetDirectories(datasetsFolder))
        {
            string folderName = new DirectoryInfo(subFolder).Name;  
            string[] imageFiles = Directory.GetFiles(subFolder);

            foreach (string path in imageFiles)
            {
                if (!path.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase) &&
                    !path.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase))
                    continue;

                Console.WriteLine($"Processing: {path}");
                var stopwatch = Stopwatch.StartNew();

                string result = SpatialDomain.SpatialAnalyze(path, folderName);

                stopwatch.Stop();
                Console.WriteLine(result);
                Console.WriteLine($"Time elapsed: {stopwatch.Elapsed.TotalSeconds:0.000} seconds");
                Console.WriteLine("-------------------------");
            }
        }
    }
}


// dotnet run --project src/DOMAIN.ConsoleTest
      


















