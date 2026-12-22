# Megabonk Mod Menu

An in-game mod menu for **Megabonk**, built as a [BepInEx](https://github.com/BepInEx/BepInEx) IL2CPP plugin.
It is drawn with the game's own fonts, window frames, buttons, icons and sounds, so it looks like part of the game.

Press **F1** (or **Insert**) in game to open it.

> Unofficial fan mod. Not affiliated with or endorsed by the developer of Megabonk.
> Runs played with the mod installed are **never uploaded to the online leaderboards** (see [Leaderboards](#leaderboards)).

---

## Features

| Tab | What you can do |
|---|---|
| **Player** | God mode Â· infinite refreshes, skips and banishes Â· add gold Â· add levels / XP Â· add silver Â· full heal |
| **Stats** | Multiply or boost 24 stats: damage, attack speed, move speed, size, pickup range, gold/XP/silver gain, crit, lifesteal, max HP, regen, jump height, extra projectiles, bounces and jumps, plus enemy amount, HP, speed and damage Â· presets (One-Punch, Speed Demon) Â· reset |
| **World** | Game speed Â· freeze all enemies Â· kill all enemies |
| **Settings** | Pause the game while the menu is open (on by default) Â· info |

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
4. Start the game, start a run, press **F1**.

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
â”œâ”€ Plugin.cs                BepInEx entry point
â”œâ”€ Core/
â”‚  â”œâ”€ Cheats.cs             all menu settings (god mode, stat multipliers, ...)
â”‚  â”œâ”€ GameHooks.cs          Harmony hooks: damage, leaderboards, stat getters
â”‚  â”œâ”€ Game.cs               actions on the current run (gold, XP, heal, enemies)
â”‚  â””â”€ Reflect.cs            find/call game code by name
â””â”€ UI/
   â”œâ”€ MenuController.cs     hotkey, open/close, pause, cursor, cheat tick
   â””â”€ GameStyleMenu.cs      the menu, built from the game's own UI assets
```

## License

[MIT](LICENSE). The mod contains no game files; all fonts, sprites, icons and sounds are loaded from your own copy of the game at runtime.
