using System;
using System.Collections.Generic;

namespace KingOfTheStreet.Core
{
    /// <summary>
    /// The content of Resources/Data/movement.json: how the drawing of each cat and enemy bends so that it seems to move.
    /// None of it changes the rules. Places are in pixels of a drawing of 256 x 256, from its top left corner. Angles are
    /// in degrees, and the positive ones turn against the clock.
    /// </summary>
    [Serializable]
    public sealed class Movements
    {
        public PictureMotion[] pictures;

        /// <summary>That of the longest id with which the name of the drawing starts: mouse_fast moves as mouse. Null for none.</summary>
        public PictureMotion Of(string picture)
        {
            PictureMotion best = null;
            foreach (PictureMotion motion in pictures)
                if ((picture == motion.id || picture.StartsWith(motion.id + "_", StringComparison.Ordinal)) &&
                    (best == null || motion.id.Length > best.id.Length))
                    best = motion;
            return best;
        }
    }

    [Serializable]
    public sealed class PictureMotion
    {
        /// <summary>Name of the drawing, or how it starts.</summary>
        public string id;
        /// <summary>Cells that it covers in two steps, one with each leg.</summary>
        public float stride;
        /// <summary>What touches the ground does not go up nor down. Above <see cref="legTop"/>, everything does.</summary>
        public float ground;
        public float legTop;
        /// <summary>Pixels that it goes up with each step.</summary>
        public float bounce;
        /// <summary>Pixels that it jumps, once in each stride.</summary>
        public float hop;
        /// <summary>Degrees that it leans to each side with each stride.</summary>
        public float rock;
        /// <summary>Pixels that it shakes while it moves, as something with an engine.</summary>
        public float rattle;
        /// <summary>Pixels that its top rises as it breathes.</summary>
        public float breath;
        /// <summary>Pixels that it goes up and down in the air or on the water, whether it moves or not.</summary>
        public float hover;
        public MotionPart[] parts;
    }

    /// <summary>A part of a drawing, inside an ellipse, that also moves by itself.</summary>
    [Serializable]
    public sealed class MotionPart
    {
        /// <summary>Goes forward and back with each stride.</summary>
        public const string Leg = "leg";
        /// <summary>Moves twice in each stride, as the head of a bird.</summary>
        public const string Nod = "nod";
        /// <summary>Swings all the time, as a tail.</summary>
        public const string Sway = "sway";
        /// <summary>Beats all the time, but faster downwards.</summary>
        public const string Wing = "wing";
        /// <summary>Closes for a moment, to blink. The cats have a drawing for that instead.</summary>
        public const string Eye = "eye";
        /// <summary>Hangs while it sleeps, and rises while it is distracted.</summary>
        public const string Head = "head";
        /// <summary>Twitches now and then.</summary>
        public const string Ear = "ear";
        /// <summary>Strikes when the cat attacks.</summary>
        public const string Arm = "arm";

        public static readonly string[] Kinds = { Leg, Nod, Sway, Wing, Eye, Head, Ear, Arm };

        public string kind;
        /// <summary>Centre and half the size of the ellipse.</summary>
        public float x;
        public float y;
        public float rx;
        public float ry;
        /// <summary>What it turns round. An eye closes towards its height.</summary>
        public float px;
        public float py;
        public float turn;
        /// <summary>Pixels that it moves forward and up at most.</summary>
        public float dx;
        public float dy;
        /// <summary>From 0 to 1: how late it goes, out of a whole swing.</summary>
        public float offset;
        /// <summary>Swings per second, for the ones that do not follow the steps.</summary>
        public float speed;
    }

    /// <summary>What a cat or an enemy is doing now, as far as its drawing is concerned.</summary>
    public struct MotionState
    {
        /// <summary>Strides since it started to walk.</summary>
        public float Strides;
        /// <summary>From 0, standing still, to 1.</summary>
        public float Walking;
        /// <summary>In seconds. It never stops, so that nobody looks frozen.</summary>
        public float Time;
        /// <summary>From 0 to 1, different for each one, so that they do not move at once.</summary>
        public float Seed;
        /// <summary>From 0, awake, to 1.</summary>
        public float Asleep;
        /// <summary>From 0, minding its work, to 1, looking at what it thinks of, up to its right side of the screen.</summary>
        public float Distracted;
        /// <summary>From -0.2 to 1: how far an attack has gone.</summary>
        public float Strike;
        /// <summary>Where the attack goes. Its length is 1, or 0 for none.</summary>
        public float AimX;
        public float AimY;
        /// <summary>From -1, stretched, to 1, flattened.</summary>
        public float Squash;
    }

    /// <summary>
    /// A drawing as a net of points. <see cref="Pose"/> says where each one goes. The points are in sizes of the drawing
    /// from its centre, by rows from the bottom left corner.
    /// </summary>
    public sealed class Puppet
    {
        /// <summary>Squares on each side of the net.</summary>
        public const int Squares = 16;
        public const int Side = Squares + 1;
        public const int Points = Side * Side;

        private const float Pixels = 256f;
        private const float Turn = (float)(Math.PI * 2.0);

