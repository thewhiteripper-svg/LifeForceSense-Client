using System.Collections.Generic;
using EFT;
using UnityEngine;

namespace LifeForceSense
{
    // Colours per bot category, straight from the menu entries. Those are
    // filled from the server config (text: TaxonomyColor names or hex, via
    // ColorConverterAPI) unless already changed in the menu.
    public static class BotColors
    {
        private static readonly Dictionary<string, Color> Cache = new Dictionary<string, Color>();

        public static void Reset() => Cache.Clear();

        public static Color For(string category)
        {
            Color color;
            if (Cache.TryGetValue(category, out color))
                return color;

            color = ValueFor(category);
            Cache[category] = color;
            return color;
        }

        private static Color ValueFor(string category)
        {
            switch (category)
            {
                case "pmc":
                    return Settings.PmcColor.Value;
                case "boss":
                    return Settings.BossColor.Value;
                case "raider":
                    return Settings.RaiderColor.Value;
                case "cultist":
                    return Settings.CultistColor.Value;
                case "rogue":
                    return Settings.RogueColor.Value;
                case "zombie":
                    return Settings.ZombieColor.Value;
                case "scav":
                    return Settings.ScavColor.Value;
                default:
                    return Settings.OtherColor.Value;
            }
        }
    }
}
