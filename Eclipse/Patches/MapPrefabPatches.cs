using Eclipse.Modules.Maps;
using HarmonyLib;

namespace Eclipse.Patches;

[HarmonyPatch(typeof(MainMenuManager), nameof(MainMenuManager.Start))]
public static class MapPrefabPatches
{
    public static void Postfix()
    {
        MapPrefabs.LoadMiraHq();
    }
}