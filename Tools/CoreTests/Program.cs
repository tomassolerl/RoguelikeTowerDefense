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

    public static readonly string Assets = Path.Combine(Root, "Assets", "KingOfTheStreet");

    private static int Main(string[] args)
    {
        if (args.Contains("--balance"))
        {
            Bots.Report(LoadGame, args.SkipWhile(a => a != "--balance").Skip(1).FirstOrDefault() ?? "");
            return 0;
        }

        if (args.Contains("--server"))
        {
            CloudTests.RunAgainst(args.SkipWhile(a => a != "--server").Skip(1).First());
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

        if (args.Contains("--ranking"))
        {
            Bots.ReportRanking(LoadGame, int.Parse(args.SkipWhile(a => a != "--runs").Skip(1).FirstOrDefault() ?? "40"));
            return 0;
        }

        if (args.Contains("--event"))
        {
            string cats = args.SkipWhile(a => a != "--event").Skip(1).First();
            if (args.Contains("--find"))
                Bots.FindEventSeeds(LoadGame, cats, int.Parse(args.SkipWhile(a => a != "--find").Skip(1).First()));
            else
                Bots.ReportEvent(LoadGame, cats, int.Parse(args.SkipWhile(a => a != "--runs").Skip(1).FirstOrDefault() ?? "100"),
                    int.Parse(args.SkipWhile(a => a != "--seed").Skip(1).FirstOrDefault() ?? "0"));
            return 0;
        }

        if (args.Contains("--limits"))
        {
            File.WriteAllText(Path.Combine(Root, "Server", "src", "limits.js"), Limits.Write(LoadGame()));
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

    /// <summary>The characters of a TrueType font, from the formats 4 and 12 of its cmap table.</summary>
    public static HashSet<int> CharactersOf(string font)
    {
        byte[] b = File.ReadAllBytes(Path.Combine(Assets, font));
        int U16(int at) => b[at] << 8 | b[at + 1];
        int U32(int at) => U16(at) << 16 | U16(at + 2);
        int cmap = Enumerable.Range(0, U16(4)).Select(i => 12 + i * 16)
            .Where(at => System.Text.Encoding.ASCII.GetString(b, at, 4) == "cmap").Select(at => U32(at + 8)).Single();
        var found = new HashSet<int>();
        for (int i = 0; i < U16(cmap + 2); i++)
        {
            int table = cmap + U32(cmap + 4 + i * 8 + 4);
            if (U16(table) == 12)
                for (int group = table + 16, last = group + U32(table + 12) * 12; group < last; group += 12)
                    found.UnionWith(Enumerable.Range(U32(group), U32(group + 4) - U32(group) + 1));
            if (U16(table) != 4)
                continue;
            int size = U16(table + 6);
            for (int s = 0; s < size; s += 2)
            {
                int end = U16(table + 14 + s), start = U16(table + 16 + size + s);
                int delta = U16(table + 16 + size * 2 + s), at = table + 16 + size * 3 + s, offset = U16(at);
                for (int c = start; c <= end && c < 0xFFFF; c++)
                {
                    int glyph = offset == 0 ? c : U16(at + offset + (c - start) * 2);
                    if (glyph != 0 && (glyph + delta & 0xFFFF) != 0)
                        found.Add(c);
                }
            }
        }
        return found;
    }

    /// <summary>The labels of the scene and of the prefabs that would keep the same font in every language.</summary>
    public static IEnumerable<string> LabelsWithoutLanguageFont()
    {
        string GuidOf(string file) => Regex.Match(File.ReadAllText(Path.Combine(Assets, file + ".meta")), @"guid: (\w+)").Groups[1].Value;
        string ObjectOf(string part) => Regex.Match(part, @"m_GameObject: \{fileID: (\d+)\}").Groups[1].Value;
        string script = GuidOf("Game/LanguageFont.cs"), lilita = GuidOf("Fonts/LilitaOne-Regular.ttf");
        foreach (string file in new[] { "*.unity", "*.prefab" }.SelectMany(type => Directory.GetFiles(Assets, type, SearchOption.AllDirectories)))
        {
            string[] parts = File.ReadAllText(file).Split("\n--- ");
            Dictionary<string, bool> titles = parts.Where(p => p.Contains(script)).ToDictionary(ObjectOf, p => p.Contains("\n  isTitle: 1"));
            foreach (string label in parts.Where(p => p.Contains("\n  m_FontData:")))
                if (!titles.TryGetValue(ObjectOf(label), out bool isTitle) || isTitle != label.Contains(lilita))
                    yield return Path.GetFileName(file) + ":" + ObjectOf(label);
        }
    }

    /// <summary>The objects that are in the list of children of a parent which is not theirs, or in two: Unity may hang them from the wrong one.</summary>
    public static IEnumerable<string> ObjectsWithWrongParent()
    {
        foreach (string file in new[] { "*.unity", "*.prefab" }.SelectMany(type => Directory.GetFiles(Assets, type, SearchOption.AllDirectories)))
        {
            // What a prefab placed in the scene brings is "stripped", and does not say its parent.
            var parts = Regex.Split(File.ReadAllText(file), @"\r?\n--- ").Select(part => (id: Regex.Match(part, @"^!u!(?:4|224) &(-?\d+)\r?\n").Groups[1].Value, part)).Where(p => p.id != "").ToList();
            Dictionary<string, string> parents = parts.ToDictionary(p => p.id, p => Regex.Match(p.part, @"m_Father: \{fileID: (-?\d+)\}").Groups[1].Value);
            var children = parts.SelectMany(p => Regex.Matches(p.part, @"\n  - \{fileID: (-?\d+)\}").Select(match => (parent: p.id, id: match.Groups[1].Value))).ToList();
            foreach (var same in children.GroupBy(child => child.id))
                if (same.Count() > 1 || parents.TryGetValue(same.Key, out string parent) && parent != same.First().parent)
                    yield return Path.GetFileName(file) + ":" + same.Key;
            foreach (string lost in parents.Where(p => p.Value != "0" && parents.ContainsKey(p.Value)).Select(p => p.Key).Except(children.Select(child => child.id)))
                yield return Path.GetFileName(file) + ":" + lost;
        }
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
