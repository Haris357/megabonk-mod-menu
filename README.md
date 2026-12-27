# Megabonk Mod Menu

An in-game mod menu for **Megabonk**, built as a [BepInEx](https://github.com/BepInEx/BepInEx) IL2CPP plugin.
It is drawn with the game's own fonts, window frames, buttons, icons and sounds, so it looks like part of the game.

Press **F1** (or **Insert**) to open it, or click **MOD MENU** on the game's main menu.

> Unofficial fan mod. Not affiliated with or endorsed by the developer of Megabonk.
> Runs played with the mod installed are **never uploaded to the online leaderboards** (see [Leaderboards](#leaderboards)).

![The MOD MENU button on the main menu](docs/images/main-menu-button.jpg)

---

## Screenshots

| | |
|---|---|
| ![Player tab](docs/images/menu-player.jpg) | ![Stats tab](docs/images/menu-stats.jpg) |
| **Player:** god mode, rerolls, gold, levels, silver | **Stats:** multiply or boost 24 stats |
| ![World tab](docs/images/menu-world.jpg) | ![Settings tab](docs/images/menu-settings.jpg) |
| **World:** game speed, freeze or kill enemies | **Settings:** pause while open, info |

After one click on **Unlock everything**, the game's own Unlocks screen shows everything unlocked:

| | |
|---|---|
| ![All characters unlocked](docs/images/unlocked-characters.jpg) | ![All weapons unlocked](docs/images/unlocked-weapons.jpg) |
| ![All tomes unlocked](docs/images/unlocked-tomes.jpg) | ![All items unlocked](docs/images/unlocked-items.jpg) |
| ![All hats unlocked](docs/images/unlocked-hats.jpg) | ![Character selection with every hero](docs/images/character-select.jpg) |

---

## Features

| Tab | What you can do |
|---|---|
| **Player** | God mode · infinite refreshes, skips and banishes · add gold · add levels / XP · add silver · full heal |
| **Stats** | Multiply or boost 24 stats: damage, attack speed, move speed, size, pickup range, gold/XP/silver gain, crit, lifesteal, max HP, regen, jump height, extra projectiles, bounces and jumps, plus enemy amount, HP, speed and damage · presets (One-Punch, Speed Demon) · reset |
| **World** | Game speed · freeze all enemies · kill all enemies |
| **Unlocks** | Unlock everything in one click, or pick: heroes and skins · weapons, tomes and items · hats · achievements · max shop upgrades · max hero XP · add silver · restore your save from the automatic backup. Works from the main menu, no run needed |
| **Settings** | Pause the game while the menu is open (on by default) · info |

The menu also:

- opens centred with a dark backdrop and a short fade/zoom, like the game's windows
- pauses the game while open, and gives the mouse and camera back as soon as you close it
- uses the game's Alagard and Pixter fonts, its window and button art, the item/tome/hero icons, the yellow selection arrows and the menu click sounds

Full details: [docs/FEATURES.md](docs/FEATURES.md)

## Install (players)

**Quick version:**

1. Install **BepInEx 6 IL2CPP** into Megabonk ([BepInExPack IL2CPP on Thunderstore](https://thunderstore.io/c/megabonk/p/BepInEx/BepInExPack_IL2CPP/)).
2. Start Megabonk once and wait for the main menu (BepInEx sets itself up on the first launch), then close it.
3. Download `MegabonkModMenu-x.y.z.zip` from [Releases](../../releases) and extract it into the Megabonk folder, so you get
   `Megabonk\BepInEx\plugins\MegabonkModMenu\MegabonkModMenu.dll`.
4. Start the game and click **MOD MENU** on the main menu, or press **F1** at any time.

Step-by-step guide, mod-manager install, updating and uninstalling: **[docs/INSTALL.md](docs/INSTALL.md)**

## Controls

| Key | Action |
|---|---|
| `F1` or `Insert` | Open / close the menu |
| Mouse | Click buttons; `-` / `+` step a stat, the arrow button resets it |

## Compatibility

| | Tested with |
|---|---|
| Game | Megabonk 1.0.69 (Windows) |
| Loader | BepInExPack IL2CPP 6.0.788 |

The mod finds game code by name at runtime, so small game updates usually don't break it. If something stops working after an update, check [docs/TROUBLESHOOTING.md](docs/TROUBLESHOOTING.md) and open an issue with your `BepInEx\LogOutput.log`.

## Leaderboards

While this mod is loaded, the game's leaderboard uploads are blocked, so modded runs never reach the online leaderboards. This can't be turned off from the menu. Remove the mod to play on the leaderboards again.

## Building from source

Needs the .NET SDK (6 or newer) and a Megabonk install with BepInEx run at least once. Then:

```powershell
git clone https://github.com/Haris357/megabonk-mod-menu.git
cd megabonk-mod-menu
dotnet build -c Release -p:GameDir="C:\Program Files (x86)\Steam\steamapps\common\Megabonk"
```

The build copies the plugin straight into the game's `BepInEx\plugins` folder. More: [docs/BUILDING.md](docs/BUILDING.md)

## Project layout

```
src/MegabonkModMenu/
├─ Plugin.cs                BepInEx entry point
├─ Core/
│  ├─ Cheats.cs             all menu settings (god mode, stat multipliers, ...)
│  ├─ GameHooks.cs          Harmony hooks: damage, leaderboards, stat getters
│  ├─ Game.cs               actions on the current run (gold, XP, heal, enemies)
│  ├─ Unlocks.cs            unlocks, silver, save backup and restore
│  └─ Reflect.cs            find/call game code by name
└─ UI/
   ├─ MenuController.cs     hotkey, open/close, pause, cursor, cheat tick
   ├─ MainMenuButton.cs     the MOD MENU button on the game's main menu
   └─ GameStyleMenu.cs      the menu, built from the game's own UI assets
```

## License

[MIT](LICENSE). The mod contains no game files; all fonts, sprites, icons and sounds are loaded from your own copy of the game at runtime.
