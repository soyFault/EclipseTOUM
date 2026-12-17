using MiraAPI.GameOptions;
using MiraAPI.GameOptions.OptionTypes;
using MiraAPI.Utilities.Assets;
using TownOfUs.Assets;
using UnityEngine;

namespace Eclipse.Options.Maps;

public sealed class ExpandedSkeldOptions : AbstractOptionGroup
{
    public override string GroupName => MiraLocaleManager.Get("Eclipse.Options.ExpandedSkeld", "The Skeld");
    
    public override MenuCategory ParentMenu => MenuCategory.CustomOne;

    public override uint GroupPriority => 1;

    public override Color GroupColor => new Color32(188, 206, 200, 255);

    public override LoadableAsset<Sprite> Sprite => TouAssets.IconSkeld;

    public ModdedToggleOption Enabled { get; set; } = new("Eclipse.Option.ExpandedSkeld.Enabled", true);

    public ModdedToggleOption Kitchen { get; set; } = new("Eclipse.Option.ExpandedSkeld.Kitchen", true)
    {
        Visible = () => OptionGroupSingleton<ExpandedSkeldOptions>.Instance.Enabled.Value
    };

    public ModdedToggleOption Bathrooms { get; set; } = new("Eclipse.Option.ExpandedSkeld.Bathrooms", true)
    {
        Visible = () => OptionGroupSingleton<ExpandedSkeldOptions>.Instance.Enabled.Value
    };

    public ModdedToggleOption Greenhouse { get; set; } = new("Eclipse.Option.ExpandedSkeld.Greenhouse", true)
    {
        Visible = () => OptionGroupSingleton<ExpandedSkeldOptions>.Instance.Enabled.Value
    };

    public bool KitchenActive => Enabled.Value && Kitchen.Value;
}