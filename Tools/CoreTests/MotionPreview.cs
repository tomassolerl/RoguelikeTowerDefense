using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using KingOfTheStreet.Core;

/// <summary>Writes how the drawings bend, for Design/Animaciones/Fuentes to draw it without Unity.</summary>
internal static class MotionPreview
{
    private const int Frames = 90;
    private const float FrameTime = 1f / 30f;

    public static void Write(string path)
    {
        Movements movements = Program.LoadMovements();
        GameData data = Program.LoadGame();
        var all = new Dictionary<string, object>();
        foreach (PictureMotion motion in movements.pictures)
        {
            var puppet = new Puppet(motion);
            bool isCat = motion.id.EndsWith("_cat");
            all[motion.id] = PosesOf(puppet, isCat ? "attack" : "walk", SpeedOf(data, motion));
            all[motion.id + ":" + (isCat ? "asleep" : "still")] = PosesOf(puppet, isCat ? "asleep" : "still", 0f);
        }
        File.WriteAllText(path, JsonSerializer.Serialize(new { side = Puppet.Side, frames = Frames, poses = all }));
    }

    // Strides per second.
    private static float SpeedOf(GameData data, PictureMotion motion)
    {
        EnemyData enemy = data.enemies.Where(e => motion.id.StartsWith(e.id)).OrderByDescending(e => e.id.Length).FirstOrDefault();
        return motion.stride > 0f ? (enemy?.speed ?? 1f) / motion.stride : 0f;
    }

    private static List<float[]> PosesOf(Puppet puppet, string what, float strides)
    {
        var poses = new List<float[]>();
        float[] x = new float[Puppet.Points], y = new float[Puppet.Points];
        for (int i = 0; i < Frames; i++)
        {
            float time = i * FrameTime;
            var state = new MotionState { Time = time, Seed = 0.3f };
            if (what == "walk")
            {
                state.Walking = 1f;
                state.Strides = time * strides;
            }
            else if (what == "asleep")
                state.Asleep = 1f;
            else if (what == "attack" && time > 1f)
            {
                state.Strike = Puppet.StrikeAt((time - 1f) % 0.7f / 0.35f);
                state.AimX = -0.8f;
                state.AimY = 0.6f;
            }
            puppet.Pose(state, x, y);
            poses.Add(x.Concat(y).Select(v => MathF.Round(v, 4)).ToArray());
        }
        return poses;
    }
}
