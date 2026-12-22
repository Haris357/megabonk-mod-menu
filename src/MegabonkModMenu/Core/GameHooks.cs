using System;
using System.Linq;
using System.Reflection;
using HarmonyLib;

namespace MegabonkModMenu.Core
{
    /// <summary>Harmony hooks into the game: god mode, leaderboard blocking and stat changes.</summary>
    internal static class GameHooks
    {
        const BindingFlags All = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static;

        [ThreadStatic] static int statDepth;

        public static void Apply()
        {
            // God mode: block every way the player takes damage or dies.
            PatchPrefix("PlayerHealth", nameof(BlockIfGod), "DamagePlayer", "DamagePlayerExternal", "KillPlayer", "PlayerDied");

            // Never send scores to the online leaderboards while this mod is loaded.
            PatchPrefix("SteamLeaderboardsManagerNew", nameof(BlockLeaderboard), "QueueLeaderboardUpload", "UploadLeaderboardScore");

            // Stat changes: wrap the stat getters on PlayerStatsNew.
            var eStat = R.T("EStat");
            var statsType = R.T("PlayerStatsNew");
            if (statsType == null || eStat == null) return;

            var getters = statsType.GetMethods(All)
                .Where(m => (m.Name == "GetStat" || m.Name == "GetRawStat" || m.Name == "GetUnclampedStat")
                            && m.ReturnType == typeof(float)
                            && m.GetParameters().Length == 1
                            && m.GetParameters()[0].ParameterType == eStat);
            foreach (var m in getters)
            {
                try
                {
                    Plugin.Harmony.Patch(m,
                        prefix: new HarmonyMethod(typeof(GameHooks), nameof(StatPrefix)),
                        postfix: new HarmonyMethod(typeof(GameHooks), nameof(StatPostfix)));
                    Plugin.Logger.LogInfo($"Stat hook on PlayerStatsNew.{m.Name}");
                }
                catch (Exception e) { Plugin.Logger.LogWarning($"Could not hook {m.Name}: {e.Message}"); }
            }
        }

        static void PatchPrefix(string typeName, string prefix, params string[] methods)
        {
            var t = R.T(typeName);
            if (t == null) return;
            foreach (var name in methods)
                foreach (var m in t.GetMethods(All).Where(x => x.Name == name))
                {
                    try
                    {
                        Plugin.Harmony.Patch(m, prefix: new HarmonyMethod(typeof(GameHooks), prefix));
                        Plugin.Logger.LogInfo($"Hooked {typeName}.{name}");
                    }
                    catch (Exception e) { Plugin.Logger.LogWarning($"Could not hook {typeName}.{name}: {e.Message}"); }
                }
        }

        static bool BlockIfGod() => !Cheats.GodMode;
        static bool BlockLeaderboard() => !Cheats.BlockLeaderboards;

        static void StatPrefix() => statDepth++;

        // Only adjust the outermost stat call, so getters that call each other don't stack the change.
        static void StatPostfix(Assets.Scripts.Menu.Shop.EStat __0, ref float __result)
        {
            statDepth--;
            if (statDepth > 0) return;
            var name = __0.ToString();
            if (Cheats.Multipliers.TryGetValue(name, out var mul) && mul != 1f) __result *= mul;
            if (Cheats.Additive.TryGetValue(name, out var add) && add != 0f) __result += add;
        }
    }
}
