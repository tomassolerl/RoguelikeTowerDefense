using System;

namespace KingOfTheStreet.Core
{
    /// <summary>Another look for a cat, which the best ones of an event win. It changes nothing else. Its pictures are in the prefab of Resources/Skins with the same name.</summary>
    [Serializable]
    public sealed class SkinData
    {
        public string id;
        /// <summary>The cat that can wear it.</summary>
        public string troop;
        /// <summary>Code of its name in Resources/Texts.</summary>
        public string nameKey;
    }
}
