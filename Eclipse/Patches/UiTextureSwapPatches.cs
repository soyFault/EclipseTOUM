using Eclipse.Modules;
using HarmonyLib;
using MiraAPI.Utilities.Assets;
using UnityEngine;

namespace Eclipse.Patches;

[HarmonyPatch]
public static class UiTextureSwapPatches
{
    [HarmonyPrepare]
    public static bool Prepare()
    {
        return BlueTheme.Enabled;
    }

    [HarmonyPatch(typeof(HudManager), nameof(HudManager.Start))]
    [HarmonyPostfix]
    public static void HudManagerStartPostfix()
    {
        UiTextureSwap.Apply();
    }

    [HarmonyPatch(typeof(SpriteTools), nameof(SpriteTools.LoadTextureFromResourcePath))]
    [HarmonyPostfix]
    public static void LoadTextureFromResourcePathPostfix(Texture2D __result)
    {
        UiTextureSwap.ApplyTo(__result);
    }
}