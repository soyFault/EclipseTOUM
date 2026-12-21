using BepInEx.Configuration;
using Eclipse.Assets;
using MiraAPI.LocalSettings;
using MiraAPI.LocalSettings.Attributes;
using MiraAPI.Utilities.Assets;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace Eclipse.Options;

public sealed class EclipseLocalSettings(ConfigFile config) : LocalSettingsTab(config)
{
    private static readonly Vector3 RestPosition = new(-2.4f, 1.5f, 5.5f);
    private static readonly Vector3 HoverPosition = new(-3.55f, 1.5f, 5.5f);

    private const float TabSpacing = 0.6f;

    private static readonly LoadableAsset<Sprite> Icon = new EclipseBundleSprite("EclipseLocal");
    private static readonly Vector3 IconPosition = new(-0.5f, 0f, -2f);

    public const string InterfaceSection = "Interfaz";
    public const string BlueThemeKey = "Eclipse.Local.BlueTheme";

    public override string TabName => MiraLocaleManager.Get("Eclipse.Local.Tab", "Eclipse");

    public override LocalSettingTabAppearance TabAppearance { get; } = new() { TabIcon = Icon, HideIconOnHover = false };

    internal static bool HiddenFromMira { get; set; }

    public override bool ShouldCreateButton => !HiddenFromMira;

    internal GameObject? Content { get; private set; }

    public override GameObject CreateTab(OptionsMenuBehaviour instance)
    {
        Content = base.CreateTab(instance);
        return Content;
    }

    [LocalToggleSetting]
    public ConfigEntry<bool> BlueTheme { get; private set; } = config.Bind(InterfaceSection, BlueThemeKey, true);
/*
    [LocalToggleSetting]
    public ConfigEntry<bool> SmoothGc { get; private set; } = config.Bind("Rendimiento", "Eclipse.Local.SmoothGc", true);
    */

    public override GameObject CreateTabButton(OptionsMenuBehaviour instance, ref int tabIdx, ref float offset)
    {
        var button = base.CreateTabButton(instance, ref tabIdx, ref offset);

        offset -= TabSpacing;

        var tab = button.transform;
        var text = tab.Find("Text_TMP").GetComponent<TextMeshPro>();
        MoveTo(tab, text, hover: false);

        var icon = tab.Find("sprite");
        if (icon != null) icon.localPosition = IconPosition;

        var passiveButton = button.GetComponent<PassiveButton>();
        passiveButton.OnMouseOver.AddListener((UnityAction)(() => MoveTo(tab, text, hover: true)));
        passiveButton.OnMouseOut.AddListener((UnityAction)(() => MoveTo(tab, text, hover: false)));
        return button;
    }

    private static void MoveTo(Transform tab, TextMeshPro text, bool hover)
    {
        tab.localPosition = hover ? HoverPosition : RestPosition;
        text.transform.localPosition = new Vector3(hover ? 0.024f : -0.1f, 0f, 0f);
        text.alignment = hover ? TextAlignmentOptions.Right : TextAlignmentOptions.Left;
    }
}