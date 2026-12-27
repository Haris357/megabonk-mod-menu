# Installing Megabonk Mod Menu

You need:

- **Megabonk** for Windows
- **BepInEx 6 IL2CPP** (the mod loader)
- the **Megabonk Mod Menu** zip from [Releases](../../../releases)

There are two ways to install: by hand, or with a mod manager.

---

## Option A: install by hand

### 1. Find the game folder

This is the folder that contains `Megabonk.exe`.
On Steam: right-click Megabonk → **Manage** → **Browse local files**.
The usual location is:

```
C:\Program Files (x86)\Steam\steamapps\common\Megabonk
```

### 2. Install BepInEx

1. Download **BepInExPack IL2CPP** from Thunderstore:
   <https://thunderstore.io/c/megabonk/p/BepInEx/BepInExPack_IL2CPP/> (**Manual Download**).
2. Extract the zip into a temporary folder (not the game folder).
3. Open the `BepInExPack` folder inside it and copy **everything in it** into the game folder.

The game folder should now contain these, next to `Megabonk.exe`:

```
Megabonk\
├─ BepInEx\
├─ dotnet\
├─ doorstop_config.ini
├─ winhttp.dll
└─ Megabonk.exe
```

### 3. Run the game once

Start Megabonk and wait until the main menu appears. The first launch takes a minute or two longer than normal while BepInEx sets itself up. Then close the game.

After this, `Megabonk\BepInEx\interop\` exists and has a lot of `.dll` files in it.

### 4. Install the mod menu

1. Download `MegabonkModMenu-x.y.z.zip` from [Releases](../../../releases).
2. Extract it **into the game folder**. You should end up with:

```
Megabonk\BepInEx\plugins\MegabonkModMenu\MegabonkModMenu.dll
```

### 5. Play

Start the game and click **MOD MENU** on the main menu, or press **F1** (or **Insert**) at any time.

---

## Option B: mod manager (r2modman / Thunderstore Mod Manager)

1. Install [r2modman](https://thunderstore.io/package/ebkr/r2modman/) and pick **Megabonk**.
2. Create a profile and install **BepInExPack IL2CPP** from the online list.
3. Start the game once through the mod manager (**Start modded**), wait for the main menu, close it.
4. In the mod manager: **Settings** → **Browse profile folder**. Extract the mod menu zip there, so the dll lands in
   `BepInEx\plugins\MegabonkModMenu\`.
5. Start modded, click **MOD MENU** on the main menu or press **F1**.

---

## Updating

Close the game and replace `BepInEx\plugins\MegabonkModMenu\MegabonkModMenu.dll` with the new one.

## Uninstalling

- **Just the mod menu:** delete `BepInEx\plugins\MegabonkModMenu\`.
- **All mods / BepInEx:** also delete `winhttp.dll` from the game folder (this alone turns BepInEx off). You can then delete `BepInEx\`, `dotnet\`, `doorstop_config.ini`, `.doorstop_version` and `changelog.txt` too.

Your save is not touched by installing or removing the mod. Silver or unlocks you earn while using the menu stay in your save.

## Didn't work?

See [TROUBLESHOOTING.md](TROUBLESHOOTING.md).
