using MiraAPI.GameOptions;
using MiraAPI.GameOptions.OptionTypes;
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

    public ModdedNumberOption FallChance { get; } =
        new("Eclipse.Option.Clumsy.FallChance", 10f, 10f, 100f, 10f, MiraNumberSuffixes.Percent);
    
    public ModdedToggleOption CanDie { get; } =
        new("Eclipse.Option.Clumsy.CanDie", false);

    public ModdedNumberOption DeathChance { get; } =
        new("Eclipse.Option.Clumsy.DeathChance", 10f, 10f, 100f, 10f, MiraNumberSuffixes.Percent)
        {
            Visible = () => OptionGroupSingleton<ClumsyOptions>.Instance.CanDie.Value,
        };

    public ModdedToggleOption HideInCamoComms { get; } =
        new("Eclipse.Option.Clumsy.HideInCamoComms", true);
    
    public ModdedToggleOption AffectsCooldowns { get; } =
        new("Eclipse.Option.Clumsy.AffectsCooldowns", true);

    public ModdedNumberOption CooldownPenalty { get; } =
        new("Eclipse.Option.Clumsy.CooldownPenalty", 5f, 1f, 10f, 1f, MiraNumberSuffixes.Seconds)
        {
            Visible = () => OptionGroupSingleton<ClumsyOptions>.Instance.AffectsCooldowns.Value,
        };
}