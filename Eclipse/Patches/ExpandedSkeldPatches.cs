using Eclipse.Modules.Maps;
using Eclipse.Options.Maps;
using HarmonyLib;
using MiraAPI.GameOptions;
using TownOfUs;

namespace Eclipse.Patches;

[HarmonyPatch(typeof(ShipStatus), nameof(ShipStatus.Awake))]
[HarmonyAfter(TownOfUsPlugin.Id)]
public static class ExpandedSkeldPatches
{
    public static void Prefix(ShipStatus __instance)
    {
        if (!IsNormalSkeld(__instance)) return;

        var options = OptionGroupSingleton<ExpandedSkeldOptions>.Instance;
        if (options.KitchenActive) SkeldKitchen.Build(__instance);
    }
    
    private static bool IsNormalSkeld(ShipStatus ship)
    {
        return ship.Type == ShipStatus.MapType.Ship &&
               ship.name.StartsWith("SkeldShip", System.StringComparison.Ordinal);
    }
}

[HarmonyPatch(typeof(ShipStatus), nameof(ShipStatus.FixedUpdate))]
public static class ExpandedSkeldVentPatches
{
    public static void Postfix()
    {
        SkeldKitchenVents.KeepLinks();
    }
}