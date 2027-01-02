using Eclipse.Modules.Ghoul;
using HarmonyLib;
using TownOfUs.Modules;

namespace Eclipse.Patches;

[HarmonyPatch]
public static class GhoulMeetingPatches
{
    [HarmonyPatch(typeof(MeetingHud), nameof(MeetingHud.PopulateButtons))]
    [HarmonyPostfix]
    public static void PopulateButtonsPostfix(MeetingHud __instance)
    {
        foreach (var area in __instance.playerStates) GhoulMeetingSwap.AttachTo(area);
    }

    [HarmonyPatch(typeof(MeetingMenu), nameof(MeetingMenu.GenButtons))]
    [HarmonyPostfix]
    public static void GenButtonsPostfix(MeetingMenu __instance)
    {
        foreach (var button in __instance.Buttons.Values.Where(button => button != null))
            GhoulScreenSwap.AttachTo(button);
    }
}