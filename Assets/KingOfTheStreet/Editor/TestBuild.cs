using System;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace KingOfTheStreet.Editor
{
    /// <summary>
    /// The game to test a version before it is public: with the part of the server for it, a progress apart and the version in yellow. Everything is
    /// under KING_TEST_BUILD, which only these builds have, so the others cannot carry any of it.
    /// </summary>
    public static class TestBuild
    {
        private const string Define = "KING_TEST_BUILD";

        [MenuItem("King of the Street/Build web test version")]
        public static void Web() => WebBuild.Build("Builds/WebTest", "Builds/king-of-the-street-web-test.zip", Define);

        [MenuItem("King of the Street/Build Windows test version")]
        public static void Windows()
        {
            BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = Array.ConvertAll(Array.FindAll(EditorBuildSettings.scenes, s => s.enabled), s => s.path),
                locationPathName = "Builds/WindowsTest/King of the Street.exe",
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None,
                extraScriptingDefines = new[] { Define }
            });
            if (report.summary.result != BuildResult.Succeeded)
                throw new Exception("The Windows test build has failed: " + report.summary.result);
            Debug.Log("Windows test version ready: Builds/WindowsTest");
        }
    }
}
