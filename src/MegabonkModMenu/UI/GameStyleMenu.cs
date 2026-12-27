using System;
using System.Collections.Generic;
using System.Linq;
using Il2CppInterop.Runtime;
using TMPro;
using MegabonkModMenu.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace MegabonkModMenu.UI
{
    /// <summary>Visual style copied from the game's own windows, buttons, fonts, icons and sounds.</summary>
    internal class UiStyle
    {
        public TMP_FontAsset TitleFont, BodyFont;
        public TMP_SpriteAsset InlineIcons;

        public Sprite WindowSprite; public Color WindowColor = new Color(0.07f, 0.07f, 0.09f, 0.96f); public float WindowPpu = 1f;
        public Sprite ButtonSprite; public Color ButtonColor = new Color(0.16f, 0.16f, 0.2f, 1f); public float ButtonPpu = 1f;
        public Sprite PanelSprite; public Color PanelColor = new Color(1f, 1f, 1f, 0.06f); public float PanelPpu = 1f;
        public Sprite ArrowSprite;
        public Color TitleColor = new Color(1f, 0.82f, 0.3f, 1f);
        public Color Text = Color.white;
        public Color Muted = new Color(1f, 1f, 1f, 0.6f);
        public Color Gold = new Color(0.934f, 0.787f, 0f, 1f);   // the game's gold text colour
        public Color Xp = new Color(0f, 0.872f, 1f, 1f);         // the game's XP text colour
        public Color On = new Color(0.4f, 0.9f, 0.4f, 1f);
        public Color Off = new Color(0.9f, 0.35f, 0.35f, 1f);
        public float ButtonTextSize = 26;

        public AudioClip ClickSfx, HoverSfx;
        public readonly Dictionary<string, Texture> Icons = new Dictionary<string, Texture>(StringComparer.OrdinalIgnoreCase);
        public readonly Dictionary<string, List<string>> IconsByCategory = new Dictionary<string, List<string>>();
    }

    internal static class GameStyleMenu
    {
        static UiStyle S = new UiStyle();

        static GameObject root;
        static CanvasGroup group;
        static RectTransform window;
        static TextMeshProUGUI statusText;
        static AudioSource audio;
        static RectTransform arrow;
        static readonly List<GameObject> pages = new List<GameObject>();
        static readonly List<(Image img, TextMeshProUGUI txt)> tabButtons = new List<(Image, TextMeshProUGUI)>();
        static readonly List<Action> refreshers = new List<Action>();
        static readonly List<RectTransform> hoverables = new List<RectTransform>();
        static RectTransform hovered;
        static int tab;

        static float animT; static int animDir;
        const float AnimTime = 0.14f;
        const float W = 1040, H = 800, Pad = 44;

        static readonly float[] MultSteps = { 0f, 0.1f, 0.25f, 0.5f, 0.75f, 1f, 1.5f, 2f, 3f, 5f, 10f, 25f, 50f, 100f, 1000f };
        static readonly float[] AddSteps = { 0f, 1f, 2f, 3f, 5f, 10f, 20f, 50f };
        static readonly float[] CritSteps = { 0f, 0.1f, 0.25f, 0.5f, 0.75f, 1f };
        static readonly float[] SpeedSteps = { 0.1f, 0.25f, 0.5f, 0.75f, 1f, 1.5f, 2f, 3f, 5f };

        // stat -> (display name, icon category, icon keywords)
        static readonly Dictionary<string, (string name, string cat, string[] keys)> StatInfo = new Dictionary<string, (string, string, string[])>
        {
            ["DamageMultiplier"] = ("Damage", "TomeData", new[] { "Damage" }),
            ["AttackSpeed"] = ("Attack Speed", "TomeData", new[] { "Cooldown", "AttackSpeed" }),
            ["MoveSpeedMultiplier"] = ("Move Speed", "TomeData", new[] { "Agility", "Movement", "MoveSpeed" }),
            ["SizeMultiplier"] = ("Size", "TomeData", new[] { "Size" }),
            ["PickupRange"] = ("Pickup Range", "TomeData", new[] { "Attraction", "Magnet" }),
            ["GoldIncreaseMultiplier"] = ("Gold Gain", "TomeData", new[] { "Golden", "Gold" }),
            ["XpIncreaseMultiplier"] = ("XP Gain", "TomeData", new[] { "Xp" }),
            ["SilverIncreaseMultiplier"] = ("Silver Gain", "TomeData", new[] { "Silver" }),
            ["CritDamage"] = ("Crit Damage", "TomeData", new[] { "Precision", "Crit" }),
            ["DurationMultiplier"] = ("Duration", "TomeData", new[] { "Duration" }),
            ["ProjectileSpeedMultiplier"] = ("Projectile Speed", "TomeData", new[] { "ProjectileSpeed", "Speed" }),
            ["JumpHeight"] = ("Jump Height", "ItemData", new[] { "Feathers", "FlappyFeathers" }),
            ["KnockbackMultiplier"] = ("Knockback", "TomeData", new[] { "Knockback" }),
            ["Lifesteal"] = ("Lifesteal", "TomeData", new[] { "Blood", "Lifesteal" }),
            ["MaxHealth"] = ("Max HP", "TomeData", new[] { "Health", "Hp" }),
            ["HealthRegen"] = ("HP Regen", "TomeData", new[] { "Regen" }),
            ["EnemyAmountMultiplier"] = ("Enemy Amount", "TomeData", new[] { "Cursed", "Curse" }),
            ["EnemyHpMultiplier"] = ("Enemy HP", "ItemData", new[] { "CursedDoll" }),
            ["EnemySpeedMultiplier"] = ("Enemy Speed", "ItemData", new[] { "TurboSocks" }),
            ["EnemyDamageMultiplier"] = ("Enemy Damage", "ItemData", new[] { "DemonBlade" }),
            ["Projectiles"] = ("+ Projectiles", "TomeData", new[] { "Quantity" }),
            ["ProjectileBounces"] = ("+ Bounces", "WeaponData", new[] { "Bananarang" }),
            ["ExtraJumps"] = ("+ Jumps", "ItemData", new[] { "Feathers", "FlappyFeathers" }),
            ["CritChance"] = ("+ Crit Chance", "TomeData", new[] { "Precision", "Crit" }),
        };

        // ================= lifecycle =================

        public static bool EnsureBuilt()
        {
            if (root != null) return true;
            try { LoadStyle(); Build(); return true; }
            catch (Exception e) { Plugin.Logger.LogError("Could not build mod menu: " + e); root = null; return false; }
        }

        public static void Show()
        {
            root.SetActive(true);
            animDir = 1;
            SelectTab(tab);
            if (EventSystem.current == null)
            {
                var es = new GameObject("ModMenuEventSystem");
                Object.DontDestroyOnLoad(es);
                es.AddComponent<EventSystem>();
                es.AddComponent<StandaloneInputModule>();
            }
            Play(S.ClickSfx);
        }

        public static void Hide() { animDir = -1; Play(S.ClickSfx); }

        public static void Animate()
        {
            if (root == null || animDir == 0) return;
            animT = Mathf.Clamp01(animT + animDir * Time.unscaledDeltaTime / AnimTime);
            float e = 1f - Mathf.Pow(1f - animT, 3f);
            group.alpha = e;
            window.localScale = Vector3.one * Mathf.Lerp(0.9f, 1f, e);
            group.interactable = group.blocksRaycasts = animDir > 0;
            if (animT >= 1f && animDir > 0) animDir = 0;
            if (animT <= 0f && animDir < 0) { animDir = 0; root.SetActive(false); }
        }

        public static void Refresh()
        {
            foreach (var r in refreshers) { try { r(); } catch { } }
            UpdateHover();
        }

        static void UpdateHover()
        {
            RectTransform now = null;
            foreach (var h in hoverables)
                if (h != null && h.gameObject.activeInHierarchy && RectTransformUtility.RectangleContainsScreenPoint(h, MenuUI.MouseScreen, null)) { now = h; break; }
            if (now == hovered) return;
            hovered = now;
            if (arrow == null) return;
            if (now == null) { arrow.gameObject.SetActive(false); return; }
            arrow.SetParent(now, false);
            arrow.anchorMin = Vector2.zero; arrow.anchorMax = Vector2.one; arrow.pivot = new Vector2(0.5f, 0.5f);
            arrow.offsetMin = new Vector2(-12, -10); arrow.offsetMax = new Vector2(12, 10);
            arrow.gameObject.SetActive(true);
            Play(S.HoverSfx, 0.6f);
        }

        static void Play(AudioClip clip, float vol = 1f)
        {
            if (audio == null || clip == null) return;
            try { audio.PlayOneShot(clip, vol); } catch { }
        }

        // ================= copy the game's style =================

        static T Comp<T>(Component c) where T : Component => c == null ? null : c.GetComponent(Il2CppType.Of<T>())?.TryCast<T>();

        static IEnumerable<T> All<T>() where T : Object => Resources.FindObjectsOfTypeAll<T>().Where(x => x != null);

        static string PathOf(Transform t)
        {
            var parts = new List<string>();
            for (int i = 0; t != null && i < 6; i++, t = t.parent) parts.Add(t.name);
            parts.Reverse();
            return string.Join("/", parts);
        }

        static bool UnderWindow(Transform t)
        {
            for (; t != null; t = t.parent) if (t.name.StartsWith("W_")) return true;
            return false;
        }

        static void Try(string what, Action a)
        {
            try { a(); }
            catch (Exception e) { Plugin.Logger.LogWarning($"[style] {what} failed: {e.GetType().Name}: {e.Message}"); }
        }

        static void LoadStyle()
        {
            List<Sprite> sprites = new List<Sprite>();
            List<Image> images = new List<Image>();
            List<AudioClip> clips = new List<AudioClip>();
            Image winImg = null, btnImg = null, panelImg = null;
            TextMeshProUGUI btnTxt = null;
            Sprite Find(params string[] names) => names.Select(n => sprites.FirstOrDefault(s => s.name == n)).FirstOrDefault(s => s != null);

            // Fonts: Alagard for titles and buttons, Pixter Granular for body text (what the game uses).
            Try("fonts", () =>
            {
                var fonts = All<TMP_FontAsset>().ToList();
                S.TitleFont = fonts.FirstOrDefault(f => f.name == "alagard SDF") ?? TMP_Settings.defaultFontAsset;
                S.BodyFont = fonts.FirstOrDefault(f => f.name == "Pixter Granular SDF") ?? S.TitleFont;
            });

            // The game's inline icon sheet (<sprite name=gold> etc.).
            Try("inline icons", () =>
            {
                var withIcons = All<TextMeshProUGUI>().FirstOrDefault(t => t.spriteAsset != null && (t.text ?? "").Contains("sprite name=gold"));
                S.InlineIcons = withIcons?.spriteAsset ?? TMP_Settings.defaultSpriteAsset;
            });

            Try("sprites", () => { sprites = All<Sprite>().ToList(); S.ArrowSprite = Find("BorderSelectionArrow"); });
            Try("images", () => images = All<Image>().Where(i => i.sprite != null).ToList());

            // Window frame: the biggest bordered image inside the game's W_ windows (even closed ones).
            Try("window", () =>
            {
                winImg = images.Where(i => UnderWindow(i.transform) && (i.sprite.name.StartsWith("Border") || i.sprite.name.StartsWith("background") || i.sprite.name.StartsWith("Window")) && i.color.a > 0.5f)
                               .OrderByDescending(i => i.rectTransform.rect.width * i.rectTransform.rect.height).FirstOrDefault();
                if (winImg != null) { S.WindowSprite = winImg.sprite; S.WindowColor = winImg.color; S.WindowPpu = winImg.pixelsPerUnitMultiplier; }
            });
            if (S.WindowSprite == null) S.WindowSprite = Find("BorderWindow", "BorderOnlyWithShadow", "BorderNew");

            // Buttons: the image on the game's own MyButton components.
            Try("buttons", () =>
            {
                foreach (var typeName in new[] { "MyButtonNew", "MyButton" })
                {
                    var t = R.T(typeName);
                    if (t == null) continue;
                    foreach (var o in Resources.FindObjectsOfTypeAll(Il2CppType.From(t)))
                    {
                        var comp = o.TryCast<Component>();
                        if (comp == null) continue;
                        var img = Comp<Image>(comp);
                        if (img == null || img.sprite == null || img.color.a < 0.5f) continue;
                        btnImg = img;
                        Try("button text", () => btnTxt = comp.GetComponentInChildren(Il2CppType.Of<TextMeshProUGUI>(), true)?.TryCast<TextMeshProUGUI>());
                        break;
                    }
                    if (btnImg != null) break;
                }
                if (btnImg != null) { S.ButtonSprite = btnImg.sprite; S.ButtonColor = btnImg.color; S.ButtonPpu = btnImg.pixelsPerUnitMultiplier; }
                if (btnTxt != null) { if (btnTxt.color.a > 0.5f) S.Text = btnTxt.color; S.ButtonTextSize = Mathf.Clamp(btnTxt.fontSize, 20, 34); }
            });
            if (S.ButtonSprite == null) S.ButtonSprite = Find("BorderNew", "Border", "BorderSimple");

            // Inner panels: a second, smaller bordered image in windows.
            Try("panel", () =>
            {
                panelImg = images.Where(i => UnderWindow(i.transform) && i != winImg && i.sprite.name.StartsWith("Border") && Comp<Button>(i) == null)
                                 .OrderByDescending(i => i.rectTransform.rect.width * i.rectTransform.rect.height).FirstOrDefault();
                if (panelImg != null) { S.PanelSprite = panelImg.sprite; S.PanelColor = panelImg.color; S.PanelPpu = panelImg.pixelsPerUnitMultiplier; }
            });
            if (S.PanelSprite == null) S.PanelSprite = Find("BorderOnly", "BorderSimple");

            // Window titles: biggest Alagard text inside a W_ window.
            Try("title", () =>
            {
                var title = All<TextMeshProUGUI>().Where(t => UnderWindow(t.transform) && t.font == S.TitleFont).OrderByDescending(t => t.fontSize).FirstOrDefault();
                if (title != null && title.color.a > 0.5f) S.TitleColor = title.color;
            });

            // Item / weapon / tome / hero / map / shop icons from the game's data.
            foreach (var cat in new[] { "ItemData", "WeaponData", "TomeData", "CharacterData", "MapData", "ShopItemData", "PassiveData", "HatData" })
            {
                Try("icons " + cat, () =>
                {
                    var t = R.T(cat);
                    if (t == null) return;
                    var list = new List<string>();
                    foreach (var o in Resources.FindObjectsOfTypeAll(Il2CppType.From(t)))
                    {
                        var wrapped = Activator.CreateInstance(t, o.Pointer);
                        if (R.Get(wrapped, "icon") is Texture tex && tex != null)
                        {
                            S.Icons[cat + ":" + o.name] = tex;
                            list.Add(o.name);
                        }
                    }
                    S.IconsByCategory[cat] = list;
                });
            }

            // UI sounds.
            Try("sounds", () =>
            {
                clips = All<AudioClip>().ToList();
                AudioClip Clip(params string[] keys) => keys.Select(k => clips.FirstOrDefault(c => c.name.IndexOf(k, StringComparison.OrdinalIgnoreCase) >= 0)).FirstOrDefault(c => c != null);
                S.ClickSfx = Clip("MenuClick", "ui_click", "click", "confirm");
                S.HoverSfx = Clip("menuMove", "ui_hover", "highlight", "navigate");
            });

            Try("log", () =>
            {
                Plugin.Logger.LogInfo($"[style] fonts: title={S.TitleFont?.name} body={S.BodyFont?.name} icons={S.InlineIcons?.name}");
                Plugin.Logger.LogInfo($"[style] window: {(winImg != null ? PathOf(winImg.transform) : "-")} sprite={S.WindowSprite?.name} color={S.WindowColor} ppu={S.WindowPpu}");
                Plugin.Logger.LogInfo($"[style] button: {(btnImg != null ? PathOf(btnImg.transform) : "-")} sprite={S.ButtonSprite?.name} color={S.ButtonColor} ppu={S.ButtonPpu} text={S.Text} size={S.ButtonTextSize}");
                Plugin.Logger.LogInfo($"[style] panel: {(panelImg != null ? PathOf(panelImg.transform) : "-")} sprite={S.PanelSprite?.name} color={S.PanelColor}");
                Plugin.Logger.LogInfo($"[style] title color={S.TitleColor}  sfx click={S.ClickSfx?.name} hover={S.HoverSfx?.name}");
                foreach (var kv in S.IconsByCategory) Plugin.Logger.LogInfo($"[style] icons {kv.Key} ({kv.Value.Count}): {string.Join(", ", kv.Value.Take(80))}");
            });
            Try("log inline", () => { if (S.InlineIcons != null) Plugin.Logger.LogInfo("[style] inline icons: " + string.Join(", ", S.InlineIcons.spriteCharacterTable.ToArray().Select(c => c.name))); });
            Try("log sfx", () => Plugin.Logger.LogInfo("[style] ui sfx candidates: " + string.Join(", ", clips.Select(c => c.name).Where(n => n.IndexOf("ui", StringComparison.OrdinalIgnoreCase) >= 0 || n.IndexOf("click", StringComparison.OrdinalIgnoreCase) >= 0 || n.IndexOf("button", StringComparison.OrdinalIgnoreCase) >= 0 || n.IndexOf("menu", StringComparison.OrdinalIgnoreCase) >= 0).Take(60))));
            Try("log windows", () => Plugin.Logger.LogInfo("[style] game windows: " + string.Join(", ", All<Transform>().Where(t => t.name.StartsWith("W_")).Select(t => t.name).Distinct().Take(60))));
        }

        static Texture Icon(string cat, params string[] keys)
        {
            if (!S.IconsByCategory.TryGetValue(cat, out var names)) return null;
            foreach (var k in keys)
            {
                var exact = names.FirstOrDefault(n => Norm(n) == Norm(k) || Norm(n) == Norm(cat.Replace("Data", "") + k));
                if (exact != null) return S.Icons[cat + ":" + exact];
            }
            foreach (var k in keys)
            {
                var part = names.FirstOrDefault(n => Norm(n).Contains(Norm(k)));
                if (part != null) return S.Icons[cat + ":" + part];
            }
            return null;
        }

        static string Norm(string s) => new string(s.Where(char.IsLetterOrDigit).ToArray()).ToLowerInvariant();

        static string Inline(string name) => S.InlineIcons != null ? $"<sprite name={name}> " : "";

        // ================= building blocks =================

        static RectTransform Rect(Transform parent, string name, float x, float y, float w, float h)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0, 1);
            rt.pivot = new Vector2(0, 1);
            rt.anchoredPosition = new Vector2(x, -y);
            rt.sizeDelta = new Vector2(w, h);
            return rt;
        }

        static Image Img(RectTransform rt, Sprite sprite, Color color, float ppu = 1f)
        {
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = sprite;
            img.color = color;
            if (sprite != null && sprite.border.sqrMagnitude > 0) { img.type = Image.Type.Sliced; img.pixelsPerUnitMultiplier = ppu; }
            img.raycastTarget = false;
            return img;
        }

        static RawImage IconImg(Transform parent, Texture tex, float x, float y, float size)
        {
            if (tex == null) return null;
            var rt = Rect(parent, "Icon", x, y, size, size);
            var ri = rt.gameObject.AddComponent<RawImage>();
            ri.texture = tex;
            ri.raycastTarget = false;
            return ri;
        }

        static TextMeshProUGUI Txt(Transform parent, string text, float x, float y, float w, float h, float size, Color color,
                                   TextAlignmentOptions align = TextAlignmentOptions.Left, bool title = false)
        {
            var rt = Rect(parent, "Text", x, y, w, h);
            var t = rt.gameObject.AddComponent<TextMeshProUGUI>();
            var f = title ? S.TitleFont : S.BodyFont;
            if (f != null) t.font = f;
            if (S.InlineIcons != null) t.spriteAsset = S.InlineIcons;
            t.text = text;
            t.fontSize = size;
            t.color = color;
            t.alignment = align;
            t.raycastTarget = false;
            t.richText = true;
            return t;
        }

        static (Image img, TextMeshProUGUI txt) Btn(Transform parent, string label, float x, float y, float w, float h, Action onClick, float size = 0, Texture icon = null)
        {
            var rt = Rect(parent, "Button " + label, x, y, w, h);
            var img = Img(rt, S.ButtonSprite, Color.white, S.ButtonPpu);
            img.raycastTarget = true;
            var b = rt.gameObject.AddComponent<Button>();
            b.targetGraphic = img;
            SetButtonColors(b, S.ButtonColor);
            b.onClick.AddListener((Action)(() =>
            {
                Play(S.ClickSfx);
                try { onClick(); }
                catch (Exception e) { SetStatus("Failed: " + e.Message, S.Off); }
            }));
            float tx = 8;
            if (icon != null) { IconImg(rt, icon, 10, (h - (h - 12)) / 2f, h - 12); tx = h; }
            var txt = Txt(rt, label, tx, 0, w - tx - 8, h, size > 0 ? size : S.ButtonTextSize, S.Text, icon != null ? TextAlignmentOptions.Left : TextAlignmentOptions.Center, true);
            hoverables.Add(rt);
            return (img, txt);
        }

        static void SetButtonColors(Button b, Color baseColor)
        {
            var c = b.colors;
            c.normalColor = baseColor;
            c.selectedColor = baseColor;
            c.highlightedColor = Color.Lerp(baseColor, Color.white, 0.2f);
            c.pressedColor = Color.Lerp(baseColor, Color.black, 0.3f);
            c.fadeDuration = 0.06f;
            b.colors = c;
        }

        static RectTransform Panel(Transform parent, float x, float y, float w, float h)
        {
            var rt = Rect(parent, "Panel", x, y, w, h);
            Img(rt, S.PanelSprite, S.PanelColor, S.PanelPpu);
            return rt;
        }

        static void SetStatus(string text, Color? color = null)
        {
            if (statusText == null) return;
            statusText.text = text;
            statusText.color = color ?? S.Muted;
        }

        static void InRun(string what, Action act)
        {
            if (!Game.InRun()) { SetStatus("Start a run first.", S.Off); return; }
            act();
            SetStatus(Inline("check") + what, S.On);
        }

        // ================= layout =================

        static void Build()
        {
            root = new GameObject("MegabonkModMenu");
            Object.DontDestroyOnLoad(root);
            var canvas = root.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 30000;
            var scaler = root.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            root.AddComponent<GraphicRaycaster>();
            group = root.AddComponent<CanvasGroup>();
            group.alpha = 0;
            audio = root.AddComponent<AudioSource>();
            audio.ignoreListenerPause = true;
            audio.playOnAwake = false;

            var dim = Rect(root.transform, "Backdrop", 0, 0, 0, 0);
            dim.anchorMin = Vector2.zero; dim.anchorMax = Vector2.one; dim.pivot = new Vector2(0.5f, 0.5f);
            dim.anchoredPosition = Vector2.zero; dim.sizeDelta = Vector2.zero;
            Img(dim, null, new Color(0, 0, 0, 0.6f)).raycastTarget = true;

            window = Rect(root.transform, "Window", 0, 0, W, H);
            window.anchorMin = window.anchorMax = window.pivot = new Vector2(0.5f, 0.5f);
            window.anchoredPosition = Vector2.zero;
            Img(window, S.WindowSprite, S.WindowColor, S.WindowPpu).raycastTarget = true;

            // Title with the current hero's portrait on each side.
            var hero = Icon("CharacterData", "Fox");
            IconImg(window, hero, W / 2 - 250, 20, 56);
            Txt(window, "MOD MENU", 0, 18, W, 62, 58, S.TitleColor, TextAlignmentOptions.Center, true);
            IconImg(window, Icon("CharacterData", "Megachad", "Calcium"), W / 2 + 194, 20, 56);
            Btn(window, "", W - Pad - 52, 22, 52, 52, () => MenuUI.SetOpen(false), 30).txt.text = Inline("x").Trim();

            // Tabs, each with a game icon.
            var tabs = new (string name, Texture icon)[]
            {
                ("PLAYER", Icon("CharacterData", "Fox")),
                ("STATS", Icon("TomeData", "Damage")),
                ("WORLD", Icon("MapData", "Forest")),
                ("UNLOCKS", Icon("HatData", "CrownHat", "Crown")),
                ("SETTINGS", Icon("ShopItemData", "Toggler", "Refresh")),
            };
            float tw = (W - Pad * 2 - (tabs.Length - 1) * 14) / tabs.Length;
            for (int i = 0; i < tabs.Length; i++)
            {
                int idx = i;
                tabButtons.Add(Btn(window, tabs[i].name, Pad + i * (tw + 14), 100, tw, 58, () => SelectTab(idx), 24, tabs[i].icon));
            }

            for (int i = 0; i < tabs.Length; i++)
            {
                var page = Rect(window, "Page " + tabs[i].name, Pad, 180, W - Pad * 2, H - 180 - 70);
                pages.Add(page.gameObject);
            }
            BuildPlayer(pages[0].transform);
            BuildStats(pages[1].transform);
            BuildWorld(pages[2].transform);
            BuildUnlocks(pages[3].transform);
            BuildSettings(pages[4].transform);

            statusText = Txt(window, "F1 / Insert to close", Pad, H - 60, W - Pad * 2, 40, 24, S.Muted, TextAlignmentOptions.Center);

            if (S.ArrowSprite != null)
            {
                arrow = Rect(window, "SelectionArrow", 0, 0, 10, 10);
                var a = Img(arrow, S.ArrowSprite, Color.white);
                arrow.gameObject.SetActive(false);
            }

            root.SetActive(false);
            SelectTab(0);
        }

        static void SelectTab(int i)
        {
            tab = i;
            for (int p = 0; p < pages.Count; p++) pages[p].SetActive(p == i);
            for (int t = 0; t < tabButtons.Count; t++)
            {
                var b = Comp<Button>(tabButtons[t].img);
                SetButtonColors(b, t == i ? Color.Lerp(S.ButtonColor, S.TitleColor, 0.55f) : S.ButtonColor);
                tabButtons[t].txt.color = t == i ? Color.white : S.Muted;
            }
        }

        static float Section(Transform parent, string title, float y, string inlineIcon = null)
        {
            Txt(parent, (inlineIcon != null ? Inline(inlineIcon) : "") + title, 0, y, 700, 36, 30, S.TitleColor, TextAlignmentOptions.Left, true);
            return y + 42;
        }

        static void ToggleRow(Transform parent, string label, float y, Texture icon, Func<bool> get, Action<bool> set)
        {
            float w = W - Pad * 2;
            var panel = Panel(parent, 0, y, w, 52);
            float lx = 14;
            if (icon != null) { IconImg(panel, icon, 10, 6, 40); lx = 60; }
            Txt(panel, label, lx, 0, w - lx - 200, 52, 26, S.Text);
            var (img, txt) = Btn(panel, "", w - 176, 6, 166, 40, () => set(!get()), 26);
            refreshers.Add(() =>
            {
                bool on = get();
                txt.text = on ? Inline("check") + "ON" : Inline("x") + "OFF";
                txt.color = on ? S.On : S.Off;
            });
        }

        static void ButtonRow(Transform parent, float y, params (string label, Texture icon, Action act)[] buttons)
        {
            float w = W - Pad * 2;
            float bw = (w - 14 * (buttons.Length - 1)) / buttons.Length;
            for (int i = 0; i < buttons.Length; i++)
                Btn(parent, buttons[i].label, i * (bw + 14), y, bw, 54, buttons[i].act, 24, buttons[i].icon);
        }

        static void StepperRow(Transform parent, string label, Texture icon, float x, float y, float w, Func<float> get, Action<float> set, float[] steps, float reset)
        {
            var panel = Panel(parent, x, y, w, 44);
            float lx = 12;
            if (icon != null) { IconImg(panel, icon, 8, 4, 36); lx = 52; }
            Txt(panel, label, lx, 0, w - lx - 196, 44, 23, S.Text);
            float bx = w - 192;
            Btn(panel, "-", bx, 5, 38, 34, () => set(steps[Math.Max(0, Nearest(steps, get()) - 1)]), 28);
            var val = Txt(panel, "", bx + 40, 0, 78, 44, 24, S.Muted, TextAlignmentOptions.Center, true);
            Btn(panel, "+", bx + 120, 5, 38, 34, () => set(steps[Math.Min(steps.Length - 1, Nearest(steps, get()) + 1)]), 28);
            var rb = Btn(panel, "", bx + 162, 5, 28, 34, () => set(reset), 18);
            rb.txt.text = Inline("arrow").Trim();
            refreshers.Add(() =>
            {
                var v = get();
                val.text = v == reset ? v.ToString("0.##") : (reset == 1f ? "x" : "+") + v.ToString("0.##");
                val.color = v == reset ? S.Muted : S.Gold;
            });
        }

        static int Nearest(float[] steps, float v)
        {
            int best = 0;
            for (int i = 1; i < steps.Length; i++)
                if (Math.Abs(steps[i] - v) < Math.Abs(steps[best] - v)) best = i;
            return best;
        }

        // ================= pages =================

        static void BuildPlayer(Transform p)
        {
            float y = Section(p, "CHEATS", 0, "skull");
            ToggleRow(p, "God mode  -  no damage, auto heal", y, Icon("ItemData", "GoldenShield", "SpikyShield"), () => Cheats.GodMode, v => Cheats.GodMode = v); y += 60;
            ToggleRow(p, "Infinite refreshes, skips and banishes", y, Icon("ShopItemData", "Refresh"), () => Cheats.InfiniteRerolls, v => Cheats.InfiniteRerolls = v); y += 72;

            y = Section(p, "GOLD", y, "gold");
            ButtonRow(p, y,
                (Inline("gold") + "+1,000", null, () => InRun("+1,000 gold", () => Game.AddGold(1000))),
                (Inline("gold") + "+10,000", null, () => InRun("+10,000 gold", () => Game.AddGold(10000))),
                (Inline("gold") + "+1,000,000", null, () => InRun("+1,000,000 gold", () => Game.AddGold(1000000))));
            y += 70;

            var xpIcon = Icon("TomeData", "Xp");
            y = Section(p, "LEVEL & XP", y);
            ButtonRow(p, y,
                ("+1 LEVEL", xpIcon, () => InRun("+1 level", () => Game.AddLevels(1))),
                ("+5 LEVELS", xpIcon, () => InRun("+5 levels", () => Game.AddLevels(5))),
                ("+10,000 XP", xpIcon, () => InRun("+10,000 XP", () => Game.AddXp(10000))));
            y += 70;

            y = Section(p, "SILVER & HEALTH", y, "silver");
            ButtonRow(p, y,
                (Inline("silver") + "+1,000", null, () => InRun("+1,000 silver", () => Game.AddSilver(1000))),
                (Inline("silver") + "+100,000", null, () => InRun("+100,000 silver", () => Game.AddSilver(100000))),
                ("FULL HEAL", Icon("ItemData", "Medkit"), () => InRun("full heal", () => Game.FullHeal())));
        }

        static void BuildStats(Transform p)
        {
            float colW = (W - Pad * 2 - 24) / 2f;
            var all = Cheats.MultStats.Select(s => (s, mult: true)).Concat(Cheats.AddStats.Select(s => (s, mult: false))).ToList();
            int perCol = (all.Count + 1) / 2;
            for (int i = 0; i < all.Count; i++)
            {
                var (s, mult) = all[i];
                float x = i < perCol ? 0 : colW + 24;
                float y = (i % perCol) * 48;
                (string name, string cat, string[] keys) info = StatInfo.TryGetValue(s, out var si) ? si : (s, "TomeData", new[] { s });
                var icon = Icon(info.cat, info.keys);
                if (mult)
                    StepperRow(p, info.name, icon, x, y, colW, () => Cheats.Multipliers[s], v => Cheats.Multipliers[s] = v, MultSteps, 1f);
                else
                    StepperRow(p, info.name, icon, x, y, colW, () => Cheats.Additive[s], v => Cheats.Additive[s] = v, s == "CritChance" ? CritSteps : AddSteps, 0f);
            }
            float by = perCol * 48 + 6;
            ButtonRow(p, by,
                ("ONE-PUNCH", Icon("WeaponData", "Bonker", "HeroSword", "Sword"), () => { Cheats.Multipliers["DamageMultiplier"] = 1000f; SetStatus(Inline("check") + "One-punch on", S.On); }),
                ("SPEED DEMON", Icon("ItemData", "TurboSocks", "SpeedBoi"), () => { Cheats.Multipliers["MoveSpeedMultiplier"] = 3f; Cheats.Multipliers["AttackSpeed"] = 5f; SetStatus(Inline("check") + "Speed demon on", S.On); }),
                ("RESET ALL", null, () => { Cheats.ResetStats(); SetStatus("Stats reset"); }));
        }

        static void BuildWorld(Transform p)
        {
            float y = Section(p, "GAME SPEED", 0, "clock");
            StepperRow(p, "Game speed (when the menu is closed)", Icon("ItemData", "TimeBracelet", "ZaWarudo"), 0, y, W - Pad * 2,
                () => MenuUI.GameSpeed, v => { MenuUI.GameSpeed = v; if (v == 1f && Time.timeScale > 0f && !MenuUI.IsOpen) Time.timeScale = 1f; }, SpeedSteps, 1f);
            y += 72;

            y = Section(p, "ENEMIES", y, "skull");
            ToggleRow(p, "Freeze all enemies", y, Icon("ItemData", "IceCube", "IceCrystal"), () => Cheats.FreezeEnemies, v =>
            {
                Cheats.FreezeEnemies = v;
                if (!v && Game.InRun()) Game.SetEnemySpeed(1f);
            });
            y += 66;
            ButtonRow(p, y, (Inline("skull") + "KILL ALL ENEMIES", null, () => InRun("kill all", KillAll)));
        }

        static void Unlock(Unlocks.What what)
        {
            if (!Unlocks.Ready()) { SetStatus("Your save isn't loaded yet. Wait for the main menu.", S.Off); return; }
            SetStatus(Inline("unlock") + Unlocks.Unlock(what), S.On);
        }

        static void BuildUnlocks(Transform p)
        {
            float w = W - Pad * 2;
            float y = Section(p, "UNLOCK", 0, "unlock");
            var all = Btn(p, Inline("unlock") + "UNLOCK EVERYTHING", 0, y, w, 64, () => Unlock(Unlocks.What.All), 32);
            SetButtonColors(Comp<Button>(all.img), Color.Lerp(S.ButtonColor, S.TitleColor, 0.55f));
            y += 78;

            ButtonRow(p, y,
                ("HEROES & SKINS", Icon("CharacterData", "Megachad"), () => Unlock(Unlocks.What.Heroes)),
                ("WEAPONS, TOMES & ITEMS", Icon("WeaponData", "Sword", "HeroSword"), () => Unlock(Unlocks.What.Gear)),
                ("HATS", Icon("HatData", "WizardHat"), () => Unlock(Unlocks.What.Hats)));
            y += 66;
            ButtonRow(p, y,
                ("ACHIEVEMENTS", Icon("ShopItemData", "Weapons"), () => Unlock(Unlocks.What.Achievements)),
                ("MAX SHOP UPGRADES", Icon("ShopItemData", "Tomes"), () => Unlock(Unlocks.What.Shop)),
                ("MAX HERO XP", Icon("TomeData", "Xp"), () => Unlock(Unlocks.What.HeroXp)));
            y += 76;

            y = Section(p, "SILVER", y, "silver");
            ButtonRow(p, y,
                (Inline("silver") + "+10,000", null, () => { if (Unlocks.Ready()) { Unlocks.AddSilver(10000); SetStatus(Inline("check") + "+10,000 silver, saved", S.On); } }),
                (Inline("silver") + "+1,000,000", null, () => { if (Unlocks.Ready()) { Unlocks.AddSilver(1000000); SetStatus(Inline("check") + "+1,000,000 silver, saved", S.On); } }),
                (Inline("silver") + "+99,999,999", null, () => { if (Unlocks.Ready()) { Unlocks.AddSilver(99999999); SetStatus(Inline("check") + "+99,999,999 silver, saved", S.On); } }));
            y += 76;

            y = Section(p, "YOUR SAVE", y);
            var info = Txt(p, "", 0, y, w - 330, 54, 21, S.Muted);
            var restore = Btn(p, "RESTORE BACKUP", w - 316, y, 316, 54, () => SetStatus(Unlocks.Restore(), S.On), 24);
            refreshers.Add(() =>
            {
                bool has = Unlocks.HasBackup();
                info.text = has
                    ? Inline("check") + "Your save from before the first unlock is backed up."
                    : "Your save is backed up automatically before the first unlock.";
                restore.img.gameObject.SetActive(has);
            });
        }
        static void BuildSettings(Transform p)
        {
            float y = Section(p, "MENU", 0);
            ToggleRow(p, "Pause the game while this menu is open", y, Icon("ItemData", "TimeBracelet"), () => MenuUI.PauseWhileOpen, MenuUI.SetPauseWhileOpen); y += 72;

            y = Section(p, "INFO", y);
            var panel = Panel(p, 0, y, W - Pad * 2, 170);
            var info = Txt(panel, "", 16, 10, W - Pad * 2 - 32, 150, 24, S.Text);
            refreshers.Add(() => info.text =
                "In a run: " + (Game.InRun() ? Inline("check") + "yes" : Inline("x") + "no") + "\n" +
                "Leaderboard uploads: " + Inline("x") + "<color=#e55>BLOCKED</color> (modded runs are never uploaded)\n" +
                "Open / close: F1 or Insert\n" +
                "Log: BepInEx\\LogOutput.log");
        }

        static void KillAll()
        {
            int n = Game.KillAllEnemies();
            SetStatus(Inline("skull") + $"Killed {n} enemies", S.On);
        }
    }
}
