using Eclipse.Modules.Maps;
using Eclipse.Options.Maps;
using HarmonyLib;
using MiraAPI.GameOptions;

namespace Eclipse.Patches;

[HarmonyPatch(typeof(ShipStatus), nameof(ShipStatus.Awake))]
[HarmonyAfter("auavengers.tou.mira")]
public static class ExpandedSkeldPatches
{
    public static void Prefix(ShipStatus __instance)
    {
        if (!IsSkeld(__instance)) return;

        var options = OptionGroupSingleton<ExpandedSkeldOptions>.Instance;
        if (options.KitchenActive) SkeldKitchen.Build(__instance);
    }
    
    private static bool IsSkeld(ShipStatus ship)
    {
        return ship.Type == ShipStatus.MapType.Ship &&
               ship.name.StartsWith("SkeldShip", System.StringComparison.Ordinal);
    }
}