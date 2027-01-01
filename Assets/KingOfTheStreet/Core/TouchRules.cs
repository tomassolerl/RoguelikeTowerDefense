using System;

namespace KingOfTheStreet.Core
{
    /// <summary>What changes when the player touches the screen instead of using a mouse.</summary>
    public static class TouchRules
    {
        /// <summary>
        /// Height at which something that is dragged shows, above the finger that would hide it. Near the bottom it goes down
        /// little by little, so that the finger reaches the last row of the map.
        /// </summary>
        /// <param name="finger">From the bottom of the screen, in the same measure as <paramref name="lift"/>.</param>
        /// <param name="lift">How much higher than the finger it shows.</param>
        public static float Lift(float finger, float lift) =>
            finger + (lift <= 0f ? 0f : lift * Math.Max(0f, Math.Min(1f, finger / (2f * lift))));

        /// <summary>Every how many frames each drawing changes its pose, so that a crowded map does not slow a phone down.</summary>
        /// <param name="drawings">How many bend now.</param>
        /// <param name="most">How many can do it in each frame. Zero for no limit.</param>
        public static int FramesPerPose(int drawings, int most) =>
            most <= 0 ? 1 : Math.Max(1, (drawings + most - 1) / most);
    }
}
