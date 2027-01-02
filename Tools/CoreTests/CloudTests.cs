using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using KingOfTheStreet.Core;

/// <summary>
/// Several devices that share a progress. They run with a server of pretend, in the usual tests, or with the real one, with
/// --server and its address.
/// </summary>
internal static class CloudTests
{
    private static readonly JsonSerializerOptions Options = new JsonSerializerOptions { IncludeFields = true };

    public static string TextOf(Progress progress) => JsonSerializer.Serialize(progress.ToFile(), Options);
    public static ProgressFile FileOf(string text) => JsonSerializer.Deserialize<ProgressFile>(text, Options);

    private sealed class Device
    {
        private readonly Dictionary<string, string> kept = new Dictionary<string, string>();
        private readonly string id = Guid.NewGuid().ToString("N");
        private readonly CloudSync.Sender send;
        public bool IsOffline;
        public string Progress = Empty;
        public CloudSync Cloud;

        public Device(CloudSync.Sender send)
        {
            this.send = send;
            Open();
        }

        /// <summary>Closes the game and opens it again.</summary>
        public void Open() => Cloud = new CloudSync(k => kept.TryGetValue(k, out string v) ? v : null, (k, v) => kept[k] = v, Send, id);

        /// <summary>As an iPhone when its browser closes.</summary>
        public void ForgetAll()
        {
            kept.Clear();
            Progress = Empty;
            Open();
        }

        private void Send(string path, CloudMessage question, Action<int, CloudMessage> answered)
        {
            if (IsOffline)
                answered(0, new CloudMessage());
            else
                send(path, question, answered);
        }

        public bool HasPlayed => Progress != Empty;
        public void Refresh() => Cloud.Refresh(Progress, HasPlayed);
        public bool IsSaved => Cloud.IsSaved(Progress);
        public bool IsConflict => Cloud.IsConflict(Progress, HasPlayed);

        public void Play(int wins)
        {
            Progress = Save(wins);
            Refresh();
        }

        public void Take(CloudMessage answer)
        {
            Progress = answer.save;
            Cloud.Take(answer, Progress);
        }

        public void Create(string name)
        {
            int got = 0;
            Cloud.Create(name, Progress, status => got = status);
            Is(201, got, "a new player");
        }

        public void Join(string player)
        {
            True(PlayerName.TryRead(player, out string name, out string tag), player);
            CloudMessage found = null;
            Cloud.Look(name, tag, (status, answer) => found = status == 200 ? answer : null);
            True(found != null, "the player is found");
            Take(found);
        }
    }

    private static string Save(int wins) => JsonSerializer.Serialize(new ProgressFile { version = 9, troops = new TroopProgress[0], wins = wins }, Options);
    private static readonly string Empty = Save(0);

    private static void True(bool isTrue, string what)
    {
        if (!isTrue)
            throw new Exception(what);
    }

    private static void Is<T>(T expected, T got, string what) => True(Equals(expected, got), $"{what}: expected {expected}, got {got}");

    public static void Run(CloudSync.Sender send)
    {
        var pc = new Device(send);
        pc.Play(1);
        True(pc.Cloud.Name == null && !pc.IsSaved, "nothing is sent without a player");
        pc.Create("Tomasín");
        True(pc.Cloud.Name.StartsWith("Tomasín#") && pc.IsSaved, "what they had is saved with their name");
        string player = pc.Cloud.Name;
        pc.Play(2);
        True(pc.IsSaved, "what they play later too");

        var phone = new Device(send);
        phone.Join(player.ToLowerInvariant());
        Is(Save(2), phone.Progress, "the phone has the same");
        Is(player, phone.Cloud.Name, "with the name as they wrote it first");
        phone.Play(3);
        True(phone.IsSaved, "the phone saves");

        // The computer had not changed.
        pc.Open();
        pc.Refresh();
        True(pc.Cloud.Found != null && !pc.IsConflict, "the computer finds what the phone saved, and nothing is lost");
        pc.Take(pc.Cloud.Found);
        Is(Save(3), pc.Progress, "the computer goes on from the phone");
        True(pc.IsSaved, "and has nothing to send");

        // Both change, without having seen each other.
        pc.IsOffline = true;
        pc.Play(10);
        True(pc.Cloud.IsOffline && !pc.IsSaved, "without a connection it stays here");
        phone.Play(4);
        pc.IsOffline = false;
        pc.Refresh();
        pc.Refresh();
        True(pc.IsConflict, "both have changed");
        Is(Save(4), pc.Cloud.Found.save, "and the one of the phone is not covered");
        pc.Refresh();
        True(pc.IsConflict, "it waits for the player");
        pc.Cloud.KeepMine();
        pc.Refresh();
        True(pc.IsSaved, "the player keeps the one of the computer");
        phone.Open();
        phone.Refresh();
        Is(Save(10), phone.Cloud.Found.save, "and the phone finds it");
        phone.Take(phone.Cloud.Found);

        // The answer to a save does not arrive.
        phone.Progress = Save(11);
        send("/save", phone.Cloud.LastWord(phone.Progress), (status, answer) => Is(200, status, "the last word"));
        phone.Open();
        phone.Refresh();
        True(phone.Cloud.Found == null && phone.IsSaved, "what this same device saved is no conflict");
        True(phone.Cloud.LastWord(phone.Progress) == null, "nothing to say");

        phone.ForgetAll();
        phone.Refresh();
        True(phone.Cloud.Name == null, "the phone forgets everything");
        phone.Join(player);
        Is(Save(11), phone.Progress, "and the name brings it back");

        // Someone deletes the progress of the computer, but not what it knows of the player.
        pc.Progress = Empty;
        pc.Open();
        pc.Refresh();
        True(pc.Cloud.Found != null && !pc.IsConflict, "an empty one never covers the one of the server");
        pc.Take(pc.Cloud.Found);

        // The player erases everything, and closes the game before the server knows.
        pc.IsOffline = true;
        pc.Progress = Empty;
        pc.Cloud.Erase();
        pc.Refresh();
        pc.IsOffline = false;
        pc.Open();
        pc.Refresh();
        True(pc.Cloud.Found == null && pc.IsSaved, "what the player has erased does not come back");
        phone.Open();
        phone.Refresh();
        Is(Empty, phone.Cloud.Found.save, "and the phone finds it erased");
        phone.Take(phone.Cloud.Found);
        phone.Play(5);
        pc.Cloud.Erase();
        pc.Open();
        pc.Refresh();
        Is(Save(5), pc.Cloud.Found.save, "what another device has played meanwhile is not lost");

        Is(404, Status(send, "/load", new CloudMessage { key = new string('0', 32) }), "a player that the server does not have");
    }

