using System;
using System.Collections.Generic;
using System.Reflection;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using SPTushonka.Reflection.Il2Cpp;
using UnityEngine;

namespace LifeForceSense
{
    [BepInPlugin(GUID, "LifeForceSense", VERSION)]
    [BepInDependency("com.sptushonka.core", "~5.0.0")]
    public class Plugin : BasePlugin
    {
        public const string GUID = "com.thewhiteripper.lifeforcesense";
        public const string VERSION = "1.1.0";

        public static ManualLogSource LogSource;

        public override void Load()
        {
            LogSource = Log;
            Settings.Init(Config);

            // The server file is the starting point for settings left at their
            // built-in default; anything changed in the menu is kept as-is.
            var serverConfig = Routers.GetConfig();
            if (serverConfig != null)
            {
                Seed(Settings.Radius, serverConfig.radius);
                Seed(Settings.Cooldown, serverConfig.cooldown);
                Seed(Settings.Duration, serverConfig.duration);
                Seed(Settings.TremorChance, (int)Math.Round(serverConfig.tremorChance));
                Seed(Settings.ConcussionChance, (int)Math.Round(serverConfig.concussionChance));
                Seed(Settings.PainChance, (int)Math.Round(serverConfig.painChance));
                Seed(Settings.MaxDebuffs, serverConfig.maxDebuffs);
                Seed(Settings.TremorDuration, serverConfig.tremorDuration);
                Seed(Settings.ConcussionDuration, serverConfig.concussionDuration);
                Seed(Settings.PainDuration, serverConfig.painDuration);
                Seed(Settings.HydrationCost, serverConfig.hydrationCost);
                Seed(Settings.EnergyCost, serverConfig.energyCost);

                SeedColor(Settings.ScavColor, serverConfig.colors, "scav");
                SeedColor(Settings.PmcColor, serverConfig.colors, "pmc");
                SeedColor(Settings.BossColor, serverConfig.colors, "boss");
                SeedColor(Settings.RaiderColor, serverConfig.colors, "raider");
                SeedColor(Settings.CultistColor, serverConfig.colors, "cultist");
                SeedColor(Settings.RogueColor, serverConfig.colors, "rogue");
                SeedColor(Settings.ZombieColor, serverConfig.colors, "zombie");
                SeedColor(Settings.OtherColor, serverConfig.colors, "other");
            }

            // Custom MonoBehaviours must be registered with Il2Cpp before AddComponent.
            Il2CppInjection.RegisterAll(Assembly.GetExecutingAssembly(), Log);
            AddComponent<SenseController>();

            LogSource.LogInfo("LifeForceSense " + VERSION + " loaded");
        }

        private static void Seed<T>(ConfigEntry<T> entry, T serverValue)
        {
            if (EqualityComparer<T>.Default.Equals(entry.Value, (T)entry.DefaultValue))
                entry.Value = serverValue;
        }

        private static void SeedColor(ConfigEntry<Color> entry, Dictionary<string, string> colors, string category)
        {
            string value;
            if (colors == null || !colors.TryGetValue(category, out value) || string.IsNullOrEmpty(value))
                return;
            if (entry.Value == (Color)entry.DefaultValue)
                entry.Value = Colors.Parse(value);
        }
    }
}
