using System;
using Il2CppInterop.Runtime;
using MegabonkModMenu.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MegabonkModMenu.UI
{
    /// <summary>
    /// Adds a "MOD MENU" button to the game's main menu by cloning its Unlocks button,
    /// so the menu can be found without knowing the hotkey.
    /// </summary>
    internal static class MainMenuButton
    {
        static GameObject button;
        static float nextCheck;
        static bool failed;

        public static void Update()
        {
            if (failed || Time.unscaledTime < nextCheck) return;
            nextCheck = Time.unscaledTime + 1f;
            if (button != null) return;

            try { TryAdd(); }
            catch (Exception e)
            {
                failed = true; // don't spam the log every second
                Plugin.Logger.LogWarning("Couldn't add the main menu button: " + e.Message);
            }
        }

        static void TryAdd()
        {
            var menu = R.FindOne(R.T("MainMenu"));
            if (menu == null) return;
            var source = R.Get(menu, "btnUnlocks") as GameObject;
            if (source == null || !source.activeInHierarchy) return;

            var clone = UnityEngine.Object.Instantiate(source, source.transform.parent, false);
            clone.name = "BtnModMenu";
            clone.transform.SetSiblingIndex(source.transform.GetSiblingIndex() + 1);

            // Remove localisation so our label stays, and the game's own click logic.
            foreach (var c in clone.GetComponentsInChildren(Il2CppType.Of<Component>(), true))
            {
                if (c == null) continue;
                var n = c.GetIl2CppType().Name;
                if (n.Contains("Locali") || n == "MyButton") UnityEngine.Object.DestroyImmediate(c);
            }

            foreach (var c in clone.GetComponentsInChildren(Il2CppType.Of<TextMeshProUGUI>(), true))
            {
                var t = c?.TryCast<TextMeshProUGUI>();
                if (t != null) t.text = "MOD MENU";
            }

            var b = clone.GetComponentInChildren(Il2CppType.Of<Button>(), true)?.TryCast<Button>();
            if (b == null) { UnityEngine.Object.Destroy(clone); failed = true; return; }
            b.onClick = new Button.ButtonClickedEvent();
            b.onClick.AddListener((Action)(() => MenuUI.SetOpen(true)));

            // If the buttons aren't laid out automatically, place ours under the original.
            if (source.transform.parent.GetComponent(Il2CppType.Of<LayoutGroup>()) == null)
            {
                var rt = clone.GetComponent(Il2CppType.Of<RectTransform>())?.TryCast<RectTransform>();
                var srt = source.GetComponent(Il2CppType.Of<RectTransform>())?.TryCast<RectTransform>();
                if (rt != null && srt != null)
                    rt.anchoredPosition = srt.anchoredPosition - new Vector2(0, srt.rect.height * 1.15f);
            }

            button = clone;
            Plugin.Logger.LogInfo("Added MOD MENU button to the main menu.");
        }
    }
}
