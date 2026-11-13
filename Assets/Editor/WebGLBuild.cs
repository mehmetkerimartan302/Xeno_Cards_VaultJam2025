using System.IO;
using System.IO.Compression;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

// Builds the itch.io browser version and zips it, ready to upload.
// Menu: Build > WebGL for itch.io   |   Batch: -executeMethod WebGLBuild.BuildForItch
public static class WebGLBuild
{
    const string OutputDir = "Builds/WebGL";
    const string ZipPath = "Builds/XenoCards_WebGL.zip";

    [MenuItem("Build/WebGL for itch.io")]
    public static void BuildForItch()
    {
        // itch.io serves files without Content-Encoding headers, so gzip needs the JS decompression fallback.
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
        PlayerSettings.WebGL.decompressionFallback = true;
        PlayerSettings.WebGL.dataCaching = true;
        PlayerSettings.WebGL.exceptionSupport = WebGLExceptionSupport.ExplicitlyThrownExceptionsOnly;
        PlayerSettings.defaultWebScreenWidth = 1280;
        PlayerSettings.defaultWebScreenHeight = 720;

        if (Directory.Exists(OutputDir)) Directory.Delete(OutputDir, true);

        var options = new BuildPlayerOptions
        {
            scenes = new[] { "Assets/Scenes/SampleScene.unity" },
            locationPathName = OutputDir,
            target = BuildTarget.WebGL,
            options = BuildOptions.None,
        };
        BuildReport report = BuildPipeline.BuildPlayer(options);
        bool ok = report.summary.result == BuildResult.Succeeded;
        Debug.Log("WebGL build: " + report.summary.result);

        if (ok)
        {
            CapPixelRatio(Path.Combine(OutputDir, "index.html"));
            Zip(OutputDir, ZipPath);
            Debug.Log("WebGL zip ready: " + Path.GetFullPath(ZipPath));
        }

        if (Application.isBatchMode)
            EditorApplication.Exit(ok ? 0 : 1);
    }

    // On 2x/3x screens the canvas would render 4-9x the pixels; 1.25 keeps it sharp enough and fast.
    static void CapPixelRatio(string indexPath)
    {
        string html = File.ReadAllText(indexPath);
        html = html.Replace("// config.devicePixelRatio = 1;", "config.devicePixelRatio = Math.min(window.devicePixelRatio || 1, 1.25);");
        File.WriteAllText(indexPath, html);
    }

    // ZipFile.CreateFromDirectory on .NET Framework writes '\' separators, which itch.io can't resolve.
    static void Zip(string sourceDir, string zipPath)
    {
        if (File.Exists(zipPath)) File.Delete(zipPath);
        using (ZipArchive zip = ZipFile.Open(zipPath, ZipArchiveMode.Create))
        {
            foreach (string file in Directory.GetFiles(sourceDir, "*", SearchOption.AllDirectories))
            {
                string entry = Path.GetRelativePath(sourceDir, file).Replace('\\', '/');
                zip.CreateEntryFromFile(file, entry, System.IO.Compression.CompressionLevel.Optimal);
            }
        }
    }
}
