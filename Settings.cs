using BepInEx.Configuration;
using BepInEx.Unity.IL2CPP.Configuration;
using UnityEngine;

namespace LifeForceSense
{
    /// <summary>
    /// BepInEx config. Values are seeded from the server's config/config.json
    /// (see Routers.cs); with no server mod they stay at the defaults below.
    /// </summary>
    public static class Settings
    {
        private const string Main = "1. LifeForceSense";
        private const string Effects = "2. Costs & Side Effects";
        private const string Colors = "3. Silhouette Colours";

        public static ConfigEntry<KeyboardShortcut> SenseKey { get; private set; }
        public static ConfigEntry<float> Radius { get; private set; }
        public static ConfigEntry<float> Cooldown { get; private set; }
        public static ConfigEntry<float> Duration { get; private set; }

        public static ConfigEntry<int> TremorChance { get; private set; }
        public static ConfigEntry<int> ConcussionChance { get; private set; }
        public static ConfigEntry<int> PainChance { get; private set; }
        public static ConfigEntry<int> MaxDebuffs { get; private set; }
        public static ConfigEntry<float> TremorDuration { get; private set; }
        public static ConfigEntry<float> ConcussionDuration { get; private set; }
        public static ConfigEntry<float> PainDuration { get; private set; }
        public static ConfigEntry<float> HydrationCost { get; private set; }
        public static ConfigEntry<float> EnergyCost { get; private set; }

        public static ConfigEntry<Color> ScavColor { get; private set; }
        public static ConfigEntry<Color> PmcColor { get; private set; }
        public static ConfigEntry<Color> BossColor { get; private set; }
        public static ConfigEntry<Color> RaiderColor { get; private set; }
        public static ConfigEntry<Color> CultistColor { get; private set; }
        public static ConfigEntry<Color> RogueColor { get; private set; }
        public static ConfigEntry<Color> ZombieColor { get; private set; }
        public static ConfigEntry<Color> OtherColor { get; private set; }

        public static void Init(ConfigFile config)
        {
            SenseKey = config.Bind(Main, "Hotkey", new KeyboardShortcut(KeyCode.Keypad5),
                "Key that activates LifeForce Sense.");
            Radius = config.Bind(Main, "Radius", 100f,
                new ConfigDescription("How far out around the player the ability works (metres).",
                    new AcceptableValueRange<float>(5f, 500f)));
            Cooldown = config.Bind(Main, "Cooldown", 30f,
                new ConfigDescription("How long before the ability can be used again (seconds).",
                    new AcceptableValueRange<float>(0f, 600f)));
            Duration = config.Bind(Main, "Duration", 10f,
                new ConfigDescription("How long the silhouettes stay visible per use (seconds).",
                    new AcceptableValueRange<float>(1f, 120f)));

            TremorChance = config.Bind(Effects, "Tremor Chance", 30,
                new ConfigDescription("How likely the tremor effect is to appear after the ability expires (%).",
                    new AcceptableValueRange<int>(0, 100)));
            ConcussionChance = config.Bind(Effects, "Concussion Chance", 25,
                new ConfigDescription("How likely the concussion effect is to appear after the ability expires (%).",
                    new AcceptableValueRange<int>(0, 100)));
            PainChance = config.Bind(Effects, "Pain Chance", 20,
                new ConfigDescription("How likely the pain effect is to appear after the ability expires (%).",
                    new AcceptableValueRange<int>(0, 100)));
            MaxDebuffs = config.Bind(Effects, "Max Debuffs", 2,
                new ConfigDescription("Most debuffs a single use can apply, whatever the rolls.",
                    new AcceptableValueRange<int>(0, 3)));

            TremorDuration = config.Bind(Effects, "Tremor Duration", 10f,
                new ConfigDescription("How long the tremor lasts (seconds).",
                    new AcceptableValueRange<float>(1f, 300f)));
            ConcussionDuration = config.Bind(Effects, "Concussion Duration", 10f,
                new ConfigDescription("How long the concussion lasts (seconds).",
                    new AcceptableValueRange<float>(1f, 300f)));
            PainDuration = config.Bind(Effects, "Pain Duration", 10f,
                new ConfigDescription("How long the pain lasts (seconds).",
                    new AcceptableValueRange<float>(1f, 300f)));

            HydrationCost = config.Bind(Effects, "Hydration Cost", 15f,
                new ConfigDescription("Hydration points consumed per use.",
                    new AcceptableValueRange<float>(0f, 100f)));
            EnergyCost = config.Bind(Effects, "Energy Cost", 10f,
                new ConfigDescription("Energy points consumed per use.",
                    new AcceptableValueRange<float>(0f, 100f)));

            ScavColor = BindColor(config, "Scav", "#F4CE42");
            PmcColor = BindColor(config, "PMC", "#4AC6FF");
            BossColor = BindColor(config, "Boss", "#FF3B3B");
            RaiderColor = BindColor(config, "Raider", "#FF9D2E");
            CultistColor = BindColor(config, "Cultist", "#B16BFF");
            RogueColor = BindColor(config, "Rogue", "#7CE577");
            ZombieColor = BindColor(config, "Zombie", "#8B0000");
            OtherColor = BindColor(config, "Other", "#FFFFFF");

            foreach (var entry in new[] { ScavColor, PmcColor, BossColor, RaiderColor, CultistColor, RogueColor, ZombieColor, OtherColor })
                entry.SettingChanged += OnColorChanged;
        }

        private static ConfigEntry<Color> BindColor(ConfigFile config, string name, string defaultValue)
        {
            return config.Bind(Colors, name, LifeForceSense.Colors.Parse(defaultValue),
                "Silhouette colour for this bot type.");
        }

        // Colour edits in the menu take effect on the next use, not next raid.
        private static void OnColorChanged(object sender, System.EventArgs e) => BotColors.Reset();
    }
}
