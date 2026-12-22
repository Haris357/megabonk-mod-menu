namespace MegabonkModMenu.Core
{
    /// <summary>Shortcuts to the current run's player objects. All return null outside a run.</summary>
    internal static class Game
    {
        public static object GameManager()
        {
            var t = R.T("GameManager");
            return R.Get(t, "Instance") ?? R.FindOne(t);
        }

        public static object Inventory() => R.Call(GameManager(), "GetPlayerInventory");
        public static object Health() => R.Get(Inventory(), "playerHealth");
        public static bool InRun() => Inventory() != null;

        public static void AddGold(int amount) => R.Call(Inventory(), "ChangeGold", amount);
        public static void AddXp(int amount) => R.Call(Inventory(), "AddXp", amount);
        public static void AddSilver(int amount) => R.Call(Inventory(), "AddSilver", amount);
        public static void AddLevels(int count) { for (int i = 0; i < count; i++) R.Call(Inventory(), "AddLevel"); }

        public static void FullHeal()
        {
            var hp = Health();
            R.Call(hp, "Heal", R.Call(hp, "GetCombinedMaxHp") ?? 100000, false);
        }

        public static void SetEnemySpeed(float multiplier)
        {
            foreach (var e in R.FindAll(R.T("Enemy"))) R.Call(e, "SetSpeedMultiplier", multiplier);
        }

        /// <summary>Kills every living enemy. Returns how many were killed.</summary>
        public static int KillAllEnemies()
        {
            int n = 0;
            foreach (var e in R.FindAll(R.T("Enemy")))
            {
                if (R.Call(e, "IsDeadOrDyingNextFrame") is bool dead && dead) continue;
                R.Call(e, "Kill", "ModMenu");
                n++;
            }
            return n;
        }
    }
}
