using System.Collections;
using System.Reflection;

using HarmonyLib;

namespace BowsBeforeHoesEpicLootFix.Patches
{
    /// <summary>
    /// Postfix on PatchClassProcessor's constructors: removes BowsBeforeHoes' EpicLootGetEquipment from the collected
    /// attribute patches while EpicLoot.PlayerExtensions.GetEquipment does not exist.
    /// The patch is not needed: Epic Loot's GetMagicEquipment reads Inventory.GetEquippedItems() itself, the same source
    /// BowsBeforeHoes appended from, so an equipped magic quiver is already counted.
    /// </summary>
    internal static class PatchClassProcessorPatch
    {
        private const string CompatTypeName = "BowsBeforeHoes.EpicLootCompat";
        private const string BrokenPatchName = "EpicLootGetEquipment";
        private const string EpicLootAssembly = "EpicLoot";
        private const string EpicLootExtensionsType = "EpicLoot.PlayerExtensions";
        private const string RemovedEpicLootMethod = "GetEquipment";

        private static readonly FieldInfo ContainerTypeField = AccessTools.Field(typeof(PatchClassProcessor), "containerType");
        private static readonly FieldInfo PatchMethodsField = AccessTools.Field(typeof(PatchClassProcessor), "patchMethods");
        private static readonly FieldInfo InfoField = AccessTools.Field(AccessTools.TypeByName("HarmonyLib.AttributePatch"), "info");

        internal static void Postfix(PatchClassProcessor __instance)
        {
            if (ContainerTypeField.GetValue(__instance) is not Type containerType || containerType.FullName != CompatTypeName)
                return;

            if (EpicLootStillHasGetEquipment())
            {
                Plugin.Log.LogInfo("Epic Loot has PlayerExtensions.GetEquipment again; leaving BowsBeforeHoes untouched.");

                return;
            }

            if (PatchMethodsField.GetValue(__instance) is not IList patches)
                return;

            for (int i = patches.Count - 1; i >= 0; i--)
            {
                HarmonyMethod? info = InfoField.GetValue(patches[i]) as HarmonyMethod;

                if (info?.method?.Name != BrokenPatchName)
                    continue;

                patches.RemoveAt(i);
                Plugin.Log.LogInfo("Skipped BowsBeforeHoes patch on EpicLoot.PlayerExtensions.GetEquipment (method removed from Epic Loot).");
            }
        }

        // Plugins are loaded with Assembly.LoadFile, so Type.GetType("..., EpicLoot") may not see them: search loaded assemblies.
        // Plain reflection stays silent when something is missing, unlike AccessTools, which logs warnings.
        private static bool EpicLootStillHasGetEquipment()
        {
            Assembly? epicLoot = AppDomain.CurrentDomain.GetAssemblies().FirstOrDefault(assembly => assembly.GetName().Name == EpicLootAssembly);
            Type? extensions = epicLoot?.GetType(EpicLootExtensionsType, false);

            if (extensions is null)
                return false;

            return extensions.GetMethod(RemovedEpicLootMethod, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static) is not null;
        }
    }
}
