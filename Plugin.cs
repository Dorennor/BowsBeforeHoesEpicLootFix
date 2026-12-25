using System.Reflection;

using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;

using BowsBeforeHoesEpicLootFix.Patches;

namespace BowsBeforeHoesEpicLootFix
{
    /// <summary>
    /// BowsBeforeHoes 2.0.2 patches EpicLoot.PlayerExtensions.GetEquipment, which Epic Loot 0.16 no longer has.
    /// The HarmonyException aborts BowsBeforeHoes' Epic Loot compat (quivers stay unenchantable) and the rest of its Start().
    /// This drops only that one patch from the compat class before Harmony applies it.
    /// </summary>
    [BepInPlugin(Guid, Name, Version)]
    public class Plugin : BaseUnityPlugin
    {
        public const string Guid = "dorennor.bowsbeforehoesepiclootfix";
        public const string Name = "BowsBeforeHoesEpicLootFix";
        public const string Version = "1.0.0";

        internal static ManualLogSource Log = null!;

        // Awake of every plugin runs during chainloading, before BowsBeforeHoes' Start() calls PatchAll.
        private void Awake()
        {
            Log = this.Logger;

            ConfigEntry<bool> enabled = this.Config.Bind("General", "Enabled", true, "Drop BowsBeforeHoes' broken Epic Loot GetEquipment patch.");

            if (!enabled.Value)
            {
                Log.LogInfo("Disabled in config.");

                return;
            }

            Harmony harmony = new(Guid);
            HarmonyMethod postfix = new(typeof(PatchClassProcessorPatch), nameof(PatchClassProcessorPatch.Postfix));

            foreach (ConstructorInfo constructor in AccessTools.GetDeclaredConstructors(typeof(PatchClassProcessor)))
                harmony.Patch(constructor, postfix: postfix);
        }
    }
}