        /// <summary>The points that a part moves.</summary>
        private sealed class Piece
        {
            public MotionPart Part;
            public int[] Points;
            public float[] Weights;
            public float PivotX;
            public float PivotY;
        }

        private readonly PictureMotion motion;
        private readonly List<Piece> pieces = new List<Piece>();
        private readonly float[] restX = new float[Points];
        private readonly float[] restY = new float[Points];
        /// <summary>From 0, on the ground, to 1, at the top of the drawing.</summary>
        private readonly float[] height = new float[Points];
        /// <summary>From 0, on the ground, to 1, above the legs.</summary>
        private readonly float[] rise = new float[Points];

        /// <param name="newMotion">Null for a drawing that does not bend.</param>
        public Puppet(PictureMotion newMotion)
        {
            motion = newMotion;
            float ground = motion == null ? -0.5f : ToY(motion.ground), legTop = motion == null ? 0f : ToY(motion.legTop);
            for (int i = 0; i < Points; i++)
            {
                restX[i] = (float)(i % Side) / Squares - 0.5f;
                restY[i] = (float)(i / Side) / Squares - 0.5f;
                height[i] = Clamp((restY[i] - ground) / (0.5f - ground));
                rise[i] = Smooth((restY[i] - ground) / Math.Max(0.01f, legTop - ground));
            }
            foreach (MotionPart part in motion?.parts ?? new MotionPart[0])
                pieces.Add(PieceOf(part));
        }

        /// <summary>Cells that it covers in two steps. 0 for one that does not walk.</summary>
        public float Stride => motion?.stride ?? 0f;

        /// <summary>For the drawings that have closed eyes apart, to blink and to sleep.</summary>
        public static bool HasEyesClosed(in MotionState state) =>
            state.Asleep > 0.5f || NowAndThen(state.Time, 3.7f, 0.16f, state.Seed) > 0f;

        public float RestX(int point) => restX[point];
        public float RestY(int point) => restY[point];

        private Piece PieceOf(MotionPart part)
        {
            var points = new List<int>();
            var weights = new List<float>();
            for (int i = 0; i < Points; i++)
            {
                float x = (restX[i] - ToX(part.x)) * Pixels / part.rx, y = (restY[i] - ToY(part.y)) * Pixels / part.ry;
                // It moves as one piece, but for its edge, which stretches.
                float weight = Smooth((1f - (float)Math.Sqrt(x * x + y * y)) / 0.4f);
                if (weight <= 0f)
                    continue;
                points.Add(i);
                weights.Add(weight);
            }
            return new Piece { Part = part, Points = points.ToArray(), Weights = weights.ToArray(), PivotX = ToX(part.px), PivotY = ToY(part.py) };
        }

        /// <param name="x">Takes where each point goes, as <paramref name="y"/>. Both have room for all of them.</param>
        public void Pose(in MotionState state, float[] x, float[] y)
        {
            Array.Copy(restX, x, Points);
            Array.Copy(restY, y, Points);
            if (motion == null)
                return;

            float stride = state.Strides * Turn, walking = state.Walking;
            // The parts go first, over the drawing at rest, and then the whole of it.
            foreach (Piece piece in pieces)
                Move(piece, state, stride, x, y);

            // Both rhythms go on all the time and only their sizes change, so that falling asleep has no jumps.
            float breath = motion.breath * (1f - 0.7f * walking) *
                ((1f - state.Asleep) * Sin(state.Time * 0.45f + state.Seed) + 1.8f * state.Asleep * Sin(state.Time * 0.25f + state.Seed));
            float jump = Sin(state.Strides / 2f);
            float up = (motion.bounce * walking * (1f - Cos(state.Strides * 2f)) / 2f +
                motion.hop * walking * Math.Abs(jump) +
                motion.rattle * walking * (0.6f * Sin(state.Strides * 4.3f) + 0.4f * Sin(state.Strides * 7.1f)) +
                motion.hover * Sin(state.Time * 0.5f + state.Seed)) / Pixels;
            // As it lands, it gets flatter.
            float landing = motion.hop > 0f ? 0.1f * walking * Math.Max(0f, 1f - 3f * Math.Abs(jump)) : 0f;
            float strike = state.Strike;
            float grow = breath / Pixels - 0.22f * state.Squash - landing + 0.07f * strike * (0.4f + 0.6f * state.AimY);
            float wide = 0.2f * state.Squash + 0.7f * landing + 0.05f * strike - 0.35f * breath / Pixels;
            // To one side with each leg, and towards what it attacks.
            float lean = 0.13f * strike * state.AimX + state.Distracted * (0.035f + 0.02f * Sin(state.Time * 0.3f + state.Seed)) - Tan(motion.rock * walking * Sin(state.Strides));
            for (int i = 0; i < Points; i++)
            {
                float tall = height[i];
                x[i] += restX[i] * wide * rise[i] + lean * tall;
                y[i] += up * rise[i] + grow * tall;
            }
        }

