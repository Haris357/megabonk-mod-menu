using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using MegabonkModMenu.Core;
using MegabonkModMenu.UI;

namespace MegabonkModMenu
{
    /// <summary>BepInEx entry point: installs the game hooks and the menu component.</summary>
    [BepInPlugin(Guid, Name, Version)]
    public class Plugin : BasePlugin
    {
        public const string Guid = "com.haris357.megabonkmodmenu";
        public const string Name = "Megabonk Mod Menu";
        public const string Version = "1.1.0";

        internal static ManualLogSource Logger;
        internal static Harmony Harmony;

        public override void Load()
        {
            Logger = Log;
            Harmony = new Harmony(Guid);
            GameHooks.Apply();
            AddComponent<ModMenu>();
            Log.LogInfo($"{Name} {Version} loaded. Press F1 or Insert in game to open it.");
        }
    }
}
