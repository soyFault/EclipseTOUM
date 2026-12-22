using Eclipse.Modules.Maps;
using HarmonyLib;

namespace Eclipse.Patches;

[HarmonyPatch(typeof(AmongUsClient), nameof(AmongUsClient.Awake))]
public static class MapPrefabPatches
{
    public static void Postfix()
    {
        MapPrefabs.LoadMiraHq();
    }
}

[HarmonyPatch(typeof(MainMenuManager), nameof(MainMenuManager.Start))]
public static class MapPrefabMainMenuPatches
{
    public static void Postfix()
    {
        MapPrefabs.LoadMiraHq();
    }
}