using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

// Batchmode entry point for a browser build:
//   Unity -batchmode -quit -projectPath . -executeMethod WebGLBuilder.Build -logFile -
// Output goes to Builds/WebGL (outside Assets/, ignored by Unity's importer).
public static class WebGLBuilder
{
    const string OutputPath = "Builds/WebGL";

    [MenuItem("Build/WebGL (local play)")]
    public static void Build()
    {
        // Same scenes, same order as Build Settings: scenes are loaded by index.
        string[] scenes = EditorBuildSettings.scenes
            .Where(s => s.enabled)
            .Select(s => s.path)
            .ToArray();

        // A plain static file server (python -m http.server) sends no
        // Content-Encoding header, so gzip/brotli output would fail to load.
        // Build uncompressed and restore the project's settings afterwards.
        var previousCompression = PlayerSettings.WebGL.compressionFormat;
        var previousFallback = PlayerSettings.WebGL.decompressionFallback;
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
        PlayerSettings.WebGL.decompressionFallback = false;

        bool succeeded = false;
        try
        {
            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.WebGL)
                EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.WebGL, BuildTarget.WebGL);

            BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = OutputPath,
                target = BuildTarget.WebGL,
                options = BuildOptions.None,
            });

            BuildSummary summary = report.summary;
            succeeded = summary.result == BuildResult.Succeeded;
            if (succeeded)
                RenderAtCssResolution(Path.Combine(OutputPath, "index.html"));
            Debug.Log($"[WebGLBuilder] {summary.result}: {summary.totalSize / (1024 * 1024)} MB, " +
                      $"{summary.totalErrors} errors, {summary.totalTime}");
        }
        catch (Exception e)
        {
            Debug.LogException(e);
        }
        finally
        {
            PlayerSettings.WebGL.compressionFormat = previousCompression;
            PlayerSettings.WebGL.decompressionFallback = previousFallback;
        }

        if (Application.isBatchMode)
            EditorApplication.Exit(succeeded ? 0 : 1);
    }

    // The default template renders at window.devicePixelRatio, which is 2 on
    // Retina screens: four times the pixels for little visible gain, and the
    // biggest single cost in the browser. Render at CSS pixel size instead.
    static void RenderAtCssResolution(string indexPath)
    {
        const string anchor = "var script = document.createElement(\"script\");";
        const string setting = "config.devicePixelRatio = 1;\n\n      ";
        string html = File.ReadAllText(indexPath);
        // Incremental builds keep an unchanged index.html: patch it only once.
        if (html.Contains(setting + anchor))
            return;
        if (!html.Contains(anchor))
        {
            Debug.LogWarning("[WebGLBuilder] index.html template changed; devicePixelRatio not set");
            return;
        }
        html = html.Replace(anchor, setting + anchor);
        File.WriteAllText(indexPath, html);
    }
}
