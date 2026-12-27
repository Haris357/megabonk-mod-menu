using System;
using MegabonkModMenu.Core;
using UnityEngine;

namespace MegabonkModMenu.UI
{
    /// <summary>
    /// The Unity component. Only Unity callbacks live here; everything else is in plain classes.
    /// </summary>
    public class ModMenu : MonoBehaviour
    {
        public ModMenu(IntPtr ptr) : base(ptr) { }

        void Update() => MenuUI.Update();
        void OnGUI() => MenuUI.OnGUI(); // hotkey + mouse position (IMGUI events always work)
    }

    /// <summary>Open/close logic, pausing, cursor handling and the half-second cheat tick.</summary>
    internal static class MenuUI
    {
        public static bool PauseWhileOpen = true;
        public static float GameSpeed = 1f;
        public static Vector2 MouseScreen; // bottom-left origin, like Input.mousePosition

        static bool open;
        static float nextTick;
        static CursorLockMode savedLock;
        static bool savedVisible;
        static float savedTimeScale = 1f;
        static bool pausedByUs;

        public static bool IsOpen => open;

        public static void Update()
        {
            if (open)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
                if (pausedByUs) Time.timeScale = 0f;
            }
            else if (GameSpeed != 1f && Time.timeScale > 0f)
            {
                Time.timeScale = GameSpeed;
            }

            MainMenuButton.Update();
            GameStyleMenu.Animate();
            if (open) GameStyleMenu.Refresh();

            if (Time.unscaledTime < nextTick) return;
            nextTick = Time.unscaledTime + 0.5f;
            try { Tick(); } catch (Exception e) { Plugin.Logger.LogDebug(e.Message); }
        }

        public static void OnGUI()
        {
            var ev = Event.current;
            if (ev == null) return;
            MouseScreen = new Vector2(ev.mousePosition.x, Screen.height - ev.mousePosition.y);
            if (ev.type == EventType.KeyDown && (ev.keyCode == KeyCode.F1 || ev.keyCode == KeyCode.Insert))
            {
                SetOpen(!open);
                ev.Use();
            }
        }

        public static void SetOpen(bool value)
        {
            if (value == open) return;
            if (value && !GameStyleMenu.EnsureBuilt()) return;
            open = value;

            if (open)
            {
                savedLock = Cursor.lockState;
                savedVisible = Cursor.visible;
                savedTimeScale = Time.timeScale;
                pausedByUs = PauseWhileOpen && Time.timeScale > 0f;
                if (pausedByUs) Time.timeScale = 0f;
                GameStyleMenu.Show();
            }
            else
            {
                if (pausedByUs) Time.timeScale = GameSpeed != 1f ? GameSpeed : savedTimeScale;
                pausedByUs = false;
                Cursor.lockState = savedLock;
                Cursor.visible = savedVisible;
                GameStyleMenu.Hide();
            }
        }

        public static void SetPauseWhileOpen(bool value)
        {
            PauseWhileOpen = value;
            if (!open) return;
            if (value && !pausedByUs && Time.timeScale > 0f) { savedTimeScale = Time.timeScale; pausedByUs = true; Time.timeScale = 0f; }
            else if (!value && pausedByUs) { pausedByUs = false; Time.timeScale = GameSpeed != 1f ? GameSpeed : savedTimeScale; }
        }

        static void Tick()
        {
            var inv = Game.Inventory();
            if (inv == null) return;

            if (Cheats.InfiniteRerolls)
                foreach (var f in new[] { "refreshes", "skips", "banishes" })
                    R.Set(inv, f, 99);

            if (Cheats.GodMode)
            {
                var hp = Game.Health();
                var max = R.Call(hp, "GetCombinedMaxHp");
                if (max != null) R.Call(hp, "Heal", max, false);
            }

            if (Cheats.FreezeEnemies)
                Game.SetEnemySpeed(0f);
        }
    }
}
