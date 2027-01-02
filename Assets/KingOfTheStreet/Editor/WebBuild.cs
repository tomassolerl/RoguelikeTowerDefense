using System;
using System.IO;
using System.IO.Compression;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace KingOfTheStreet.Editor
{
    /// <summary>
    /// Builds the web version in Builds/Web, and next to it the zip that itch.io takes. It is in the menu of the editor, and can
    /// also be run without opening it: Unity -batchmode -quit -projectPath . -buildTarget WebGL -executeMethod KingOfTheStreet.Editor.WebBuild.Build
    /// </summary>
    public static class WebBuild
    {
        private const string Folder = "Builds/Web";
        private const string Zip = "Builds/king-of-the-street-web.zip";

        [MenuItem("King of the Street/Build web version")]
        public static void Build() => Build(Folder, Zip);

        /// <param name="defines">Only for this build: they do not stay in the project.</param>
        internal static void Build(string folder, string zipPath, params string[] defines)
        {
            // Phones can use this format as it is, with a quarter of the memory or less. Computers unpack it, and have room for it.
            EditorUserBuildSettings.webGLBuildSubtarget = WebGLTextureSubtarget.ASTC;

            if (Directory.Exists(folder))
                Directory.Delete(folder, true);
            BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = Array.ConvertAll(Array.FindAll(EditorBuildSettings.scenes, s => s.enabled), s => s.path),
                locationPathName = folder,
                target = BuildTarget.WebGL,
                options = BuildOptions.None,
                extraScriptingDefines = defines
            });
            if (report.summary.result != BuildResult.Succeeded)
                // Without the editor, it also makes Unity end with an error.
                throw new Exception("The web build has failed: " + report.summary.result);

            File.Delete(zipPath);
            // By hand, because in some versions the one of .NET writes the folders with the bar of Windows, and itch.io does not find them.
            using (ZipArchive zip = ZipFile.Open(zipPath, ZipArchiveMode.Create))
                foreach (string file in Directory.GetFiles(folder, "*", SearchOption.AllDirectories))
                    zip.CreateEntryFromFile(file, file.Substring(folder.Length + 1).Replace('\\', '/'), System.IO.Compression.CompressionLevel.Optimal);
            Debug.Log($"Web version ready: {zipPath}, {new FileInfo(zipPath).Length / 1048576f:0.0} MB");
        }
    }
}
