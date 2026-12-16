using Eclipse.Assets;
using Eclipse.Modules.Ghoul;
using Eclipse.Options;
using MiraAPI.GameOptions;
using MiraAPI.Utilities.Assets;
using TownOfUs.Modifiers;
using TownOfUs.Modifiers.Game;
using TownOfUs.Modules.Wiki;
using TownOfUs.Utilities;
using UnityEngine;

namespace Eclipse.Modifiers.Game.Universal;

public sealed class GhoulModifier : UniversalGameModifier, IWikiDiscoverable
{
    public override ModifierUiConfiguration Configuration => new(
        EclipseColors.Ghoul,
        TmpSpriteUtils.CreateSpriteAsset(EclipseModifierIcons.Ghoul, "Eclipse.Modifier.Universal.Ghoul", 1.45f));

    public override string IdPart => "Ghoul";

    public override string ModifierName => MiraLocaleManager.Get($"Eclipse.Modifier.{IdPart}");

    public override LoadableAsset<Sprite>? ModifierIcon => EclipseModifierIcons.Ghoul;

    public override ModifierFaction FactionType => ModifierFaction.UniversalPassive;

    public override Color FreeplayFileColor => EclipseColors.Ghoul;
    public override string IntroInfo => MiraLocaleManager.Get($"Eclipse.Modifier.{IdPart}.IntroInfo");

    public string GetAdvancedDescription()
    {
        return MiraLocaleManager.Get($"Eclipse.Modifier.{IdPart}.WikiDescription") +
               MiscUtils.AppendOptionsText(GetType());
    }

    public List<CustomButtonWikiDescription> Abilities { get; } = [];

    public override string GetDescription()
    {
        return MiraLocaleManager.Get($"Eclipse.Modifier.{IdPart}.TabDescription");
    }

    public override int GetAssignmentChance()
    {
        return OptionGroupSingleton<UniversalModifierOptions>.Instance.GhoulChance;
    }

    public override int GetAmountPerGame()
    {
        return OptionGroupSingleton<UniversalModifierOptions>.Instance.GhoulAmount;
    }

    public override void OnActivate()
    {
        base.OnActivate();
        GhoulAppearance.SetGhoul(Player, true);

        foreach (var player in PlayerControl.AllPlayerControls) GhoulBody.AttachTo(player);
    }

    public override void OnDeactivate()
    {
        base.OnDeactivate();
        GhoulAppearance.SetGhoul(Player, false);
    }
}