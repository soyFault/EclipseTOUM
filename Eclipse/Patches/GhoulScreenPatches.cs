using Eclipse.Modules.Ghoul;
using HarmonyLib;

namespace Eclipse.Patches;

[HarmonyPatch]
public static class GhoulScreenPatches
{
    private static Minigame? _lastMinigame;

    [HarmonyPatch(typeof(Minigame), nameof(Minigame.Begin))]
    [HarmonyPostfix]
    public static void MinigameBeginPostfix(Minigame __instance)
    {
        GhoulScreenSwap.AttachTo(__instance.gameObject);
    }
    
    [HarmonyPatch(typeof(UploadDataGame), nameof(UploadDataGame.Begin))]
    [HarmonyPostfix]
    public static void UploadDataGameBeginPostfix(UploadDataGame __instance)
    {
        GhoulScreenSwap.AttachTo(__instance.Runner.gameObject, true);
    }

    [HarmonyPatch(typeof(ProcessDataMinigame), nameof(ProcessDataMinigame.Begin))]
    [HarmonyPostfix]
    public static void ProcessDataMinigameBeginPostfix(ProcessDataMinigame __instance)
    {
        GhoulScreenSwap.AttachTo(__instance.Runner.gameObject, true);
    }

    [HarmonyPatch(typeof(HudManager), nameof(HudManager.Update))]
    [HarmonyPostfix]
    public static void HudManagerUpdatePostfix()
    {
        if (!GhoulAppearance.AnyGhoul) return;

        var minigame = Minigame.Instance;
        if (ReferenceEquals(minigame, _lastMinigame)) return;

        _lastMinigame = minigame;
        if (minigame is null || minigame.m_CachedPtr == IntPtr.Zero) return;

        GhoulScreenSwap.AttachTo(minigame.gameObject);
    }

    [HarmonyPatch(typeof(HudManager), nameof(HudManager.Start))]
    [HarmonyPostfix]
    public static void HudManagerStartPostfix(HudManager __instance)
    {
        GhoulAppearance.Reset();
        _lastMinigame = null;
        GhoulScreenSwap.AttachTo(__instance.gameObject);
        
        if (!DestroyableSingleton<ModManager>.InstanceExists) return;

        GhoulScreenSwap.AttachTo(DestroyableSingleton<ModManager>.Instance.ModStamp.gameObject);
    }

    [HarmonyPatch(typeof(HudManager), nameof(HudManager.ShowEmblem))]
    [HarmonyPrefix]
    public static void ShowEmblemPrefix(HudManager __instance)
    {
        GhoulScreenSwap.AttachTo(__instance.shhhEmblem.gameObject);
    }
}