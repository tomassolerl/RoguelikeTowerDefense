using System;
using System.Globalization;

namespace KingOfTheStreet.Core
{
    /// <summary>What the game and the server tell each other. Each question uses only some of it. See Server/src/index.js.</summary>
    [Serializable]
    public sealed class CloudMessage
    {
        public string name;
        public string tag;
        /// <summary>What the devices of the player use instead of the name and the tag once they are in. The player never sees it.</summary>
        public string key;
        /// <summary>The progress, as the game saves it.</summary>
        public string save;
        /// <summary>It goes up each time that the server saves, so a device knows whether what it last saw is still the last one.</summary>
        public int revision;
        /// <summary>Who saved it.</summary>
        public string device;
        /// <summary>Of the ranking: the first ones, in order.</summary>
        public RankedPlayer[] top;
        /// <summary>Of the ranking: that of the player, from 1. Zero if they are not in it.</summary>
        public int place;
        /// <summary>Of the ranking: how far the player has got, counting the waves of every phase and then those of the endless mode.</summary>
        public int waves;
        /// <summary>Of the ranking: see <see cref="RankingData.TotalOf"/>.</summary>
        public long points;
        /// <summary>Of the ranking: the number of the player if they do not say their name, or zero.</summary>
        public int anonymous;
        /// <summary>Of a run of an event: with the waves and the points, all that its <see cref="RunResult"/> has.</summary>
        public int money;
        /// <summary>Of a run of an event: the event.</summary>
        public int number;
        /// <summary>Of the events: the one that is open.</summary>
        public EventInfo @event;
        /// <summary>Of the events: the one before.</summary>
        public EventInfo last;
        /// <summary>Of the events: seconds until the next one. Zero if one is open, or if none is planned.</summary>
        public int next;
        /// <summary>Of the events: the looks that the player has won, by id.</summary>
        public string[] skins;

        /// <summary>Null if none is open.</summary>
        public EventInfo OpenEvent => EventInfo.IsReal(@event) ? @event : null;
        /// <summary>Null if there has been none.</summary>
        public EventInfo LastEvent => EventInfo.IsReal(last) ? last : null;
    }

    /// <summary>A cat that an event gives to everybody.</summary>
    [Serializable]
    public sealed class EventCat
    {
        public string id;
        /// <summary>The last upgrade that it gives of each branch, as in <see cref="UpgradeData.Id"/>. The ones before come with it.</summary>
        public string[] upgrades;
    }

    /// <summary>An event and how it goes.</summary>
    [Serializable]
    public sealed class EventInfo
    {
        /// <summary>From 1. Unity never leaves an object empty, so without an event this is zero.</summary>
        public int number;
        /// <summary>The look that the best ones win, by id.</summary>
        public string skin;
        /// <summary>Only of the one that is open: the run that everybody plays.</summary>
        public int seed;
        /// <summary>Only of the one that is open: the <see cref="RunData.generation"/> that its seed needs.</summary>
        public int generation;
        /// <summary>Only of the one that is open: what everybody plays with.</summary>
        public EventCat[] cats;
        /// <summary>Only of the one that is open: seconds until it ends.</summary>
        public int left;
        /// <summary>As in the ranking.</summary>
        public RankedPlayer[] top;
        public int place;
        public int waves;
        public long points;
        public int anonymous;

        internal static bool IsReal(EventInfo info) => info != null && info.number > 0;
    }

    [Serializable]
    public sealed class RankedPlayer
    {
        /// <summary>Without the tag. Empty if they do not say it.</summary>
        public string name;
        /// <summary>The number of whoever does not say their name, or zero.</summary>
        public int anonymous;
        /// <summary>Whether it is who asks.</summary>
        public bool you;
        public int waves;
        public long points;
    }

    /// <summary>
    /// Keeps the progress of this device and the one of the server the same. The device always has its own, and can play without
    /// a connection. It never chooses between two that have both changed: that is for the player.
    /// </summary>
    public sealed class CloudSync
    {
        /// <param name="answered">Gets the status of HTTP, or 0 without a connection, and what the server says. Never null.</param>
        public delegate void Sender(string path, CloudMessage question, Action<int, CloudMessage> answered);

        private const string NameKey = "cloud.name";
        private const string TagKey = "cloud.tag";
        private const string KeyKey = "cloud.key";
        private const string DeviceKey = "cloud.device";
        private const string RevisionKey = "cloud.revision";
        private const string SavedKey = "cloud.saved";
        private const string ErasedKey = "cloud.erased";