    /// <summary>Needs a server with an event open: npm run dev:event.</summary>
    private static void RunEvent(CloudSync.Sender send)
    {
        CloudMessage Ask(Device device)
        {
            CloudMessage got = null;
            device.Cloud.AskEvents((status, answer) => got = status == 200 ? answer : null);
            True(got != null, "the events");
            return got;
        }
        var kept = new Dictionary<string, string>();
        var pc = new Device(send);
        EventInfo open = Ask(pc).OpenEvent;
        True(open != null && open.seed > 0 && open.left > 0 && open.place == 0, "one is open, also for whoever has no name");
        pc.Create("Evento de prueba");
        var runs = new EventRuns(pc.Cloud, k => kept.TryGetValue(k, out string v) ? v : null, (k, v) => kept[k] = v, Program.LoadGame().ranking);
        runs.Add(open.number, new RunResult { waves = 3, points = 50, money = 100 });
        runs.Refresh();
        True(!runs.IsPending, "the run arrives");
        open = Ask(pc).OpenEvent;
        True(open.place > 0 && open.anonymous > 0, "the player is there, without their name");
        Is(3, open.waves, "its waves");
        Is(50L * 3 + 100 * 25, open.points, "its points");
        runs.Add(open.number, new RunResult { waves = 4, points = 60, money = 90 });
        runs.Refresh();
        Is(4, Ask(pc).OpenEvent.waves, "the best one");
        Is(0, Ask(pc).skins.Length, "nothing is won until it ends");
        Console.WriteLine("The event works.");
    }

    private static int Status(CloudSync.Sender send, string path, CloudMessage question)
    {
        int got = -1;
        send(path, question, (status, answer) => got = status);
        return got;
    }

    public static void RunAgainst(string address)
    {
        using var client = new HttpClient();
        int asked = 0;
        void Send(string path, CloudMessage question, Action<int, CloudMessage> answered)
        {
            asked++;
            using HttpResponseMessage response = client.PostAsync(address + path, new StringContent(JsonSerializer.Serialize(question, Options))).Result;
            answered((int)response.StatusCode, JsonSerializer.Deserialize<CloudMessage>(response.Content.ReadAsStringAsync().Result, Options));
        }

        Run(Send);
        // Never in the real one, where it would compete with the players.
        if (new Uri(address).IsLoopback)
            RunEvent(Send);
        Console.WriteLine("The server works: " + asked + " questions.");
    }

    /// <summary>The same rules as Server/src/index.js, in short.</summary>
    public sealed class FakeServer
    {
        private readonly List<CloudMessage> players = new List<CloudMessage>();

        public void Send(string path, CloudMessage question, Action<int, CloudMessage> answered)
        {
            CloudMessage player = path == "/join"
                ? players.FirstOrDefault(p => string.Equals(p.name, question.name, StringComparison.OrdinalIgnoreCase) && p.tag == question.tag)
                : players.FirstOrDefault(p => p.key == question.key);
            if (path == "/new")
            {
                player = new CloudMessage { name = question.name, tag = "4YN", key = Guid.NewGuid().ToString("N"), save = question.save, revision = 1, device = question.device };
                players.Add(player);
                answered(201, Copy(player));
            }
            else if (player == null)
                answered(404, new CloudMessage());
            else if (path != "/save")
                answered(200, Copy(player));
            else if (player.device != question.device && player.revision != question.revision)
                answered(409, new CloudMessage());
            else
            {
                player.save = question.save;
                player.device = question.device;
                answered(200, new CloudMessage { revision = ++player.revision });
            }
        }

        private static CloudMessage Copy(CloudMessage m) =>
            new CloudMessage { name = m.name, tag = m.tag, key = m.key, save = m.save, revision = m.revision, device = m.device };
    }
}
