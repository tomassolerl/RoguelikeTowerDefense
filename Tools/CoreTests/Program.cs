using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using System.Text.RegularExpressions;
using KingOfTheStreet.Core;

internal static class Program
{
    private static readonly string Root = typeof(Program).Assembly
        .GetCustomAttributes<AssemblyMetadataAttribute>().Single(a => a.Key == "RepoRoot").Value;

    private static readonly string Assets = Path.Combine(Root, "Assets", "KingOfTheStreet");

    private static int Main(string[] args)
    {
        if (args.Contains("--balance"))
        {
            Bots.Report(LoadGame, args.SkipWhile(a => a != "--balance").Skip(1).FirstOrDefault() ?? "");
            return 0;
        }

        if (args.Contains("--experience"))
        {
            Bots.ReportExperience(LoadGame);
            return 0;
        }

        if (args.Contains("--career"))
        {
            Bots.ReportCareer(LoadGame);
            return 0;
        }

        if (args.Contains("--maps"))
        {
            Bots.ReportMaps(LoadGame());
            return 0;
        }

        int failed = 0;
        MethodInfo[] tests = typeof(Tests).GetMethods(BindingFlags.Static | BindingFlags.Public);
        foreach (MethodInfo test in tests)
        {
            try
            {
                test.Invoke(null, null);
                Console.WriteLine("ok    " + test.Name);
            }
            catch (TargetInvocationException e)
            {
                failed++;
                Console.WriteLine("FAIL  " + test.Name + ": " + e.InnerException.Message);
            }
        }
        Console.WriteLine($"{tests.Length - failed} of {tests.Length} passed");
        return failed == 0 ? 0 : 1;
    }

    /// <summary>The same file that the game ships.</summary>
    public static GameData LoadGame() => Load<GameData>("Resources/Data/balance.json");

    public static T Load<T>(string path) => JsonSerializer.Deserialize<T>(
        File.ReadAllText(Path.Combine(Assets, path)), new JsonSerializerOptions { IncludeFields = true });

    public static bool HasSprite(string name)
    {
        string path = Path.Combine(Assets, "Resources", "Sprites", name + ".png");
        return File.Exists(path) && File.Exists(path + ".meta");
    }

    /// <summary>Every string in the Unity code that has the shape of a text code.</summary>
    public static IEnumerable<string> TextKeysInCode() =>
        Directory.GetFiles(Path.Combine(Assets, "Game"), "*.cs")
            .SelectMany(file => Regex.Matches(File.ReadAllText(file), "\"([a-z]+\\.[a-z_]+)\""))
            .Select(match => match.Groups[1].Value);

    /// <summary>The codes that the labels of the scene and of the prefabs have in the Inspector.</summary>
    public static IEnumerable<string> TextKeysInScene() =>
        new[] { "*.unity", "*.prefab" }
            .SelectMany(type => Directory.GetFiles(Assets, type, SearchOption.AllDirectories))
            // What a prefab placed in the scene changes is written in another way.
            .SelectMany(file => Regex.Matches(File.ReadAllText(file), @"(?:  code|propertyPath: code\s+value): ([a-z]+\.[a-z_]+)"))
            .Select(match => match.Groups[1].Value);
}