        private readonly Action<string, string> write;
        private readonly Sender send;
        private readonly string device;

        private string key;
        private int revision;
        /// <summary>What was the same here and in the server the last time, as <see cref="MarkOf"/> gives it.</summary>
        private string saved;
        /// <summary>Whether the server has been asked what it has. Until then nothing is sent, because it could be newer.</summary>
        private bool isChecked;
        private bool isBusy;
        /// <summary>Whether the player has erased their progress and the server may still have it.</summary>
        private bool isErased;
        /// <summary>Changes with the player, so that an answer about the one of before is not taken for one about this.</summary>
        private int turn;

        /// <param name="read">What this device keeps under a name. Null or empty if there is nothing.</param>
        /// <param name="newDevice">The name of this device if it has none yet: 32 digits from 0 to f.</param>
        public CloudSync(Func<string, string> read, Action<string, string> write, Sender send, string newDevice)
        {
            this.write = write;
            this.send = send;
            device = read(DeviceKey);
            if (string.IsNullOrEmpty(device))
                write(DeviceKey, device = newDevice);
            key = read(KeyKey);
            if (string.IsNullOrEmpty(key))
                key = null;
            else
                Name = PlayerName.Format(read(NameKey), read(TagKey));
            int.TryParse(read(RevisionKey), NumberStyles.None, CultureInfo.InvariantCulture, out revision);
            saved = read(SavedKey) ?? "";
            isErased = !string.IsNullOrEmpty(read(ErasedKey));
        }

        /// <summary>With its tag. Null until the player chooses one or gets in with theirs.</summary>
        public string Name { get; private set; }

        /// <summary>Whether the last question got no good answer.</summary>
        public bool IsOffline { get; private set; }

        /// <summary>A progress of another device that waits for <see cref="Take"/> or <see cref="KeepMine"/>. Null almost always.</summary>
        public CloudMessage Found { get; private set; }

        /// <summary>Whether the server has this same progress.</summary>
        public bool IsSaved(string local) => key != null && saved == MarkOf(local);

        /// <summary>Whether taking <see cref="Found"/> would lose something of this device.</summary>
        public bool IsConflict(string local, bool hasPlayed) => Found != null && hasPlayed && !IsSaved(local);

        /// <summary>Whether it waits for an answer.</summary>
        public bool IsBusy => isBusy;

        /// <summary>Whether the progress of this device is the last one of the player, so what the server gives can go into it.</summary>
        public bool IsUpToDate => key != null && isChecked && Found == null;

        /// <summary>
        /// The player has chosen to start from nothing, so what the server has must not come back, even if the game closes before it
        /// knows. What another device has saved meanwhile does come back.
        /// </summary>
        public void Erase()
        {
            if (key != null)
                write(ErasedKey, "1");
            isErased = key != null;
        }

        /// <summary>Who has got furthest. Anyone can ask, also without a name.</summary>
        /// <param name="answered">Gets the status: 200 if it is right.</param>
        public void AskRanking(Action<int, CloudMessage> answered) => send("/ranking", new CloudMessage { key = key }, answered);

        /// <summary>The event that is open, the one before and what the player has won. Anyone can ask, also without a name.</summary>
        /// <param name="answered">Gets the status: 200 if it is right.</param>
        public void AskEvents(Action<int, CloudMessage> answered) => send("/event", new CloudMessage { key = key }, answered);

        /// <summary>Only for whoever has a name. See <see cref="EventRuns"/>.</summary>
        internal void SendRun(int number, RunResult run, Action<int> answered) =>
            send("/event-run", new CloudMessage { key = key, number = number, waves = run.waves, points = run.points, money = run.money }, (status, _) => answered(status));

        /// <summary>Asks the server again what it has, in the next <see cref="Refresh"/>.</summary>
        public void Recheck() => isChecked = false;

        /// <summary>Does the next thing that is needed, if there is any. Call it now and then, and when something important is saved.</summary>
        /// <param name="local">The progress of this device.</param>
        /// <param name="hasPlayed">Whoever has not played has nothing that could be lost.</param>
        public void Refresh(string local, bool hasPlayed)
        {
            if (isBusy || Found != null || key == null)
                return;
            if (!isChecked)
                Ask("/load", new CloudMessage { key = key }, (status, answer) => Check(status, answer, local, hasPlayed));
            else if (!IsSaved(local))
                Ask("/save", new CloudMessage { key = key, save = local, device = device, revision = revision }, (status, answer) =>
                {
                    if (status == 200)
                        Keep(answer.revision, local);
                    // Another device has saved, or the server has lost it: asking what it has tells which.
                    else if (status == 409 || status == 404)
                        isChecked = false;
                });
        }

