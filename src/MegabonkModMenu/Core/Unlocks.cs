using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace MegabonkModMenu.Core
{
    /// <summary>
    /// Unlocks content through the game's own progression save (the same data the game writes when you earn things),
    /// then asks the game to save. Works from the main menu; no run needed.
    /// </summary>
    internal static class Unlocks
    {
        [Flags]
        public enum What
        {
            Heroes = 1,        // characters and their skins
            Gear = 2,          // weapons, tomes and items
            Hats = 4,
            Achievements = 8,  // all achievements, completed and claimed
            Shop = 16,         // every shop upgrade at max level
            HeroXp = 32,       // max XP on every hero
            All = Heroes | Gear | Hats | Achievements | Shop | HeroXp,
        }

        static object SaveManager() => R.Get(R.T("SaveManager"), "Instance");
        static object DataManager() => R.Get(R.T("DataManager"), "Instance");
        public static object Progression() => R.Get(SaveManager(), "progression");
        public static bool Ready() => Progression() != null && DataManager() != null;

        /// <summary>Iterate an Il2Cpp List of game objects via reflection.</summary>
        static IEnumerable<object> Each(object list)
        {
            if (list == null) yield break;
            int count = R.Get(list, "Count") is int c ? c : 0;
            for (int i = 0; i < count; i++)
            {
                var item = R.Call(list, "get_Item", i);
                if (item != null) yield return item;
            }
        }

        static IEnumerable<object> Data(params string[] lists)
        {
            var dm = DataManager();
            foreach (var l in lists)
                foreach (var o in Each(R.Get(dm, l)))
                    yield return o;
        }

        static int Purchase(IEnumerable<object> unlockables)
        {
            var purchases = R.Get(Progression(), "purchases");
            int n = 0;
            foreach (var u in unlockables)
            {
                if (R.Call(u, "GetInternalName") is string id && !string.IsNullOrEmpty(id) && R.Call(purchases, "Add", id) is bool added && added) n++;
            }
            return n;
        }

        /// <summary>Unlocks the chosen groups and saves. Returns a short summary.</summary>
        public static string Unlock(What what)
        {
            var prog = Progression();
            if (prog == null) return "Save not loaded yet.";
            Backup();
            var done = new List<string>();

            if (what.HasFlag(What.Achievements))
            {
                var ach = R.Get(prog, "achievements");
                var claimed = R.Get(prog, "claimedAchievements");
                int n = 0;
                foreach (var a in Data("unsortedAchievements"))
                {
                    if (!(R.Get(a, "internalName") is string id) || string.IsNullOrEmpty(id)) continue;
                    if (R.Call(ach, "Add", id) is bool added && added) n++;
                    R.Call(claimed, "Add", id);
                }
                done.Add($"{n} achievements");
            }

            if (what.HasFlag(What.Heroes)) done.Add($"{Purchase(Data("unsortedCharacterData", "unsortedSkins"))} heroes/skins");
            if (what.HasFlag(What.Gear)) done.Add($"{Purchase(Data("unsortedWeapons", "unsortedTomes", "unsortedItems"))} weapons/tomes/items");
            if (what.HasFlag(What.Hats)) done.Add($"{Purchase(Data("unsortedHats"))} hats");

            if (what.HasFlag(What.All))
            {
                // anything else the game lists as unlockable (maps, extra slots, ...)
                Purchase(Data("unsortedUnlockables"));
                R.Call(R.Get(prog, "inactivated"), "Clear");
            }

            if (what.HasFlag(What.Shop))
            {
                var shop = R.Get(prog, "shopItems");
                int n = 0;
                foreach (var s in Data("unsortedShopItems"))
                {
                    var key = R.Get(s, "eShopItem");
                    var max = R.Call(s, "GetMaxLevel") ?? R.Get(s, "maxLevel");
                    if (key == null || max == null) continue;
                    R.Call(shop, "set_Item", key, max);
                    n++;
                }
                Purchase(Data("unsortedShopItems"));
                done.Add($"{n} shop upgrades maxed");
            }

            if (what.HasFlag(What.HeroXp))
            {
                int n = 0;
                var eChar = R.T("ECharacter");
                foreach (var e in eChar == null ? Array.Empty<object>() : (IEnumerable<object>)Enum.GetValues(eChar).Cast<object>())
                {
                    var cp = R.Call(prog, "GetCharacterProgression", e);
                    if (cp == null) continue;
                    R.Set(cp, "xp", 1000000);
                    n++;
                }
                done.Add($"{n} heroes at max XP");
            }

            Save();
            return "Unlocked " + string.Join(", ", done) + ". Saved.";
        }

        public static void AddSilver(int amount)
        {
            R.Call(Progression(), "AddSilver", amount);
            Save();
        }

        public static void Save() => R.Call(SaveManager(), "SaveProgression");

        // ---------- backup / restore ----------

        static string ProgressionPath() => R.Call(SaveManager(), "GetProgressionPath") as string;
        static string BackupPath() { var p = ProgressionPath(); return p == null ? null : p + ".modmenu-backup"; }

        public static bool HasBackup() { var b = BackupPath(); return b != null && File.Exists(b); }

        /// <summary>Copies the progression save once, before the first unlock. Later unlocks keep the original copy.</summary>
        static void Backup()
        {
            try
            {
                var src = ProgressionPath(); var dst = BackupPath();
                if (src != null && File.Exists(src) && !File.Exists(dst))
                {
                    File.Copy(src, dst);
                    Plugin.Logger.LogInfo($"Progression backed up to {dst}");
                }
            }
            catch (Exception e) { Plugin.Logger.LogWarning("Backup failed: " + e.Message); }
        }

        /// <summary>Puts the backed-up save back and reloads it. Restarting the game afterwards is safest.</summary>
        public static string Restore()
        {
            var src = BackupPath(); var dst = ProgressionPath();
            if (src == null || !File.Exists(src)) return "No backup found.";
            File.Copy(src, dst, true);
            if (File.Exists(dst + ".bak")) File.Copy(src, dst + ".bak", true);
            R.Call(SaveManager(), "Load", false);
            File.Delete(src);
            return "Save restored. Restart the game to be safe.";
        }
    }
}
