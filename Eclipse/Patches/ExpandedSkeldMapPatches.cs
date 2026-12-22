using Eclipse.Modules.Maps;
using HarmonyLib;

namespace Eclipse.Patches;

[HarmonyPatch(typeof(MapBehaviour), nameof(MapBehaviour.Awake))]
public static class ExpandedSkeldMapPatches
{
    public static void Postfix(MapBehaviour __instance)
    {
        if (SkeldKitchen.IsBuilt) SkeldKitchenMap.Build(__instance);
    }
}

[HarmonyPatch(typeof(MapBehaviour), nameof(MapBehaviour.FixedUpdate))]
public static class ExpandedSkeldMapColorPatches
{
    public static void Postfix()
    {
        SkeldKitchenMap.FollowColor();
    }
}