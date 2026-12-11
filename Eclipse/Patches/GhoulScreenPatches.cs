using Eclipse.Modules.Ghoul;
using HarmonyLib;

namespace Eclipse.Patches;

[HarmonyPatch]
public static class GhoulScreenPatches
{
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
        if (__instance.Runner != null) GhoulScreenSwap.AttachTo(__instance.Runner.gameObject, true);
    }

    [HarmonyPatch(typeof(ProcessDataMinigame), nameof(ProcessDataMinigame.Begin))]
    [HarmonyPostfix]
    public static void ProcessDataMinigameBeginPostfix(ProcessDataMinigame __instance)
    {
        if (__instance.Runner != null) GhoulScreenSwap.AttachTo(__instance.Runner.gameObject, true);
    }

    [HarmonyPatch(typeof(HudManager), nameof(HudManager.Update))]
    [HarmonyPostfix]
    public static void HudManagerUpdatePostfix()
    {
        var minigame = Minigame.Instance;
        if (minigame != null) GhoulScreenSwap.AttachTo(minigame.gameObject);
    }

    [HarmonyPatch(typeof(HudManager), nameof(HudManager.Start))]
    [HarmonyPostfix]
    public static void HudManagerStartPostfix(HudManager __instance)
    {
        GhoulScreenSwap.AttachTo(__instance.gameObject);
        
        if (!DestroyableSingleton<ModManager>.InstanceExists) return;

        var stamp = DestroyableSingleton<ModManager>.Instance.ModStamp;
        if (stamp != null) GhoulScreenSwap.AttachTo(stamp.gameObject);
    }

    [HarmonyPatch(typeof(HudManager), nameof(HudManager.ShowEmblem))]
    [HarmonyPrefix]
    public static void ShowEmblemPrefix(HudManager __instance)
    {
        if (__instance.shhhEmblem != null) GhoulScreenSwap.AttachTo(__instance.shhhEmblem.gameObject);
    }
}