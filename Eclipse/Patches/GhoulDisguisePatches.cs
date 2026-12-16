using Eclipse.Modules.Ghoul;
using HarmonyLib;
using TownOfUs.Modifiers;

namespace Eclipse.Patches;

[HarmonyPatch]
public static class GhoulDisguisePatches
{
    [HarmonyPatch(typeof(DisguisedModifier), nameof(DisguisedModifier.OnActivate))]
    [HarmonyPostfix]
    public static void OnActivatePostfix(DisguisedModifier __instance)
    {
        GhoulAppearance.SetDisguise(__instance.Player, __instance.Target);
    }

    [HarmonyPatch(typeof(DisguisedModifier), nameof(DisguisedModifier.OnDeactivate))]
    [HarmonyPostfix]
    public static void OnDeactivatePostfix(DisguisedModifier __instance)
    {
        GhoulAppearance.SetDisguise(__instance.Player, null);
    }
}