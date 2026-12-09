using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.GameOptions.OptionTypes;
using MiraAPI.Utilities;
using Eclipse.Roles.Impostor.ImpostorPower;

namespace Eclipse.Options.Roles.Impostor;

public sealed class MarksmanOptions : AbstractOptionGroup<MarksmanRole>
{
    public override string GroupName => MiraLocaleManager.Get("Eclipse.Role.Marksman", "Marksman");
    
    [ModdedNumberOption("Eclipse.Option.Marksman.ReloadTime", 1f, 5f, 0.5f, MiraNumberSuffixes.Seconds)]
    public float ReloadTime { get; set; } = 3f;
    
    [ModdedNumberOption("Eclipse.Option.Marksman.AimTime", 5f, 8f, 0.5f, MiraNumberSuffixes.Seconds)]
    public float AimTime { get; set; } = 5f;
    
    [ModdedNumberOption("Eclipse.Option.Marksman.ZoomSize", 1.5f, 4f, 0.25f, MiraNumberSuffixes.Multiplier, "0.00")]
    public float ZoomSize { get; set; } = 2.5f;
    
    [ModdedNumberOption("Eclipse.Option.Marksman.AimVision", 1.5f, 6f, 0.25f, MiraNumberSuffixes.Multiplier, "0.00")]
    public float AimVision { get; set; } = 2.5f;

    [ModdedToggleOption("Eclipse.Option.Marksman.CanKillWithoutShooting")]
    public bool CanKillWithoutShooting { get; set; }
    
    public ModdedToggleOption SharedCooldown { get; set; } = new("Eclipse.Option.Marksman.SharedCooldown", true)
    {
        Visible = () => OptionGroupSingleton<MarksmanOptions>.Instance.CanKillWithoutShooting,
    };
    
    public ModdedNumberOption Shots { get; set; } = new("Eclipse.Option.Marksman.Shots", 2f, 1f, 5f, 1f, MiraNumberSuffixes.None, "0")
    {
        Visible = () => OptionGroupSingleton<MarksmanOptions>.Instance.CanKillWithoutShooting,
    };

    public ModdedNumberOption ShotsPerKill { get; set; } = new("Eclipse.Option.Marksman.ShotsPerKill", 1f, 0f, 3f, 1f, MiraNumberSuffixes.None, "0")
    {
        Visible = () => OptionGroupSingleton<MarksmanOptions>.Instance.CanKillWithoutShooting,
    };
    
    [ModdedNumberOption("Eclipse.Option.Marksman.RevealDuration", 3f, 10f, 0.5f, MiraNumberSuffixes.Seconds)]
    public float RevealDuration { get; set; } = 5f;
    
    [ModdedNumberOption("Eclipse.Option.Marksman.ArrowUpdateInterval", 0f, 5f, 0.5f, MiraNumberSuffixes.Seconds)]
    public float ArrowUpdateInterval { get; set; }

    [ModdedToggleOption("Eclipse.Option.Marksman.SeesOwnArrow")]
    public bool SeesOwnArrow { get; set; } = true;

    [ModdedToggleOption("Eclipse.Option.Marksman.CanVent")]
    public bool CanVent { get; set; }
    
    [ModdedToggleOption("Eclipse.Option.Marksman.ImpostorVision")]
    public bool ImpostorVision { get; set; } = true;
}