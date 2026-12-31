using System;

namespace KingOfTheStreet.Core
{
    /// <summary>What the player is told, or asked to do, at each moment of the tutorial. In order.</summary>
    public enum TutorialStep
    {
        /// <summary>What there is to defend.</summary>
        Food,
        /// <summary>Where the enemies come from, and that they all follow the road.</summary>
        Road,
        /// <summary>When the run is lost.</summary>
        Escaped,
        /// <summary>The player places the first cat.</summary>
        Place,
        /// <summary>What the circle around the cat means.</summary>
        Range,
        /// <summary>What the props hide.</summary>
        Props,
        /// <summary>The player starts the first wave with the speed button.</summary>
        Start,
        /// <summary>The first wave goes on until the cat can learn its first upgrade.</summary>
        Watch,
        /// <summary>The player clicks on the cat.</summary>
        Select,
        /// <summary>The player opens the upgrades of the cat.</summary>
        Open,
        /// <summary>How the tree of upgrades works.</summary>
        Tree,
        /// <summary>The player exchanges experience for the first upgrade.</summary>
        Unlock,
        /// <summary>The player buys it with money.</summary>
        Buy,
        /// <summary>The player leaves the upgrades.</summary>
        Back,
        /// <summary>The waves go on until the first fast enemy.</summary>
        Continue,
        Fast,
        /// <summary>The waves go on until the first tough enemy. The player can place more cats.</summary>
        Another,
        Tough,
        /// <summary>The last wave goes on until its end.</summary>
        Last,
        End
    }

    /// <summary>
    /// The first lesson: a run of its own, on a map that is always the same and with enemies that one cat can beat. It says
    /// what comes next, and what the player may do meanwhile. How it shows is up to the game.
    /// </summary>
    public sealed class Tutorial
    {
        /// <summary>In cells of road, between the points where the reach of a cat is checked.</summary>
        private const float Sample = 0.25f;
        /// <summary>In cells of road: an enemy that comes for the first time has to be in sight before the run stops.</summary>
        private const float InSight = 0.8f;

        private readonly TutorialData rules;
        private readonly TroopData first;
        private readonly UpgradeData lesson;
        private Enemy fast;
        private Enemy tough;
        private int weakened;

        /// <param name="progress">Where the experience and the upgrade stay. One of its own, if they must not be kept.</param>
        public Tutorial(GameData data, Progress progress)
        {
            rules = data.tutorial;
            first = data.Troop(rules.troop);
            lesson = Array.Find(first.upgrades, u => u.tier == 1);
            Session = GameSession.ForTutorial(data, progress);
            Session.EnemyAppeared += Notice;
            Session.EnemyWeakened += _ => weakened++;
        }

        public GameSession Session { get; }
        public TutorialStep Step { get; private set; } = TutorialStep.Food;
        /// <summary>The first cat, once it has been placed.</summary>
        public Troop Cat { get; private set; }
        /// <summary>The type of that cat.</summary>
        public TroopData FirstType => first;
        /// <summary>The upgrade that the player learns to get.</summary>
        public UpgradeData Lesson => lesson;
        /// <summary>The enemy that the step tells about. Null in the others.</summary>
        public Enemy Shown => Step == TutorialStep.Fast ? fast : Step == TutorialStep.Tough ? tough : null;

        /// <summary>Whether the player only has to read it, and says when to go on.</summary>
        public bool IsRead => Step is TutorialStep.Food or TutorialStep.Road or TutorialStep.Escaped or TutorialStep.Range or TutorialStep.Props
            or TutorialStep.Tree or TutorialStep.Fast or TutorialStep.Tough;

        /// <summary>Whether the run stands still, whatever its speed.</summary>
        public bool Holds => !(Step is TutorialStep.Watch or TutorialStep.Continue or TutorialStep.Another or TutorialStep.Last);

        /// <summary>Whether the step takes place in the upgrades of the cat.</summary>
        public bool IsInTree => Step is TutorialStep.Tree or TutorialStep.Unlock or TutorialStep.Buy or TutorialStep.Back;

