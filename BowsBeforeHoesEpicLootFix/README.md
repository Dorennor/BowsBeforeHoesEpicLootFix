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

## Build

`package.ps1` builds (Release, code-style analyzers on) and packs `D:\Downloads\BowsBeforeHoesEpicLootFix-<version>.zip`
with `BepInEx\plugins\BowsBeforeHoesEpicLootFix\` and `BepInEx\config\dorennor.bowsbeforehoesepiclootfix.cfg`, for Vortex.

Remove the mod once BowsBeforeHoes stops patching `GetEquipment`.
