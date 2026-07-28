# Morphine mod menu
- Frequent Kick, Crash Mods, and Flingers
- Ghost and mute mods (on others, ghost gun, mute gun)
- Set Master, Lag Mods, Break Audio
- ESP, Tracers (+ a bunch of other visual mods), and stuff like Fly and Platforms
- 25+ SuperInfection Gadget Guns
- Soundboard System
(allegedly)

<img width="223.5" height="222" alt="image" src="https://github.com/user-attachments/assets/ac5f7147-c061-411b-87b9-1852e51dbb4a" />

## Build

From the repository root:

```powershell
dotnet build .\src\Morphine.Menu.sln -c Release
```

The project defaults to:

```text
C:\Program Files (x86)\Steam\steamapps\common\Gorilla Tag
```

Override it when needed:

```powershell
dotnet build .\src\Morphine.Menu.sln -c Release `
  -p:GorillaTagDir="D:\Games\Gorilla Tag"
```

The `PublicizeGameReferences` build target creates compile-only publicized copies
of `Assembly-CSharp.dll`, `PhotonUnityNetworking.dll`, and `LIV.LCK.dll` under
`obj`. A clean build regenerates them from the configured game directory.

The solution also builds `Morphine.Menu.Mat`, a source-native implementation of
the unavailable `Morphine-Menu-Mat` bridge. Both recovered asset bundles are
ordinary embedded resources in `Morphine-Menu.dll`; the project does not need a
runtime assembly resolver or dynamically loaded binary satellite.

## Install with BepInEx

The Release build includes the conventional BepInEx 5 entry point
`Morphine_Menu.MorphinePlugin`. Create a plugin directory such as:

```text
Gorilla Tag\BepInEx\plugins\Morphine
```

Copy only these files from `src\Morphine.Menu\bin\Release\net472`:

- `Morphine-Menu.dll`
- `Morphine-Menu-Mat.dll`

Do not copy the game, Unity, Photon, Harmony, or BepInEx dependency DLLs from the
build output. The game and BepInEx installations already provide them. On
startup, BepInEx should log `Morphine 1.0.0 loaded.` Test recovered behavior in a
private or offline environment.
