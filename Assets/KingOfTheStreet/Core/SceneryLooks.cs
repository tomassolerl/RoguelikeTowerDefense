using System;

namespace KingOfTheStreet.Core
{
    /// <summary>
    /// The content of Resources/Data/scenery.json: how the map of each phase is decorated. None of it changes the rules.
    /// The sprites are the ids of the Catalog of the scene, and the colours are written as #RRGGBB.
    /// </summary>
    [Serializable]
    public sealed class SceneryLooks
    {
        public PhaseLook[] phases;

        public PhaseLook Of(PhaseData phase) => Array.Find(phases, p => p.id == phase.id)
            ?? throw new ArgumentException("Missing in scenery.json: " + phase.id);
    }

    [Serializable]
    public sealed class PhaseLook
    {
        /// <summary>The id of the phase in balance.json.</summary>
        public string id;
        /// <summary>Covers what lies outside the grid.</summary>
        public string tint;
        public float tintAlpha;

        // The layers of the water, from the lowest to the highest. Empty in a phase without water.
        public string waterEdge;
        public string waterShore;
        public string waterDeep;
        public string waterMid;
        public string waterHighlight;

        /// <summary>Always in the same place, whatever the map.</summary>
        public PlacedSprite[] fixedDetails;
        public ScatteredSprites[] details;
        /// <summary>Beside the road. Empty for none.</summary>
        public string roadsideSprite;
        /// <summary>From 0 to 1, for each of the three places that a cell of road has.</summary>
        public float roadsideChance;
        /// <summary>Whether the road has zebra crossings.</summary>
        public bool crossings;
        /// <summary>Outside the grid. The ones that the road or the river reach are left out.</summary>
        public PlacedSprite[] surroundings;
        public OtherLook[] otherLooks;
    }

    [Serializable]
    public sealed class PlacedSprite
    {
        public string sprite;
        /// <summary>In cells, as in the grid.</summary>
        public float x;
        public float y;
        public float scale;
    }

    [Serializable]
    public sealed class ScatteredSprites
    {
        public string[] sprites;
        /// <summary>Tries. Those that fall too near the road or the water are left out.</summary>
        public int count;
        /// <summary>In cells, from the road and from the water.</summary>
        public float margin;
        /// <summary>Whether each one is turned at random.</summary>
        public bool turned;
    }

    /// <summary>Another drawing for a prop, which plays the same.</summary>
    [Serializable]
    public sealed class OtherLook
    {
        public string prop;
        public string sprite;
        /// <summary>From 0 to 1.</summary>
        public float chance;
    }
}
