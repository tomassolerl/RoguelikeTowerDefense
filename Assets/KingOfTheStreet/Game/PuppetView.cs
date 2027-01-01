using System;
using System.Collections.Generic;
using KingOfTheStreet.Core;
using UnityEngine;

namespace KingOfTheStreet.Game
{
    /// <summary>
    /// Draws a cat or an enemy so that it bends. It takes the picture, the colour and the order from the body, which stays
    /// hidden, and how it moves from movement.json. Without this, the body would show as a still picture.
    /// </summary>
    public sealed class PuppetView : MonoBehaviour
    {
        [Tooltip("The still picture. It is hidden, but everything else works with it.")]
        [SerializeField] private SpriteRenderer body;
        [SerializeField] private MeshFilter filter;
        [SerializeField] private MeshRenderer picture;
        [Tooltip("The closed eyes, or the ones that look away, which bend with the picture. Empty for the ones without them.")]
        [SerializeField] private MeshRenderer lids;
        [SerializeField] private MeshFilter lidsFilter;

        private static readonly int MainTexture = Shader.PropertyToID("_MainTex");
        /// <summary>How each picture bends. They are the same for everyone who has it.</summary>
        private static readonly Dictionary<Sprite, Puppet> Puppets = new Dictionary<Sprite, Puppet>();
        private static readonly Vector3[] Points = new Vector3[Puppet.Points];
        private static readonly Color32[] Colors = new Color32[Puppet.Points];
        private static Movements movements;
        private static int[] triangles;
        // In the browser everything runs on one thread, and slower. With more than these, they take turns.
        private const int MostPerFrame = 60;
        private static int bending;

        private readonly float[] lastX = new float[Puppet.Points];
        private readonly float[] lastY = new float[Puppet.Points];
        private bool shownFlip;
        private Mesh mesh;
        private MaterialPropertyBlock block;
        private Sprite shown;
        private Sprite shownLids;
        private Puppet puppet;
        private Color32? color;
        private float seed;
        private int turn;

        /// <summary>What it does now. The view of the cat or of the enemy fills it in.</summary>
        public MotionState State;
        /// <summary>Null for the ones whose eyes do not show.</summary>
        public Sprite Lids { get; set; }
        /// <summary>The eyes that look at what distracts it. Null for the ones whose eyes do not show.</summary>
        public Sprite Gaze { get; set; }

        private void Awake()
        {
            seed = UnityEngine.Random.value;
            mesh = new Mesh { name = "Puppet" };
            mesh.MarkDynamic();
            mesh.vertices = Points;
            var places = new Vector2[Puppet.Points];
            for (int i = 0; i < places.Length; i++)
                places[i] = new Vector2((float)(i % Puppet.Side) / Puppet.Squares, (float)(i / Puppet.Side) / Puppet.Squares);
            mesh.uv = places;
            mesh.triangles = triangles ??= Triangles();
            // Large enough for any pose, so that it never goes away at the edge of the screen.
            mesh.bounds = new Bounds(Vector3.zero, Vector3.one * 3f);
            filter.sharedMesh = mesh;
            if (lidsFilter != null)
                lidsFilter.sharedMesh = mesh;
            block = new MaterialPropertyBlock();
            body.enabled = false;
        }

        private void OnEnable() => turn = bending++;

        private void OnDisable() => bending--;

        private void OnDestroy() => Destroy(mesh);

        private static int[] Triangles()
        {
            var corners = new List<int>();
            for (int i = 0; i < Puppet.Points; i++)
                if (i % Puppet.Side < Puppet.Squares && i / Puppet.Side < Puppet.Squares)
                    corners.AddRange(new[] { i, i + Puppet.Side, i + 1, i + 1, i + Puppet.Side, i + Puppet.Side + 1 });
            return corners.ToArray();
        }

        private static Puppet PuppetOf(Sprite sprite)
        {
            if (Puppets.TryGetValue(sprite, out Puppet found))
                return found;
            movements ??= JsonUtility.FromJson<Movements>(Resources.Load<TextAsset>("Data/movement").text);
            return Puppets[sprite] = new Puppet(movements.Of(sprite.name));
        }

        /// <summary>Strides in some cells of road, for the picture that shows now.</summary>
        public float StridesIn(float cells)
        {
            float stride = body.sprite == null ? 0f : PuppetOf(body.sprite).Stride;
            return stride > 0f ? cells / stride : 0f;
        }

        /// <summary>How far the pose moves something of the picture, for what is drawn apart but goes with it.</summary>
        /// <param name="place">In sizes of the picture from its centre, as the player sees it.</param>
        public Vector2 ShiftAt(Vector2 place)
        {
            if (puppet == null)
                return Vector2.zero;
            float side = shownFlip ? -1f : 1f;
            int column = Mathf.Clamp(Mathf.RoundToInt((place.x * side + 0.5f) * Puppet.Squares), 0, Puppet.Squares);
            int row = Mathf.Clamp(Mathf.RoundToInt((place.y + 0.5f) * Puppet.Squares), 0, Puppet.Squares);
            int point = row * Puppet.Side + column;
            // A frame late, which nobody can see.
            return new Vector2((lastX[point] - puppet.RestX(point)) * side, lastY[point] - puppet.RestY(point));
        }

        // After everything has changed the body, also what goes on by itself for a while.
        private void LateUpdate()
        {
            if (body.sprite == null)
                return;
            if (shown != body.sprite)
            {
                shown = body.sprite;
                puppet = PuppetOf(shown);
                Paint(picture, shown);
            }
            else if (Browser.IsWeb && shownFlip == body.flipX && (Time.frameCount + turn) % TouchRules.FramesPerPose(bending, MostPerFrame) != 0)
            {
                // It still goes along the road, which is not up to the pose. What the player would notice changes at once.
                Tint();
                return;
            }
            State.Time = Time.time;
            State.Seed = seed;
            puppet.Pose(State, lastX, lastY);
            shownFlip = body.flipX;
            Vector2 size = shown.bounds.size;
            float side = body.flipX ? -size.x : size.x;
            for (int i = 0; i < Puppet.Points; i++)
                Points[i] = new Vector3(lastX[i] * side, lastY[i] * size.y);
            mesh.SetVertices(Points);
            Tint();
            if (lids == null)
                return;
            Sprite eyes = Puppet.HasEyesClosed(State) ? Lids : State.Distracted > 0.5f ? Gaze : null;
            lids.enabled = eyes != null;
            if (lids.enabled && shownLids != eyes)
                Paint(lids, shownLids = eyes);
        }

        private void Tint()
        {
            Color32 now = body.color;
            if (color == null || !color.Value.Equals(now))
            {
                color = now;
                Array.Fill(Colors, now);
                mesh.SetColors(Colors);
            }
            picture.sortingOrder = body.sortingOrder;
            if (lids != null)
                lids.sortingOrder = body.sortingOrder;
        }

        private void Paint(MeshRenderer view, Sprite sprite)
        {
            block.SetTexture(MainTexture, sprite.texture);
            view.SetPropertyBlock(block);
        }
    }
}
