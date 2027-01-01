namespace KingOfTheStreet.Core
{
    public enum BottomTab
    {
        None,
        Shop,
        Abilities
    }

    /// <summary>Which tab is open under the map: the shop, the abilities or neither. Never both.</summary>
    public sealed class BottomTabs
    {
        public BottomTab Open { get; private set; } = BottomTab.Shop;

        /// <summary>The tab of the abilities only exists while some cat on the map has one.</summary>
        public bool HasAbilities { get; private set; }

        /// <summary>The player presses a tab: it opens instead of the other one, or closes if it was open.</summary>
        /// <returns>Whether that tab is open now.</returns>
        public bool Press(BottomTab tab)
        {
            if (tab == BottomTab.Abilities && !HasAbilities)
                return false;
            Open = Open == tab ? BottomTab.None : tab;
            return Open == tab;
        }

        public void OpenShop() => Open = BottomTab.Shop;

        /// <summary>Call it with what the map has now. Without abilities left, the shop takes the place of their tab.</summary>
        /// <returns>Whether that has changed the open tab.</returns>
        public bool Refresh(bool hasAbilities)
        {
            HasAbilities = hasAbilities;
            if (hasAbilities || Open != BottomTab.Abilities)
                return false;
            OpenShop();
            return true;
        }
    }
}
