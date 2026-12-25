using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.Compilation;
using UnityEngine;

namespace HZ.Editor
{
    // This editor-only polling interval deliberately survives entering Play mode.
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    [InitializeOnLoad]
    internal static class LocalEditorBridge
    {
        private const string DirectoryPath = "Library/HZEditorBridge";
        private const string RequestPath = DirectoryPath + "/request.txt";
        private const string ResponsePath = DirectoryPath + "/response.txt";
        private const string PlayerPath = "Builds/Foundation/Windows/H-Z-Game.exe";
        private static double nextCheck;

        static LocalEditorBridge()
        {
            EditorApplication.update += CheckRequest;
        }

        private static void CheckRequest()
        {
            if (EditorApplication.timeSinceStartup < nextCheck || EditorApplication.isCompiling ||
                EditorApplication.isUpdating || EditorApplication.isPlayingOrWillChangePlaymode)
                return;

            nextCheck = EditorApplication.timeSinceStartup + 1;
            if (!File.Exists(RequestPath))
                return;

            string command = "(invalid)";
            string result;
            try
            {
                using (var request = new StreamReader(RequestPath))
                {
                    char[] buffer = new char[64];
                    int count = request.ReadBlock(buffer, 0, buffer.Length);
                    if (count < buffer.Length)
                        command = new string(buffer, 0, count).Trim();
                }

                File.Delete(RequestPath);
                result = command switch
                {
                    "status" => Status(),
                    "build-windows" => BuildWindows(),
                    _ => "FAIL Unsupported command."
                };
            }
            catch (Exception exception)
            {
                result = $"FAIL {exception.GetType().Name}: {exception.Message}";
            }

            string pending = ResponsePath + ".tmp";
            File.WriteAllText(pending, $"{DateTime.UtcNow:O}\n{result}\n");
            if (File.Exists(ResponsePath))
                File.Replace(pending, ResponsePath, null);
            else
                File.Move(pending, ResponsePath);
        }

        private static string Status()
        {
            var assemblies = CompilationPipeline.GetAssemblies(AssembliesType.Player)
                .Select(assembly => assembly.name)
                .Where(name => name.StartsWith("HZ.", StringComparison.Ordinal))
                .OrderBy(name => name);
            return $"OK Unity={Application.unityVersion} Target={EditorUserBuildSettings.activeBuildTarget}\n" +
                $"PlayerAssemblies={string.Join(",", assemblies)}\n" +
                $"WindowsAPIs={string.Join(",", PlayerSettings.GetGraphicsAPIs(BuildTarget.StandaloneWindows64))}";
        }

        private static string BuildWindows()
        {
            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.StandaloneWindows64 ||
                EditorUserBuildSettings.standaloneBuildSubtarget != StandaloneBuildSubtarget.Player)
                return "FAIL Select the Windows x64 client build target first.";

            var scenes = EditorBuildSettings.scenes.Where(scene => scene.enabled).Select(scene => scene.path).ToArray();
            if (scenes.Length == 0)
                return "FAIL No enabled build scenes.";

            Directory.CreateDirectory(Path.GetDirectoryName(PlayerPath));
            BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = scenes,
                target = BuildTarget.StandaloneWindows64,
                subtarget = (int)StandaloneBuildSubtarget.Player,
                locationPathName = PlayerPath,
                options = BuildOptions.None
            });
            BuildSummary summary = report.summary;
            string state = summary.result == BuildResult.Succeeded ? "OK" : "FAIL";
            var diagnostics = report.steps.SelectMany(step => step.messages)
                .Where(message => message.type == LogType.Warning || message.type == LogType.Error)
                .Select(message => message.content).Distinct().Take(10);
            return $"{state} {summary.result} Errors={summary.totalErrors} Warnings={summary.totalWarnings} Bytes={summary.totalSize} Path={PlayerPath}\n" +
                string.Join("\n", diagnostics);
        }
    }
}
