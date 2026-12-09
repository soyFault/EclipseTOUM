using Eclipse.Modifiers.Game.Universal;
using MiraAPI.GameOptions;
using MiraAPI.Modifiers;
using TownOfUs.Modifiers;
using TownOfUs.Options.Maps;
using TownOfUs.Utilities.Appearances;

namespace Eclipse.Modules.Ghoul;

public static class GhoulAppearance
{
    public static bool LooksGhoul(PlayerControl? player)
    {
        if (player == null || player.Data == null || player.MyPhysics == null)
        {
            return false;
        }

        if (player.MyPhysics.bodyType != PlayerBodyTypes.Normal)
        {
            return false;
        }
        
        switch (player.GetAppearanceType())
        {
            case TownOfUsAppearances.MushroomMixUp:
                return false;

            case TownOfUsAppearances.Camouflage:
                if (OptionGroupSingleton<AdvancedSabotageOptions>.Instance.HidePlayerSizeInCamo.Value)
                {
                    return false;
                }

                break;
        }

        if (player.TryGetModifier<DisguisedModifier>(out var disguise) && disguise.Target != null)
        {
            return disguise.Target.HasModifier<GhoulModifier>();
        }
        
        return player.HasModifier<GhoulModifier>();
    }
    
    public static bool IsGhoulColor(int colorId)
    {
        foreach (var player in PlayerControl.AllPlayerControls)
        {
            if (player == null || player.Data == null || player.Data.DefaultOutfit == null)
            {
                continue;
            }

            if (player.Data.DefaultOutfit.ColorId == colorId)
            {
                return player.HasModifier<GhoulModifier>();
            }
        }

        return false;
    }
}