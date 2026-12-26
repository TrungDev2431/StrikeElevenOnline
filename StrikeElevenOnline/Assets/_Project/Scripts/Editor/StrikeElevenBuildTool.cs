using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace StrikeEleven.Editor
{
    public static class StrikeElevenBuildTool
    {
        private const string ScenePath = "Assets/_Project/Scenes/Match5v5.unity";
        private const string WindowsOutputPath = "Builds/StrikeElevenOnline.exe";

        [MenuItem("StrikeEleven/Build Windows x64 Player")]
        public static void BuildWindows64Menu()
        {
            BuildWindows64Internal(exitOnComplete: false);
        }

        public static void BuildWindows64Batch()
        {
            BuildWindows64Internal(exitOnComplete: true);
        }

        private static void BuildWindows64Internal(bool exitOnComplete)
        {
            string fullOutput = Path.GetFullPath(WindowsOutputPath);
            string dir = Path.GetDirectoryName(fullOutput);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            PlayerSettings.runInBackground = true;
            var options = new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = WindowsOutputPath,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            BuildSummary summary = report.summary;

            Debug.Log($"[StrikeEleven][Build] Result={summary.result} Errors={summary.totalErrors} Warnings={summary.totalWarnings} SizeBytes={summary.totalSize} Output={fullOutput}");

            bool ok = summary.result == BuildResult.Succeeded && summary.totalErrors == 0 && File.Exists(fullOutput);
            if (exitOnComplete && Application.isBatchMode)
            {
                EditorApplication.Exit(ok ? 0 : 1);
            }
        }
    }
}
