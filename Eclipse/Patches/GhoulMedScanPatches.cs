using System.Text.RegularExpressions;
using Eclipse.Modules.Ghoul;
using HarmonyLib;

namespace Eclipse.Patches;

[HarmonyPatch]
public static class GhoulMedScanPatches
{
    private const string TownOfUsHarmonyId = "auavengers.tou.mira";
    private static readonly Regex Height = new("\\d+' \\d+\"", RegexOptions.Compiled);
    private static readonly Regex Weight = new("\\d+ ?lb", RegexOptions.Compiled | RegexOptions.IgnoreCase);

    [HarmonyPatch(typeof(MedScanMinigame), nameof(MedScanMinigame.Begin))]
    [HarmonyPostfix]
    [HarmonyAfter(TownOfUsHarmonyId)]
    public static void BeginPostfix(MedScanMinigame __instance)
    {
        if (!GhoulAppearance.IsGhoul(PlayerControl.LocalPlayer.PlayerId)) return;
        var text = Height.Replace(__instance.completeString, "1' 9\"", 1);
        __instance.completeString = Weight.Replace(text, "54lb", 1);
    }
}