using Eclipse.Assets;
using Eclipse.Modules.Ghoul;
using HarmonyLib;
using MiraAPI.Utilities.Assets;
using UnityEngine;

namespace Eclipse.Patches;

[HarmonyPatch]
public static class GhoulVitalsPatches
{
    private const string TownOfUsHarmonyId = "auavengers.tou.mira";

    private static readonly LoadableAsset<Sprite> GhoulBackground = new EclipseBundleSprite("VitalBgGhoul");

    [HarmonyPatch(typeof(VitalsMinigame), nameof(VitalsMinigame.Begin))]
    [HarmonyPostfix]
    [HarmonyAfter(TownOfUsHarmonyId)]
    public static void BeginPostfix(VitalsMinigame __instance)
    {
        if (!GhoulAppearance.AnyGhoul) return;

        foreach (var panel in __instance.vitals)
        {
            if (panel.IsDiscon) continue;
            
            if (panel.IsDead && !panel.Cardio.gameObject.activeSelf) continue;

            ShowGhoul(panel);
        }
    }
    
    [HarmonyPatch(typeof(VitalsPanel), nameof(VitalsPanel.SetDead))]
    [HarmonyPostfix]
    public static void SetDeadPostfix(VitalsPanel __instance)
    {
        ShowGhoul(__instance);
    }

    private static void ShowGhoul(VitalsPanel panel)
    {
        if (!GhoulAppearance.IsGhoul(panel.PlayerInfo.PlayerId)) return;

        panel.Background.sprite = GhoulBackground.LoadAsset();
        panel.Cardio.SetDead();
        panel.Cardio.color = EclipseColors.Ghoul;
    }
}