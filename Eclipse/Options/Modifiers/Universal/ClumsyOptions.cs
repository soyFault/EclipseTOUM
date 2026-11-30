using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.Utilities;
using Eclipse.Modifiers.Game.Universal;
using TownOfUs.Options;
using UnityEngine;

namespace Eclipse.Options.Modifiers.Universal;

public sealed class ClumsyOptions : AbstractTouModifierOptionGroup<ClumsyModifier>
{
    public override Func<bool> GroupVisible => () => RoleOptions.IsClassicRoleAssignment;

    public override string GroupName => MiraLocaleManager.Get("Eclipse.Modifier.Clumsy", "Clumsy");
    public override Color GroupColor => EclipseColors.Clumsy;
    public override uint GroupPriority => 100;

    [ModdedNumberOption("Eclipse.Option.Clumsy.FallChance", 5f, 120f, 5f, MiraNumberSuffixes.Percent)]
    public float FallChance { get; set; } = 45f;
    
    [ModdedToggleOption("Eclipse.Option.Clumsy.CanDie")]
    public bool CanFallDie { get; set; } = true;
    
}   