using Eclipse.Modules.Ghoul;
using HarmonyLib;
using TownOfUs.Utilities.Appearances;

namespace Eclipse.Patches;

[HarmonyPatch]
public static class GhoulIconPatches
{
    [HarmonyPatch(typeof(PoolablePlayer), nameof(PoolablePlayer.UpdateFromPlayerOutfit))]
    [HarmonyPostfix]
    public static void UpdateFromPlayerOutfitPostfix(PoolablePlayer __instance)
    {
        GhoulBody.AttachToIcon(__instance);
    }

    [HarmonyPatch(typeof(AppearanceExtensions), nameof(AppearanceExtensions.RawSetAppearance), typeof(PoolablePlayer),
        typeof(VisualAppearance))]
    [HarmonyPostfix]
    public static void RawSetAppearancePostfix(PoolablePlayer player)
    {
        GhoulBody.AttachToIcon(player);
    }

    [HarmonyPatch(typeof(PoolablePlayer), nameof(PoolablePlayer.OnEnable))]
    [HarmonyPostfix]
    public static void OnEnablePostfix(PoolablePlayer __instance)
    {
        GhoulBody.AttachToIcon(__instance);
    }
}