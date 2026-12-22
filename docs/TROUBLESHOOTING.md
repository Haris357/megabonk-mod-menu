# Troubleshooting

Most answers are in **`BepInEx\LogOutput.log`** in the game folder. It is rewritten every time the game starts, so check it right after the problem happens.

## Pressing F1 does nothing

1. **Is BepInEx running?** After starting the game once, `BepInEx\LogOutput.log` should exist. If it doesn't:
   - make sure `winhttp.dll` and `doorstop_config.ini` are next to `Megabonk.exe`
   - make sure you used the **IL2CPP** BepInEx pack, not the Mono one
   - some antivirus tools quarantine `winhttp.dll`; restore it and allow it
2. **Is the mod loaded?** The log should contain `Megabonk Mod Menu 1.0.0 loaded`. If not, check `MegabonkModMenu.dll` is somewhere inside `BepInEx\plugins\` (for example `BepInEx\plugins\MegabonkModMenu\MegabonkModMenu.dll`) and not still inside the zip.
3. **Is another program using F1?** Try **Insert** instead.

## The menu opens but is empty or looks wrong

Look for lines starting with `[style]` or `Could not build mod menu` in the log and open an issue with them. The menu falls back to default colours for any part of the game's style it can't find, so it should still be usable.

## A cheat doesn't do anything

- Most actions need an active run. The status line at the bottom of the menu says **Start a run first** if you're in the main menu.
- Search the log for `Method not found`, `Type not found` or `Could not hook`. These mean a game update renamed something; please open an issue with the log and your game version (shown in the log as `Playing on version ...`).

## The game crashes on start after installing

Remove `BepInEx\plugins\MegabonkModMenu\` and start again. If it still crashes, the problem is BepInEx itself (often a BepInEx version that doesn't match the game yet); delete `winhttp.dll` to start the game without mods.

## The first launch takes ages

That's normal once: BepInEx is generating its files. Later launches are fast. If you update the game, the next launch is slow again.

## Reporting a bug

Open an issue with:

- what you did and what happened
- your game version and BepInEx version
- `BepInEx\LogOutput.log` (attach the file)
