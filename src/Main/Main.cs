using System;
using System.IO;
using System.Diagnostics;
using Spatial;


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

            string result = SpatialDomain.SpatialAnalyze(file, fname);

            stopwatch.Stop();
            Console.WriteLine(result);
            Console.WriteLine($"Time elapsed: {stopwatch.Elapsed.TotalSeconds:0.000} seconds");
            Console.WriteLine("-------------------------");            
        }
    }
} 