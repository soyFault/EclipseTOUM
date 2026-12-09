using MiraAPI.Colors;
using UnityEngine;

namespace Eclipse;

[RegisterCustomColors]
public static class EclipsePlayerColors
{
    // Will add more colors later

    public static CustomColor Halloween { get; } = new("Halloween",
        new Color32(218, 90, 42, 255),
        new Color32(59, 24, 119, 255),
        CustomColorBrightness.Darker);

    public static CustomColor Candy { get; } = new("Candy",
        new Color32(153, 244, 67, 255),
        new Color32(236, 68, 155, 255),
        CustomColorBrightness.Lighter);
    
    public static CustomColor Sunburn { get; } = new("Sunburn",
        new Color32(255, 255, 80, byte.MaxValue),
        new Color32(241, 42, 47, byte.MaxValue),
        CustomColorBrightness.Lighter);
}