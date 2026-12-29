using System;
using System.Collections.Generic;
using System.Text.Json;
using SPTushonka.Common.Http;

namespace LifeForceSense
{
    // Server mod interaction; falls back to embedded defaults when the server mod is absent.
    public class Routers
    {
        private static bool _serverAvailable = true;

        private static readonly JsonSerializerOptions ReadOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            IncludeFields = true,
        };

        public class ServerConfig
        {
            public float radius = 100f;
            public float cooldown = 30f;
            public float tremorChance = 30f;
            public float concussionChance = 25f;
            public float painChance = 20f;
            public int maxDebuffs = 2;
            public float tremorDuration = 10f;
            public float concussionDuration = 10f;
            public float painDuration = 10f;
            public float hydrationCost = 15f;
            public float energyCost = 10f;
            public float duration = 10f;
            public Dictionary<string, string> colors = new Dictionary<string, string>
            {
                { "scav", "#F4CE42" },
                { "pmc", "#4AC6FF" },
                { "boss", "#FF3B3B" },
                { "raider", "#FF9D2E" },
                { "cultist", "#B16BFF" },
                { "rogue", "#7CE577" },
                { "zombie", "#8B0000" },
                { "other", "#FFFFFF" },
            };
        }

        public static ServerConfig GetConfig()
        {
            var config = new ServerConfig();
            try
            {
                var json = RequestHandler.GetJson("/lifeforcesense/config");
                var loaded = JsonSerializer.Deserialize<ServerConfig>(json, ReadOptions);
                if (loaded != null)
                    config = loaded;
            }
            catch (Exception ex)
            {
                if (_serverAvailable)
                {
                    _serverAvailable = false;
                    Plugin.LogSource.LogWarning(
                        "LifeForceSense server mod not reachable (" + ex.Message + "). Using offline defaults.");
                }
            }
            return config;
        }
    }
}
