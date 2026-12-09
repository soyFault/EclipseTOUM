using HarmonyLib;
using Eclipse.Roles.Impostor.ImpostorPower;

namespace Eclipse.Patches;

[HarmonyPatch(typeof(ShipStatus), nameof(ShipStatus.CalculateLightRadius))]
public static class MarksmanVisionPatch
{
    [HarmonyPostfix]
    [HarmonyPriority(Priority.Last)]
    public static void Postfix(NetworkedPlayerInfo player, ref float __result)
    {
        if (player == null || player.IsDead || player.Object == null || !player.Object.AmOwner)
        {
            return;
        }
        if (player.Role is MarksmanRole { IsAiming: true } role)
        {
            __result *= role.AimVisionFactor;
        }
    }
}