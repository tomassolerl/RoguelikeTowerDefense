namespace KingOfTheStreet.Core
{
    /// <summary>
    /// Each phase starts stopped. It goes on when the player presses the button of the speed or, with any cat on the map, by
    /// itself once the player has touched nothing for a while.
    /// </summary>
    public sealed class PhaseStart
    {
        private readonly float delay;
        private float idle;

        /// <param name="delay">Seconds without touching anything. In balance.json, in <see cref="RunData.autoStartDelay"/>.</param>
        public PhaseStart(float delay) => this.delay = delay;

        /// <summary>Whether the phase has not started yet.</summary>
        public bool IsWaiting { get; private set; }

        /// <summary>Seconds left until it starts by itself. They only go down with a cat on the map.</summary>
        public float TimeLeft => delay - idle;

        /// <summary>Call it when the map of a phase appears.</summary>
        public void Wait()
        {
            IsWaiting = true;
            idle = 0f;
        }

        /// <summary>The phase has started, because the player wanted or because it never had to wait.</summary>
        public void Stop() => IsWaiting = false;

        /// <summary>Call it in every frame of the wait. Returns true once: when the phase has to start by itself.</summary>
        /// <param name="isBusy">Whether the player touches anything, or has a screen open. The time starts again.</param>
        public bool PassTime(float seconds, bool hasTroops, bool isBusy)
        {
            if (!IsWaiting)
                return false;
            idle = isBusy || !hasTroops ? 0f : idle + seconds;
            if (idle < delay)
                return false;
            IsWaiting = false;
            return true;
        }
    }
}