        /// <summary>Whether the player already knows enough to do as they like.</summary>
        public bool IsFree => Step is TutorialStep.Continue or TutorialStep.Another or TutorialStep.Last;

        public bool CanChangeSpeed => Step == TutorialStep.Start || !Holds;

        public bool CanOpenUpgrades => Step == TutorialStep.Open || IsFree;

        /// <summary>Whether the upgrades may close now.</summary>
        public bool CanCloseUpgrades => !IsInTree || Step == TutorialStep.Back;

        /// <summary>Money aside. The first cat is always the same type, and there are no more until it has its upgrade.</summary>
        public bool Offers(TroopData type) => Step == TutorialStep.Place ? type == first : IsFree;

        /// <summary>Whether the troop would do something there: it has to reach enough of the road.</summary>
        public bool Accepts(TroopData type, Cell cell)
        {
            var from = new Point(cell.x, cell.y);
            float reached = 0f;
            // The first cell of the road is outside the grid.
            for (float distance = 1f; distance <= Session.Route.Goal; distance += Sample)
                if (Session.Covers(type, from, Session.Route.PositionAt(distance)))
                    reached += Sample;
            return reached >= rules.leastRoad;
        }

        /// <summary>The player has read the step.</summary>
        public void GoOn()
        {
            if (IsRead)
                Step++;
        }

        /// <summary>The player starts the first wave.</summary>
        public void Begin()
        {
            if (Step == TutorialStep.Start)
                Step = TutorialStep.Watch;
        }

        /// <summary>Call it often. It goes on by itself when the player has done what the step asks for.</summary>
        /// <param name="selected">The troop that the player has selected, or null.</param>
        /// <param name="isTreeOpen">Whether the player is looking at the upgrades.</param>
        public void Refresh(Troop selected, bool isTreeOpen)
        {
            TutorialStep before;
            do
            {
                before = Step;
                if (IsDone(selected, isTreeOpen))
                    Step++;
            }
            while (Step != before);
        }

        private bool IsDone(Troop selected, bool isTreeOpen)
        {
            switch (Step)
            {
                case TutorialStep.Place:
                    if (Session.Troops.Count == 0)
                        return false;
                    Cat = Session.Troops[0];
                    return true;
                case TutorialStep.Watch:
                    // However badly it goes, the cat has learnt enough by the end of the wave.
                    if (Session.WaveIndex > 0)
                        GiveWhatIsMissing();
                    return weakened >= rules.watched && (IsKnown || Session.Progress.CanUnlock(first, lesson));
                case TutorialStep.Select:
                    return selected == Cat;
                case TutorialStep.Open:
                    return isTreeOpen;
                case TutorialStep.Unlock:
                    return IsKnown;
                case TutorialStep.Buy:
                    return Cat.Level > 0;
                case TutorialStep.Back:
                    return !isTreeOpen;
                case TutorialStep.Continue:
                    return IsInSight(fast);
                case TutorialStep.Another:
                    return IsInSight(tough);
                case TutorialStep.Last:
                    return Session.IsOver;
                default:
                    return false;
            }
        }

        private bool IsKnown => Session.Progress.IsUnlocked(first, lesson);

        private void GiveWhatIsMissing()
        {
            weakened = Math.Max(weakened, rules.watched);
            if (!IsKnown)
                Session.Progress.Add(first.id, first.ExperienceFor(lesson) - Session.Progress.ExperienceOf(first.id));
        }

        private void Notice(Enemy enemy)
        {
            if (enemy.Variant?.id == rules.fast)
                fast ??= enemy;
            else if (enemy.Variant?.id == rules.tough)
                tough ??= enemy;
        }

        // A cat next to the entrance may hit it before it gets that far.
        private static bool IsInSight(Enemy enemy) =>
            enemy != null && (enemy.Distance >= InSight || enemy.Health < enemy.MaxHealth || !enemy.IsActive);
    }
}
