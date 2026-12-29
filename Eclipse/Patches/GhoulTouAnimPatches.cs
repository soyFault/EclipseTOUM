using Eclipse.Modules.Ghoul;
using HarmonyLib;
using TownOfUs.Modules;
using TownOfUs.Modules.Anims;
using UnityEngine;

namespace Eclipse.Patches;

[HarmonyPatch]
public static class GhoulTouAnimPatches
{
    [HarmonyPatch(typeof(AnimStore), nameof(AnimStore.SpawnAnimBody))]
    [HarmonyPostfix]
    public static void SpawnAnimBodyPostfix(PlayerControl player, GameObject __result)
    {
        if (__result != null && GhoulAppearance.LooksGhoul(player)) GhoulTouAnimSwap.AttachTo(__result);
    }

    [HarmonyPatch(typeof(StonedPlayer), nameof(StonedPlayer.CreateStone))]
    [HarmonyPostfix]
    public static void CreateStonePostfix(PlayerControl player, StonedPlayer __result)
    {
        if (GhoulAppearance.IsGhoul(player.PlayerId)) GhoulTouAnimSwap.AttachTo(__result.gameObject, true);
    }
}