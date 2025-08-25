using System;
using System.IO;
using System.Diagnostics;
using DOMAIN.CORE;



class Program
{
    static void Main(string[] args)
    {
        string folderPath = "datasets/0/";

        if (!Directory.Exists(folderPath))
        {
            Console.WriteLine($"Folder not found: {folderPath}");
            return;
        }

        string[] imageFiles = Directory.GetFiles(folderPath);

        foreach (string path in imageFiles)
        {
            if (!path.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase) &&
                !path.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase))
                continue;

            Console.WriteLine($"Processing: {path}");

            var stopwatch = Stopwatch.StartNew();  // Start timer
            string result = SpatialDomain.SpatialAnalyze(path);
            stopwatch.Stop();  // Stop timer

            Console.WriteLine(result);
            Console.WriteLine($"Time elapsed: {stopwatch.Elapsed.TotalSeconds:0.000} seconds");
            Console.WriteLine("-------------------------");
        }
    }
}


// PS C:\Users\Marcelo\Desktop\WorkStation\mmmnSharp>  dotnet run --project src/DOMAIN.ConsoleTest