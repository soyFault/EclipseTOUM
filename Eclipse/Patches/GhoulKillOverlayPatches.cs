using Eclipse.Modules.Ghoul;
using HarmonyLib;

namespace Eclipse.Patches;

[HarmonyPatch]
public static class GhoulKillOverlayPatches
{
    [HarmonyPatch(typeof(OverlayKillAnimation), nameof(OverlayKillAnimation.Initialize))]
    [HarmonyPostfix]
    public static void InitializePostfix(OverlayKillAnimation __instance)
    {
        GhoulKillRay.AttachTo(__instance);
    }
}