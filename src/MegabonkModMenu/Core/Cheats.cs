using System.Collections.Generic;

namespace MegabonkModMenu.Core
{
    /// <summary>Everything the menu can switch on or tune. The game hooks read these values.</summary>
    internal static class Cheats
    {
        public static bool GodMode;
        public static bool InfiniteRerolls;
        public static bool FreezeEnemies;

        /// <summary>Always on: runs played with this mod are never sent to the online leaderboards.</summary>
        public static bool BlockLeaderboards = true;

        /// <summary>Stat name (game's EStat) to multiplier. 1 = unchanged.</summary>
        public static readonly Dictionary<string, float> Multipliers = new Dictionary<string, float>();

        /// <summary>Stat name (game's EStat) to flat bonus. 0 = unchanged.</summary>
        public static readonly Dictionary<string, float> Additive = new Dictionary<string, float>();

        public static readonly string[] MultStats =
        {
            "DamageMultiplier", "AttackSpeed", "MoveSpeedMultiplier", "SizeMultiplier",
            "PickupRange", "GoldIncreaseMultiplier", "XpIncreaseMultiplier", "SilverIncreaseMultiplier",
            "CritDamage", "DurationMultiplier", "ProjectileSpeedMultiplier", "JumpHeight",
            "KnockbackMultiplier", "Lifesteal", "MaxHealth", "HealthRegen",
            "EnemyAmountMultiplier", "EnemyHpMultiplier", "EnemySpeedMultiplier", "EnemyDamageMultiplier",
        };

        public static readonly string[] AddStats =
        {
            "Projectiles", "ProjectileBounces", "ExtraJumps", "CritChance",
        };

        static Cheats() => ResetStats();

        public static void ResetStats()
        {
            foreach (var s in MultStats) Multipliers[s] = 1f;
            foreach (var s in AddStats) Additive[s] = 0f;
        }
    }
}
