# Building from source

## Requirements

- Windows
- [.NET SDK](https://dotnet.microsoft.com/download) 6.0 or newer (the plugin targets `net6.0`, which BepInEx 6 IL2CPP runs)
- Megabonk with **BepInEx 6 IL2CPP installed and the game launched once** (see [INSTALL.md](INSTALL.md), steps 1 to 3).
  The build compiles against the files BepInEx generates in `BepInEx\interop\` on that first launch; they come from your own copy of the game and are not part of this repository.

## Point the build at your game

The project needs to know where Megabonk is installed (the folder with `Megabonk.exe`). Pick one:

1. **On the command line:**
   ```powershell
   dotnet build -c Release -p:GameDir="D:\SteamLibrary\steamapps\common\Megabonk"
   ```
2. **Environment variable:**
   ```powershell
   $env:MEGABONK_DIR = "D:\SteamLibrary\steamapps\common\Megabonk"
   dotnet build -c Release
   ```
3. **A local file** called `GameDir.user.props` next to `MegabonkModMenu.sln` (git-ignored):
   ```xml
   <Project>
     <PropertyGroup>
       <GameDir>D:\SteamLibrary\steamapps\common\Megabonk</GameDir>
     </PropertyGroup>
   </Project>
   ```
4. **Nothing:** it falls back to `C:\Program Files (x86)\Steam\steamapps\common\Megabonk`.

## Build

```powershell
dotnet build -c Release
```

After a successful build the plugin is copied to `<GameDir>\BepInEx\plugins\MegabonkModMenu.dll`.
Close the game first, or the copy fails because the game has the file open. Pass `-p:SkipCopy=true` to only build.

Output: `src\MegabonkModMenu\bin\Release\net6.0\MegabonkModMenu.dll`

## Making a release zip

```powershell
.\tools\package.ps1
```

This builds in Release and writes `dist\MegabonkModMenu-<version>.zip` with the layout players extract into the game folder:

```
BepInEx\plugins\MegabonkModMenu\MegabonkModMenu.dll
```

The version comes from `<Version>` in the `.csproj`; keep `Plugin.Version` in `Plugin.cs` the same.

## How it works

- `Core/GameHooks.cs` uses Harmony to hook `PlayerHealth` (god mode), `SteamLeaderboardsManagerNew` (block uploads) and the `PlayerStatsNew` stat getters (stat multipliers).
- `Core/Game.cs` and `Core/Reflect.cs` call into the game by class and method name at runtime, so small game updates don't break the build.
- `UI/GameStyleMenu.cs` builds a uGUI canvas with TextMeshPro, using the game's fonts, sprites, icon textures and audio clips, found with `Resources.FindObjectsOfTypeAll`.
  It writes what it found to the BepInEx log with a `[style]` prefix.

### IL2CPP gotchas found while making this

- The game's build strips Unity's `GUILayout`, so the menu uses uGUI instead of IMGUI.
- Generic `GetComponentInChildren<T>()` throws in this interop build; use the `Il2CppType.Of<T>()` overloads and `TryCast<T>()`.
- `UnityEngine.Input` is avoided; the hotkey and mouse position are read from IMGUI events, which always work.

## Debugging

Turn on the BepInEx console by setting `Enabled = true` under `[Logging.Console]` in `BepInEx\config\BepInEx.cfg`, or read `BepInEx\LogOutput.log` after a run.