        private void Move(Piece piece, in MotionState state, float stride, float[] x, float[] y)
        {
            MotionPart part = piece.Part;
            // How much of its turn and of its way it does now.
            float turn = 0f, forward = 0f, up = 0f;
            switch (part.kind)
            {
                case MotionPart.Leg:
                    float leg = stride + part.offset * Turn;
                    turn = state.Walking * (float)Math.Sin(leg);
                    forward = turn;
                    // It rises while it goes forward, and pushes the ground while it goes back.
                    up = state.Walking * Math.Max(0f, (float)Math.Cos(leg));
                    break;
                case MotionPart.Nod:
                    turn = forward = up = state.Walking * (float)Math.Sin(2f * stride + part.offset * Turn);
                    break;
                case MotionPart.Sway:
                    turn = forward = up = Sin(state.Time * part.speed + part.offset + state.Seed) * (1f - 0.75f * state.Asleep) * (1f - state.Distracted) +
                        1.3f * state.Distracted * Sin(state.Time * (part.speed + 0.6f) + part.offset + state.Seed);
                    break;
                case MotionPart.Wing:
                    float beat = state.Time * part.speed + part.offset + state.Seed;
                    turn = forward = up = Sin(beat + 0.08f * Sin(beat)) * (1f - state.Asleep);
                    break;
                case MotionPart.Head:
                    float idle = state.Asleep * (1f + 0.12f * Sin(state.Time * 0.25f + state.Seed)) +
                        0.2f * (1f - state.Asleep) * Sin(state.Time * 0.21f + state.Seed * 3f);
                    turn = forward = idle + state.Distracted * (1f + 0.45f * Sin(state.Time * 0.6f + state.Seed));
                    up = idle - 0.6f * state.Distracted;
                    break;
                case MotionPart.Ear:
                    turn = forward = up = NowAndThen(state.Time, 5.3f, 0.35f, state.Seed + part.offset) +
                        state.Distracted * NowAndThen(state.Time, 1.6f, 0.3f, state.Seed + part.offset);
                    break;
                case MotionPart.Arm:
                    turn = up = state.Strike;
                    forward = state.Strike * (state.AimX == 0f ? 1f : state.AimX);
                    break;
                case MotionPart.Eye:
                    float closed = NowAndThen(state.Time, 3.7f, 0.16f, state.Seed);
                    for (int i = 0; i < piece.Points.Length; i++)
                    {
                        int point = piece.Points[i];
                        y[point] += (piece.PivotY - restY[point]) * 0.88f * closed * piece.Weights[i];
                    }
                    return;
            }
            float angle = part.turn * turn * Turn / 360f, sin = (float)Math.Sin(angle), cos = (float)Math.Cos(angle);
            forward *= part.dx / Pixels;
            up *= part.dy / Pixels;
            for (int i = 0; i < piece.Points.Length; i++)
            {
                int point = piece.Points[i];
                float weight = piece.Weights[i], fromX = restX[point] - piece.PivotX, fromY = restY[point] - piece.PivotY;
                x[point] += weight * (fromX * (cos - 1f) - fromY * sin + forward);
                y[point] += weight * (fromX * sin + fromY * (cos - 1f) + up);
            }
        }

        /// <summary>How far an attack has gone: it leaves at once, because the hit has already landed, and comes back a bit too far.</summary>
        /// <param name="progress">From 0 to 1, out of the time of the attack.</param>
        public static float StrikeAt(float progress)
        {
            if (progress <= 0f || progress >= 1f)
                return 0f;
            return progress < 0.2f ? Smooth(progress / 0.2f)
                : progress < 0.7f ? 1f - 1.15f * Smooth((progress - 0.2f) / 0.5f)
                : -0.15f * (1f - Smooth((progress - 0.7f) / 0.3f));
        }

        /// <summary>How flat it is some seconds after it lands or something shakes it: it starts at 1 and bounces until it is still.</summary>
        public static float WobbleAt(float seconds) =>
            seconds < 0f || seconds >= WobbleTime ? 0f : Cos(seconds * 2.6f) * (float)Math.Exp(-6f * seconds) * (1f - seconds / WobbleTime);

        /// <summary>Seconds.</summary>
        public const float WobbleTime = 0.8f;

        /// <summary>Goes from 0 to 1 and back once in each period, at a moment that changes.</summary>
        private static float NowAndThen(float time, float period, float length, float seed)
        {
            float place = time / period + seed * 7f;
            float turn = (float)Math.Floor(place);
            // Any number that jumps about does.
            float start = Sin(turn * 0.37f + seed) * 0.5f + 0.5f;
            float since = (place - turn) * period - start * (period - length);
            return since < 0f || since > length ? 0f : (float)Math.Sin(since / length * Math.PI);
        }

        private static float ToX(float pixels) => pixels / Pixels - 0.5f;
        private static float ToY(float pixels) => 0.5f - pixels / Pixels;
        private static float Clamp(float value) => Math.Max(0f, Math.Min(1f, value));
        private static float Round(float value) => value * value * (3f - 2f * value);
        private static float Smooth(float value) => Round(Clamp(value));
        private static float Sin(float turns) => (float)Math.Sin(turns * Turn);
        private static float Cos(float turns) => (float)Math.Cos(turns * Turn);
        private static float Tan(float degrees) => (float)Math.Tan(degrees * Turn / 360f);
    }
}
