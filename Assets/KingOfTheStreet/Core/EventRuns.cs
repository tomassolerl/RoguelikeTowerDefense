using System;
using System.Globalization;

namespace KingOfTheStreet.Core
{
    /// <summary>
    /// Takes the best run of the player in an event to the server. This device keeps it until the server has it, so that playing
    /// without a connection, or closing the game, does not lose it.
    /// </summary>
    public sealed class EventRuns
    {
        private const string BestKey = "event.best";

        private readonly CloudSync cloud;
        private readonly Action<string, string> write;
        private readonly RankingData ranking;

        private string player;
        private int number;
        private RunResult best;
        private bool isSent;
        private bool isBusy;

        /// <param name="read">What this device keeps under a name. Null or empty if there is nothing.</param>
        public EventRuns(CloudSync cloud, Func<string, string> read, Action<string, string> write, RankingData ranking)
        {
            this.cloud = cloud;
            this.write = write;
            this.ranking = ranking;
            // The name of the player has spaces, but not this.
            string[] parts = (read(BestKey) ?? "").Split('|');
            if (parts.Length != 6 || !TryNumber(parts[0], out int savedNumber) || !TryNumber(parts[1], out int waves) ||
                !TryNumber(parts[2], out int points) || !TryNumber(parts[3], out int money))
                return;
            number = savedNumber;
            best = new RunResult { waves = waves, points = points, money = money };
            isSent = parts[4] == "1";
            player = parts[5];
        }

        private static bool TryNumber(string text, out int value) => int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out value);

        /// <summary>Whether the server still lacks it.</summary>
        public bool IsPending => best != null && !isSent && player == cloud.Name && cloud.Name != null;

        /// <summary>Whether it waits for an answer.</summary>
        public bool IsBusy => isBusy;

        /// <summary>Whether this player has played in an event here.</summary>
        public bool HasPlayed => best != null && player == cloud.Name;

        /// <summary>Call it as often as needed: a run worth less than the best one changes nothing.</summary>
        /// <param name="run">Null for none.</param>
        public void Add(int eventNumber, RunResult run)
        {
            if (run == null || run.waves <= 0 || cloud.Name == null)
                return;
            if (best != null && number == eventNumber && player == cloud.Name && ranking.ScoreOf(run) <= ranking.ScoreOf(best))
                return;
            number = eventNumber;
            player = cloud.Name;
            best = run;
            isSent = false;
            Keep();
        }

        /// <summary>Sends it, if the server lacks it. Call it now and then.</summary>
        /// <param name="answered">Null if nobody waits for it. It comes even if there is nothing to send.</param>
        public void Refresh(Action answered = null)
        {
            if (!IsPending || isBusy)
            {
                answered?.Invoke();
                return;
            }
            RunResult sent = best;
            isBusy = true;
            cloud.SendRun(number, sent, status =>
            {
                isBusy = false;
                // Without a connection, or when the server is too busy, it tries again. Any other answer is for good: also that the
                // event is over.
                bool isFinal = status == 200 || status == 400 || status == 410;
                if (isFinal && sent == best)
                {
                    isSent = true;
                    Keep();
                }
                answered?.Invoke();
            });
        }

        private void Keep() => write(BestKey, string.Join("|", new[]
        {
            number.ToString(CultureInfo.InvariantCulture), best.waves.ToString(CultureInfo.InvariantCulture),
            best.points.ToString(CultureInfo.InvariantCulture), best.money.ToString(CultureInfo.InvariantCulture), isSent ? "1" : "0", player
        }));
    }
}
