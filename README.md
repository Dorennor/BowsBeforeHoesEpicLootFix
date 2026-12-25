# BowsBeforeHoesEpicLootFix

A small Valheim BepInEx plugin that makes **BowsBeforeHoes 2.0.2** work with **Epic Loot 0.16.x** again,
until BowsBeforeHoes itself is updated. It changes no files: it only skips one broken Harmony patch at load time.

## The problem

With current Epic Loot, BowsBeforeHoes 2.0.2 logs this on startup:

```
[Warning:  HarmonyX] AccessTools.DeclaredMethod: Could not find method for type EpicLoot.PlayerExtensions and name GetEquipment and parameters
[Error  : Unity Log] ArgumentException: Undefined target method for patch method static void BowsBeforeHoes.EpicLootCompat::EpicLootGetEquipment(...)
Rethrow as HarmonyException: Patching exception in method null
BowsBeforeHoes.EpicLootCompat.Init ()
BowsBeforeHoes.BowsBeforeHoesPlugin.Start ()
```

`EpicLootCompat` patches `EpicLoot.PlayerExtensions.GetEquipment`, which Epic Loot deprecated in 0.13.0 and no longer
has. The exception aborts the whole Epic Loot compatibility of BowsBeforeHoes and the rest of its `Start()`, so the
other patches of that class never apply. The visible result: **quivers cannot be enchanted with Epic Loot.**

## What the fix does

- Removes only `EpicLootGetEquipment` from the patches BowsBeforeHoes applies, before Harmony applies them. The rest of
  `EpicLootCompat` (including `CanBeMagicItem`, which makes quivers enchantable) applies normally.
- The removed patch is not needed: it added `Inventory.GetEquippedItems()` to Epic Loot's equipment list, and Epic Loot's
  `GetMagicEquipment` now reads that same list itself, so an equipped magic quiver still counts.
- Does nothing if Epic Loot has `GetEquipment` again, if BowsBeforeHoes stops patching it, or if disabled in the config.

With **Epic Loot 0.16.4**, everything else is handled by Epic Loot's own built-in BowsBeforeHoes support: Epic Loot's
tooltip on quivers with BowsBeforeHoes' "open quiver" line, Use opens the quiver and Epic Loot's socket shortcut opens
the shard slots.

## Compatibility

| | Version |
| --- | --- |
| BowsBeforeHoes | 2.0.2 |
| Epic Loot | 0.16.4 (latest, tested); the fix itself is needed with any version without `PlayerExtensions.GetEquipment` |
| BepInEx | 5.4.x (BepInExPack Valheim) |

The warning `AccessTools.TypeByName: Could not find type named EpicLoot.MagicTooltipPatches` may still appear. It is
harmless: BowsBeforeHoes looks for Epic Loot's old tooltip hook, and Epic Loot 0.16.4 does that job itself.

## Installation

Download `BowsBeforeHoesEpicLootFix-<version>.zip` from [Releases](https://github.com/Dorennor/BowsBeforeHoesEpicLootFix/releases).

- **Vortex:** drag the zip into the Mods tab (or *Install From File*), enable it and deploy.
- **Manually:** extract the zip into the Valheim folder (the one with `valheim.exe`); it contains a `BepInEx` folder.

Check `BepInEx\LogOutput.log` after starting the game. You should see:

```
[Info   :BowsBeforeHoesEpicLootFix] Skipped BowsBeforeHoes patch on EpicLoot.PlayerExtensions.GetEquipment (method removed from Epic Loot).
```

and no `HarmonyException` from `BowsBeforeHoes.EpicLootCompat`.

**Remove this mod once BowsBeforeHoes is updated** and no longer patches `GetEquipment`.

## Configuration

`BepInEx\config\dorennor.bowsbeforehoesepiclootfix.cfg`:

```
[General]
Enabled = true
```

## How it works

A Harmony postfix on HarmonyX's `PatchClassProcessor` constructors removes `EpicLootGetEquipment` from the patch list
collected for `BowsBeforeHoes.EpicLootCompat`. BowsBeforeHoes and Epic Loot are found by name only, so the plugin loads
fine without them. All plugins' `Awake()` runs before BowsBeforeHoes' `Start()`, so the fix is always in place in time.

## Building

Requires the .NET SDK and a Valheim install with BepInEx.

```powershell
.\package.ps1 -GameDir "D:\SteamLibrary\steamapps\common\Valheim"
```

`-GameDir` defaults to the `VALHEIM_DIR` environment variable, then to Steam's default path. The release zip is written
to `dist\`.

## License

MIT. BowsBeforeHoes is by Azumatt and Epic Loot by RandyKnapp; this project is not affiliated with either.
