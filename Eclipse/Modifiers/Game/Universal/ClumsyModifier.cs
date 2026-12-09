using Eclipse.Assets;
using Eclipse.Options;
using Eclipse.Options.Modifiers.Universal;
using MiraAPI.GameOptions;
using MiraAPI.Modifiers;
using MiraAPI.Utilities.Assets;
using TownOfUs.Modifiers;
using TownOfUs.Modifiers.Game;
using TownOfUs.Modules.Wiki;
using TownOfUs.Utilities;
using TownOfUs.Utilities.Appearances;
using UnityEngine;

namespace Eclipse.Modifiers.Game.Universal;

public sealed class ClumsyModifier : UniversalGameModifier, IWikiDiscoverable
{
    private const float CheckInterval = 5f;
    
    private const float MovingSquaredSpeed = 0.05f;
    
    private const float DownwardSpeed = -0.01f;
    
    private float _movedTime;

    public override ModifierUiConfiguration Configuration => new(
        EclipseColors.Clumsy,
        TmpSpriteUtils.CreateSpriteAsset(EclipseModifierIcons.Clumsy, "Eclipse.Modifier.Universal.Clumsy", 1.45f));

    public override string IdPart => "Clumsy";

    public override string ModifierName => MiraLocaleManager.Get($"Eclipse.Modifier.{IdPart}");

    public override LoadableAsset<Sprite>? ModifierIcon => EclipseModifierIcons.Clumsy;

    public override ModifierFaction FactionType => ModifierFaction.UniversalPassive;

    public override Color FreeplayFileColor => EclipseColors.Clumsy;
    
    public override string IntroInfo => MiraLocaleManager.Get($"Eclipse.Modifier.{IdPart}.IntroInfo");

    public override string GetDescription()
    {
        return MiraLocaleManager.Get($"Eclipse.Modifier.{IdPart}.TabDescription");
    }

    public string GetAdvancedDescription()
    {
        return MiraLocaleManager.Get($"Eclipse.Modifier.{IdPart}.WikiDescription") + MiscUtils.AppendOptionsText(GetType());
    }

    public List<CustomButtonWikiDescription> Abilities { get; } = [];

    public override int GetAssignmentChance()
    {
        return OptionGroupSingleton<UniversalModifierOptions>.Instance.ClumsyChance;
    }

    public override int GetAmountPerGame()
    {
        return OptionGroupSingleton<UniversalModifierOptions>.Instance.ClumsyAmount;
    }
    
    public override void FixedUpdate()
    {
        base.FixedUpdate();

        if (!Player.AmOwner)
        {
            return;
        }
        
        var velocity = Player.MyPhysics.body.velocity;
        if (velocity.sqrMagnitude < MovingSquaredSpeed || !CanFall())
        {
            return;
        }

        _movedTime += Time.fixedDeltaTime;
        if (_movedTime < CheckInterval)
        {
            return;
        }

        _movedTime -= CheckInterval;
        RollFall(velocity);
    }

    public override void OnMeetingStart()
    {
        _movedTime = 0f;
    }

    private void RollFall(Vector2 velocity)
    {
        var options = OptionGroupSingleton<ClumsyOptions>.Instance;
        if (UnityEngine.Random.Range(0f, 100f) >= options.FallChance.Value)
        {
            return;
        }

        var variant = velocity.y < DownwardSpeed ? 2 : 1;
        var deadly = options.CanDie.Value && UnityEngine.Random.Range(0f, 100f) < options.DeathChance.Value;

        Player.RpcAddModifier<ClumsyFallModifier>(variant, deadly);
    }
    
    private bool CanFall()
    {
        if (Player.Data == null || Player.Data.IsDead || ShipStatus.Instance == null)
        {
            return false;
        }
        
        if (OptionGroupSingleton<ClumsyOptions>.Instance.HideInCamoComms.Value
            && Player.GetAppearanceType() == TownOfUsAppearances.Camouflage)
        {
            return false;
        }
        
        if (!Player.CanMove || Player.onLadder || Player.inMovingPlat)
        {
            return false;
        }

        var animations = Player.MyPhysics.Animations;
        if (animations.IsPlayingAnyLadderAnimation() || animations.IsPlayingClimbAnimation() || animations.IsPlayingEnterVentAnimation())
        {
            return false;
        }
        
        return Player.MyPhysics.bodyType == PlayerBodyTypes.Normal && !Player.HasModifier<ClumsyFallModifier>();
    }
}