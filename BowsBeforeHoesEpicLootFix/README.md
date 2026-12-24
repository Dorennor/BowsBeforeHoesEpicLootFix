# BowsBeforeHoesEpicLootFix

Valheim BepInEx plugin. Temporary fix until BowsBeforeHoes is updated.

## Problem

BowsBeforeHoes 2.0.2 (`EpicLootCompat`) has a Harmony patch on `EpicLoot.PlayerExtensions.GetEquipment`.
Epic Loot 0.16.x no longer has that method, so `Harmony.PatchAll(EpicLootCompat)` throws
`HarmonyException ... Undefined target method` and aborts `EpicLootCompat.Init()` and `BowsBeforeHoesPlugin.Start()`:
the `CanBeMagicItem` patch (enchantable quivers) and the socket hint patch are never applied.

## Fix

A postfix on HarmonyX's `PatchClassProcessor` constructors removes `EpicLootGetEquipment` from the patches collected
for `BowsBeforeHoes.EpicLootCompat`; the other patches of the class apply normally. Nothing is changed on disk.

The patch is dropped, not retargeted: it appended `Inventory.GetEquippedItems()` to Epic Loot's equipment list, and
Epic Loot's `GetMagicEquipment` now reads that same list itself (keeping only magic items).

It does nothing when the method exists again in Epic Loot, or when `[General] Enabled = false`.

## What else is covered (Epic Loot 0.16.4)

Epic Loot 0.16.4 ships its own `EpicLoot.Compatibility.BowsBeforeHoesCompat`: it shows Epic Loot's tooltip on quivers
with BowsBeforeHoes' "open quiver" line, routes the socket shortcut to shard slots and Use to the quiver, and keeps
bare Use from opening sockets on quivers. So BowsBeforeHoes' own socket hint patch is not needed; it still cannot
attach (`EpicLoot.MagicTooltipPatches` moved to `EpicLoot.TooltipGatherer`), and the warning
`AccessTools.TypeByName: Could not find type named EpicLoot.MagicTooltipPatches` is harmless. Restoring it would
show the "open quiver" line twice.

Epic Loot does not make quivers enchantable by itself: that is BowsBeforeHoes' `CanBeMagicItem` patch, which applies
again because of this fix. Fix + Epic Loot 0.16.4 = full BowsBeforeHoes / Epic Loot functionality.

## Build

`package.ps1` builds (Release, code-style analyzers on) and packs `D:\Downloads\BowsBeforeHoesEpicLootFix-<version>.zip`
with `BepInEx\plugins\BowsBeforeHoesEpicLootFix\` and `BepInEx\config\dorennor.bowsbeforehoesepiclootfix.cfg`, for Vortex.

Remove the mod once BowsBeforeHoes stops patching `GetEquipment`.
