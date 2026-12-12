using Eclipse.Modules.Ghoul;
using HarmonyLib;

namespace Eclipse.Patches;

[HarmonyPatch]
public static class GhoulMeetingPatches
{
    [HarmonyPatch(typeof(MeetingHud), nameof(MeetingHud.PopulateButtons))]
    [HarmonyPostfix]
    public static void PopulateButtonsPostfix(MeetingHud __instance)
    {
        if (__instance.playerStates == null) return;

        foreach (var area in __instance.playerStates) GhoulMeetingSwap.AttachTo(area);
    }
}