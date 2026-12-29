using System.Collections.Generic;
using Comfort.Common;
using EFT;
using EFT.Communications;
using EFT.HealthSystem;
using UnityEngine;

namespace LifeForceSense
{
    // Runs the ability: hotkey -> cooldown -> energy/hydration cost ->
    // optional tremor/concussion -> silhouette every living bot in radius.
    public class SenseController : MonoBehaviour
    {
        private static readonly Dictionary<Player, HighlightedBot> Highlighted = new Dictionary<Player, HighlightedBot>();

        private static float _activeUntil;
        private static float _cooldownUntil;
        private static Player _trackedPlayer;

        public SenseController(System.IntPtr pointer) : base(pointer) { }

        public static Routers.ServerConfig Config { get; set; } = new Routers.ServerConfig();

        public static bool IsActive => _activeUntil > Time.time;

        public static void Reset()
        {
            Clear();
            _activeUntil = 0f;
            _cooldownUntil = 0f;
        }

        public static void Clear()
        {
            foreach (var highlight in Highlighted.Values)
                highlight?.Remove();
            Highlighted.Clear();
            _activeUntil = 0f;
        }

        private void Update()
        {
            var world = Singleton<GameWorld>.Instance;
            var player = world?.MainPlayer;
            if (player == null || !player.IsYourPlayer || player.HealthController == null || !player.HealthController.IsAlive)
            {
                _trackedPlayer = null;
                if (Highlighted.Count > 0)
                    Clear();
                return;
            }

            // A new raid starts with a fresh local player: drop the previous raid's
            // silhouettes, cooldown and cached colours.
            if (player != _trackedPlayer)
            {
                Reset();
                BotColors.Reset();
                _trackedPlayer = player;
            }

            if (Time.time >= _activeUntil)
            {
                if (Highlighted.Count > 0)
                {
                    Clear();
                    ApplyDebuffs(player);
                }
            }
            else
            {
                Refresh(player, world);
            }

            if (!Settings.SenseKey.Value.IsDown())
                return;

            var cooldownLeft = _cooldownUntil - Time.time;
            if (cooldownLeft > 0f)
            {
                Notify("LifeForce Sense recharging: " + Mathf.CeilToInt(cooldownLeft) + "s");
                return;
            }

            Activate(player, world);
        }

        private static void Activate(Player player, GameWorld world)
        {
            var health = player.ActiveHealthController;
            if (health == null)
                return;

            var energyCost = Settings.EnergyCost.Value;
            var hydrationCost = Settings.HydrationCost.Value;
            if (health.Energy.Current < energyCost || health.Hydration.Current < hydrationCost)
            {
                Notify("Not enough energy or hydration");
                return;
            }

            health.ChangeEnergy(-energyCost);
            health.ChangeHydration(-hydrationCost);

            Clear();
            Highlight(player, world);
            _activeUntil = Time.time + Settings.Duration.Value;
            _cooldownUntil = _activeUntil + Settings.Cooldown.Value;
            Notify("LifeForce Sense: " + Highlighted.Count + " bot(s) sensed");
        }

        // Side effects are the aftermath: rolled once the sense has expired.
        private static void ApplyDebuffs(Player player)
        {
            var health = player.ActiveHealthController;
            if (health == null)
                return;

            // 5.0 keeps effect state per real body part; EBodyPart.Common is only a
            // query sentinel, so whole-body effects are attached to Head like Contusion.
            var candidates = new List<System.Action>();
            if (Random.Range(0, 100) < Settings.TremorChance.Value)
                candidates.Add(() => health.AddEffect<ActiveHealthController.Tremor>(EBodyPart.Head, workTime: Settings.TremorDuration.Value));
            if (Random.Range(0, 100) < Settings.ConcussionChance.Value)
                candidates.Add(() => health.AddEffect<ActiveHealthController.Contusion>(EBodyPart.Head, workTime: Settings.ConcussionDuration.Value));
            if (Random.Range(0, 100) < Settings.PainChance.Value)
                candidates.Add(() => health.AddEffect<ActiveHealthController.Pain>(EBodyPart.Head, workTime: Settings.PainDuration.Value));

            // Shuffle so the cap drops a random one when more than MaxDebuffs succeed.
            for (var i = candidates.Count - 1; i > 0; i--)
            {
                var j = Random.Range(0, i + 1);
                (candidates[i], candidates[j]) = (candidates[j], candidates[i]);
            }

            var applied = 0;
            foreach (var apply in candidates)
            {
                if (applied >= Settings.MaxDebuffs.Value)
                    break;
                apply();
                applied++;
            }
        }

        // Bots can spawn, die or move into range while the sense is active.
        private static void Refresh(Player player, GameWorld world)
        {
            var radius = Settings.Radius.Value;
            var origin = player.Position;

            var remove = new List<Player>();
            foreach (var pair in Highlighted)
            {
                var bot = pair.Key;
                if (bot == null || !bot.HealthController.IsAlive || Vector3.Distance(origin, bot.Position) > radius)
                    remove.Add(bot);
            }
            foreach (var bot in remove)
            {
                Highlighted[bot]?.Remove();
                Highlighted.Remove(bot);
            }

            Highlight(player, world);
        }

        private static void Highlight(Player player, GameWorld world)
        {
            var origin = player.Position;
            var radius = Settings.Radius.Value;

            foreach (var registered in world.RegisteredPlayers)
            {
                var bot = registered?.TryCast<Player>();
                if (bot == null || bot.IsYourPlayer || bot.HealthController == null || !bot.HealthController.IsAlive)
                    continue;
                if (Highlighted.ContainsKey(bot) || Vector3.Distance(origin, bot.Position) > radius)
                    continue;

                Highlighted[bot] = HighlightedBot.Create(bot, BotColors.For(BotCategory.Of(bot.Profile.Info.Settings.Role)));
            }
        }

        public static void Notify(string message)
        {
            NotificationManager.DisplayMessageNotification(message, ENotificationDurationType.Default, ENotificationIconType.Default);
        }
    }
}
