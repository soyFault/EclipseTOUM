using Eclipse.Modules.Maps;
using HarmonyLib;

namespace Eclipse.Patches;

/// <summary>
///     Al arrancar el juego, empieza a cargar Mira HQ en segundo plano (ver MapPrefabs).
/// </summary>
/// <remarks>
///     AmongUsClient.Awake se puede parchear en Android (analizador de allofus.dev 2026.9.29: «matched»).
///     Es el mismo sitio que usa Town of Us para cargar los otros barcos.
/// </remarks>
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