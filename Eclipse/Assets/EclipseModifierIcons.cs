using MiraAPI.Utilities.Assets;
using UnityEngine;

namespace Eclipse.Assets;

public static class EclipseModifierIcons
{
    // Universal
    public static LoadableAsset<Sprite> Clumsy { get; } = new EclipseBundleSprite("Clumsy");
    public static LoadableAsset<Sprite> Ghoul { get; } = new EclipseBundleSprite("Ghoul");
}