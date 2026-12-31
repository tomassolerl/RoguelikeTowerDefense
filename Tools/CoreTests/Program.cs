using System;
using System.Collections.Generic;
using System.Globalization;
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

        if (args.Contains("--new-cats"))
        {
            Bots.ReportNewCats(LoadWithNewCats, args.SkipWhile(a => a != "--new-cats").Skip(1).FirstOrDefault() ?? "",
                int.Parse(args.SkipWhile(a => a != "--runs").Skip(1).FirstOrDefault() ?? "100"));
            return 0;
        }

        if (args.Contains("--experience"))
        {
            // The cats that the player has not found cannot earn any.
            Bots.ReportExperience(LoadWithNewCats,
                args.SkipWhile(a => a != "--with-new-cats").Skip(1).FirstOrDefault() ?? "");
            return 0;
        }

        if (args.Contains("--bosses"))
        {
            Bots.ReportBosses(LoadGame, int.Parse(args.SkipWhile(a => a != "--runs").Skip(1).FirstOrDefault() ?? "400"),
                int.Parse(args.SkipWhile(a => a != "--phase").Skip(1).FirstOrDefault() ?? "1"),
                args.SkipWhile(a => a != "--only").Skip(1).FirstOrDefault() ?? "",
                int.Parse(args.SkipWhile(a => a != "--cats").Skip(1).FirstOrDefault() ?? "0"), args.Contains("--no-limit"));
            return 0;
        }

        if (args.Contains("--phases"))
        {
            Bots.ReportPhases(LoadGame, int.Parse(args.SkipWhile(a => a != "--runs").Skip(1).FirstOrDefault() ?? "200"),
                int.Parse(args.SkipWhile(a => a != "--phase").Skip(1).FirstOrDefault() ?? "0"));
            return 0;
        }

        if (args.Contains("--endless"))
        {
            Bots.ReportEndless(LoadGame, 100);
            return 0;
        }

        if (args.Contains("--career"))
        {
            Bots.ReportCareer(LoadGame);
            return 0;
        }

        if (args.Contains("--tutorial"))
        {
            Bots.ReportTutorial(LoadGame());
            return 0;
        }

        if (args.Contains("--maps"))
        {
            Bots.ReportMaps(LoadGame());
            return 0;
        }

        if (args.Contains("--motion"))
        {
            MotionPreview.Write(args.SkipWhile(a => a != "--motion").Skip(1).First());
            return 0;
        }

        if (args.Contains("--story"))
        {
            // Lines with a motion, its seconds and a moment. Design/Cinematicas/Fuentes/preview.js asks for them.
            StoryData story = LoadStory();
            foreach (string line in File.ReadLines(args.SkipWhile(a => a != "--story").Skip(1).First()))
            {
                string[] parts = line.Split(' ');
                StoryPose pose = story.Motion(parts[0]).At(float.Parse(parts[2], CultureInfo.InvariantCulture), float.Parse(parts[1], CultureInfo.InvariantCulture));
                Console.WriteLine(FormattableString.Invariant($"{pose.x} {pose.y} {pose.turn} {pose.scaleX} {pose.scaleY} {pose.alpha}"));
            }
            return 0;
        }

        int failed = 0;
        MethodInfo[] tests = typeof(Tests).GetMethods(BindingFlags.Static | BindingFlags.Public)
            .Where(m => m.Name.Contains(args.SkipWhile(a => a != "--only").Skip(1).FirstOrDefault() ?? "")).ToArray();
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

    /// <summary>The same, for a player who has already found every cat.</summary>
    public static GameData LoadWithNewCats()
    {
        GameData data = LoadGame();
        foreach (TroopData troop in data.troops)
            troop.unlockPhase = "";
        return data;
    }

    /// <summary>How the maps look, also as the game ships it.</summary>
    public static SceneryLooks LoadLooks() => Load<SceneryLooks>("Resources/Data/scenery.json");

    /// <summary>How the drawings bend, also as the game ships it.</summary>
    public static Movements LoadMovements() => Load<Movements>("Resources/Data/movement.json");

    /// <summary>The scenes of the story, also as the game ships them.</summary>
    public static StoryData LoadStory() => Load<StoryData>("Resources/Data/story.json");

    /// <summary>The prefab of one of them.</summary>
    public static string ReadStoryPage(string id) => File.ReadAllText(Path.Combine(Assets, "Resources", "Story", id + ".prefab"));

    public static string ReadCode(string name) => File.ReadAllText(Path.Combine(Assets, "Game", name + ".cs"));

    public static IEnumerable<string> SpriteGuids() =>
        Directory.GetFiles(Path.Combine(Assets, "Resources", "Sprites"), "*.png.meta", SearchOption.AllDirectories)
            .Select(file => Regex.Match(File.ReadAllText(file), @"guid: (\w+)").Groups[1].Value);

    public static T Load<T>(string path) => JsonSerializer.Deserialize<T>(
        File.ReadAllText(Path.Combine(Assets, path)), new JsonSerializerOptions { IncludeFields = true });

    /// <param name="prefab">Its folder and its name.</param>
    public static string ReadPrefab(string prefab) => File.ReadAllText(Path.Combine(Assets, "Prefabs", prefab + ".prefab"));

    public static bool HasSprite(string name)
    {
        string path = Path.Combine(Assets, "Resources", "Sprites", name + ".png");
        return File.Exists(path) && File.Exists(path + ".meta");
    }

    /// <summary>What the scene and the prefabs call a sprite.</summary>
    public static string GuidOf(string sprite) =>
        Regex.Match(File.ReadAllText(Path.Combine(Assets, "Resources", "Sprites", sprite + ".png.meta")), @"guid: (\w+)").Groups[1].Value;

    /// <summary>What the scene calls a sound. Empty if there is no such file.</summary>
    public static string GuidOfAudio(string sound)
    {
        string path = Path.Combine(Assets, "Resources", "Audio", sound + ".wav");
        return File.Exists(path) ? Regex.Match(File.ReadAllText(path + ".meta"), @"guid: (\w+)").Groups[1].Value : "";
    }

    /// <summary>The ids of the drawings that the Catalog of the scene has.</summary>
    public static HashSet<string> DrawingsInCatalog()
    {
        string list = File.ReadAllText(Path.Combine(Assets, "Scenes", "Main.unity")).Split("\n  drawings:\n")[1].Split("\n---")[0];
        return Regex.Matches(list, @"- id: (\w+)\s+sprite: \{fileID: 21300000,").Select(match => match.Groups[1].Value).ToHashSet();
    }

    /// <summary>What the scene and every prefab have, as Unity saves it.</summary>
    public static string SceneAndPrefabs() => string.Join("\n", new[] { "*.unity", "*.prefab" }
        .SelectMany(type => Directory.GetFiles(Assets, type, SearchOption.AllDirectories))
        .Select(File.ReadAllText));

    /// <summary>The entries of a list in a component of the scene or of a prefab.</summary>
    public static string[] ListInScene(string field) => Regex.Match(SceneAndPrefabs(), @"\n  " + field + @":\n((?:  - .*\n(?:    .*\n)*)+)")
        .Groups[1].Value.Split("\n").Where(line => line.StartsWith("  - ")).Select(line => line.Substring(4)).ToArray();

    /// <summary>The sprites of a folder that neither the scene nor the prefabs use.</summary>
    public static IEnumerable<string> UnusedSprites(string folder)
    {
        string used = SceneAndPrefabs();
        return Directory.GetFiles(Path.Combine(Assets, "Resources", "Sprites", folder), "*.png", SearchOption.AllDirectories)
            .Where(file => !used.Contains(Regex.Match(File.ReadAllText(file + ".meta"), @"guid: (\w+)").Groups[1].Value))
            .Select(Path.GetFileNameWithoutExtension);
    }

    /// <summary>The names of the buttons that sit in a Development object of the scene and do not come from that prefab.</summary>
    public static IEnumerable<string> DevelopmentButtonsWithout(string prefab)
    {
        string guid = Regex.Match(File.ReadAllText(Path.Combine(Assets, "Prefabs", "Interface", prefab + ".prefab.meta")), @"guid: (\w+)").Groups[1].Value;
        string[] parts = File.ReadAllText(Path.Combine(Assets, "Scenes", "Main.unity")).Split("\n--- ");
        var parents = parts.Where(p => p.Contains("\n  m_Name: Development\n"))
            .Select(p => Regex.Match(p, @"component: \{fileID: (\d+)\}").Groups[1].Value).ToHashSet();
        return parts.Where(p => parents.Contains(Regex.Match(p, @"m_TransformParent: \{fileID: (\d+)\}").Groups[1].Value))
            .Where(p => !Regex.IsMatch(p, @"m_SourcePrefab: .*guid: " + guid))
            .Select(p => Regex.Match(p, @"propertyPath: m_Name\s+value: (.*)").Groups[1].Value);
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
