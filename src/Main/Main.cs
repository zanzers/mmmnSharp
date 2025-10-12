using System;
using System.IO;
using System.Diagnostics;
using Spatial;
using Frequency;
using WriteExcel;




namespace MainApp;


public static class Mmmn
{
    public static string dataFolder = "datasets/";


    public static void Main(string[] args)
    {
       string inputPath = args.Length > 0 ? args[0] : dataFolder;
       Prep(inputPath);

    }


    public static void Prep(string path)
    {

        if (!Directory.Exists(path))
        {
            Console.WriteLine($"Folder not found: {path}");
            return;
        }

        dataFolder = path;
        foreach (var subFolder in Directory.GetDirectories(dataFolder))
        {
            string fname = new DirectoryInfo(subFolder).Name;
            string[] files = Directory.GetFiles(subFolder);
            Analyze(files, fname);
        }
    }

    private static void Analyze(string[] imgfiles, string fname)
    {
        foreach (string file in imgfiles)
        {
            if (!file.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase) &&
                !file.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase))
                continue;

            Console.WriteLine($"Processing: {file}");
            var stopwatch = Stopwatch.StartNew();

            // var spatialFeatures = SpatialDomain.SpatialAnalyze(file, fname);
            var frequencyFeatures = FrequencyDomain.FrequencyAnalyze(file, fname);
            // WriteExcel.FeatureExcelWriter.AppendFeatures(spatialFeatures);


            stopwatch.Stop();
            double elapsed = stopwatch.Elapsed.TotalSeconds;
            totalElapsedSeconds += elapsed;

            // Console.WriteLine($"Time elapsed: {stopwatch.Elapsed.TotalSeconds:0.000} seconds");
            // Console.WriteLine($"Total elapsed so far: {totalElapsedSeconds:0.000} seconds");
            // Console.WriteLine("-------------------------");       

            Function.Functions.TestResult.Print(file, frequencyFeatures, elapsed, totalElapsedSeconds);
        }
    }

    private static double totalElapsedSeconds = 0;

} 




// dotnet run --project src/main/main.csproj