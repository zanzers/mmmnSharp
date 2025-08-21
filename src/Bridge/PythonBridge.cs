/*
using System;
using System.Diagnostics;
using OpenCvSharp;



namespace DOMAIN.CORE;

public class SpatialDomain
{
    public static string RunMessageTest()
    {

        var psi = new ProcessStartInfo
        {
            FileName = "python",
            Arguments = "bridge/bridge_test.py \"Hello from C#\"",
            RedirectStandardOutput = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };


        using (var process = Process.Start(psi))
        {
            using (var reader = process.StandardOutput)
            {
                string result = reader.ReadToEnd();
                return result.Trim();
            }
            ;
        }


    }

}




*/