        private void Check(int status, CloudMessage answer, string local, bool hasPlayed)
        {
            if (status == 404)
            {
                // The server has lost the player, who has to choose a name again. Their progress is still here.
                Forget();
                return;
            }
            else if (status == 200)
            {
                bool isFromAnother = answer.revision != revision && answer.device != device;
                // Without having played, this device has lost its progress, or the player has deleted it. It does not count as a change.
                if (isFromAnother || !hasPlayed && !isErased && answer.save != local)
                {
                    Found = answer;
                    return;
                }
                revision = answer.revision;
                isChecked = true;
            }
            if (isChecked)
                Refresh(local, hasPlayed);
        }

        /// <summary>Makes a player with the progress of this device.</summary>
        /// <param name="answered">Gets the status: 201 if it is done, 422 if the name is not good, 409 if nobody else can have it.</param>
        public void Create(string name, string local, Action<int> answered)
        {
            int asked = turn;
            send("/new", new CloudMessage { name = name, save = local, device = device }, (status, answer) =>
            {
                if (asked != turn)
                    return;
                if (status == 201)
                    Enter(answer, local);
                answered(status);
            });
        }

        /// <summary>Asks for the progress of a player, without changing anything here. <see cref="Take"/> does it.</summary>
        /// <param name="answered">Gets the status: 200 if it is right, 404 if there is none, 423 if the name has had too many wrong tags today.</param>
        public void Look(string name, string tag, Action<int, CloudMessage> answered) => send("/join", new CloudMessage { name = name, tag = tag }, answered);

        /// <summary>From now on this device has what the server told, and is of that player.</summary>
        /// <param name="answer">It is <see cref="Found"/>, or what <see cref="Look"/> gave.</param>
        /// <param name="local">The same progress, as this device saves it.</param>
        public void Take(CloudMessage answer, string local) => Enter(answer, local);

        private void Enter(CloudMessage answer, string local)
        {
            turn++;
            isBusy = false;
            IsOffline = false;
            Found = null;
            key = answer.key;
            Name = PlayerName.Format(answer.name, answer.tag);
            write(NameKey, answer.name);
            write(TagKey, answer.tag);
            write(KeyKey, key);
            Keep(answer.revision, local);
        }

        private void Forget()
        {
            turn++;
            key = null;
            Name = null;
            saved = "";
            write(KeyKey, "");
            write(SavedKey, "");
        }

        /// <summary>Forgets <see cref="Found"/>: the next <see cref="Refresh"/> puts the progress of this device over it.</summary>
        public void KeepMine()
        {
            revision = Found.revision;
            saved = "";
            Found = null;
            isChecked = true;
        }

        /// <summary>What to send when the game may be about to close, without waiting for an answer. Null if there is nothing.</summary>
        public CloudMessage LastWord(string local) => key == null || !isChecked || Found != null || IsSaved(local)
            ? null
            : new CloudMessage { key = key, save = local, device = device, revision = revision };

        private void Keep(int newRevision, string local)
        {
            revision = newRevision;
            saved = MarkOf(local);
            isChecked = true;
            if (isErased)
                write(ErasedKey, "");
            isErased = false;
            write(RevisionKey, revision.ToString(CultureInfo.InvariantCulture));
            write(SavedKey, saved);
        }

        private void Ask(string path, CloudMessage question, Action<int, CloudMessage> answered)
        {
            isBusy = true;
            int asked = turn;
            send(path, question, (status, answer) =>
            {
                if (asked != turn)
                    return;
                isBusy = false;
                IsOffline = status != 200 && status != 404 && status != 409;
                answered(status, answer);
            });
        }

        /// <summary>A short text that changes with the long one: FNV-1a, of 64 bits.</summary>
        private static string MarkOf(string text)
        {
            unchecked
            {
                ulong mark = 14695981039346656037UL;
                foreach (char c in text)
                    mark = (mark ^ c) * 1099511628211UL;
                return mark.ToString("x16", CultureInfo.InvariantCulture);
            }
        }
    }
}
