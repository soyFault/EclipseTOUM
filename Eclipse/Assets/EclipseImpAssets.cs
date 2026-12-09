using MiraAPI.Utilities.Assets;
using UnityEngine;

namespace Eclipse.Assets;

public static class EclipseImpAssets
{
    // THIS FILE SHOULD ONLY HOLD BUTTONS AND ROLE BANNERS, EVERYTHING ELSE BELONGS IN EclipseAssets.cs
    
    // Marksman
    public static LoadableAsset<Sprite> MarksmanShootSprite { get; } = new EclipseBundleSprite("MarksmanShoot");
    public static LoadableAsset<Sprite> MarksmanReloadSprite { get; } = new EclipseBundleSprite("MarksmanReload");
    public static LoadableAsset<Sprite> MarksmanMarkSprite { get; } = new EclipseBundleSprite("MarksmanMark");
}