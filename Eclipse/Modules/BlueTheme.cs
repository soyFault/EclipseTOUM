using UnityEngine;

namespace Eclipse.Modules;

public static class BlueTheme
{
    public static readonly Color ButtonColor = new(0f, 0.75f, 1.5f, 1f);

    public static bool Enabled { get; set; } = true;

    private const float GameTurquoiseHue = 169f;
    private const float BlueHue = 199f;
    private const float MinHue = 150f;
    private const float MaxHue = 192f;
    private const float MinSaturation = 0.1f;
    private const float PaleSaturation = 0.35f;
    private const float PaleRange = 0.1f;
    private const float SaturationBoost = 1.22f;
    private const float ValueBoost = 1.45f;

    public static void TintRenderer(SpriteRenderer? renderer)
    {
        TintRenderer(renderer, ButtonColor);
    }

    public static void TintRenderer(SpriteRenderer? renderer, Color color)
    {
        if (renderer != null && !UiTextureSwap.IsSwapped(renderer))
        {
            renderer.material.color = color;
        }
    }

    public static Color ToBlue(Color color)
    {
        Color.RGBToHSV(color, out var hue, out var saturation, out var value);
        var degrees = hue * 360f;
        if (degrees is < MinHue or > MaxHue || saturation < MinSaturation)
        {
            return color;
        }

        var paleness = Mathf.Clamp01((PaleSaturation - saturation) / PaleRange);
        var newSaturation = Mathf.Lerp(1f, Mathf.Min(1f, saturation * SaturationBoost), paleness);
        var newValue = Mathf.Lerp(Mathf.Min(1f, value * ValueBoost), value, paleness);
        var blue = Color.HSVToRGB((degrees + BlueHue - GameTurquoiseHue) / 360f, newSaturation, newValue);
        blue.a = color.a;
        return blue;
    }
}