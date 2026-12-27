using MiraAPI.Utilities.Assets;
using Reactor.Utilities;
using UnityEngine;

namespace Eclipse.Assets;

public static class EclipseAssets
{
    private const string ShortPath = "Eclipse.Resources";

    public static readonly AssetBundle EcBundle =
        AssetBundleManager.Load(typeof(EclipsePlugin).Assembly, "eclipse-assets");

    public static LoadableAsset<Sprite> NoIcon { get; } =
        new LoadableResourceAsset($"{ShortPath}.NoIcon.png", typeof(EclipsePlugin).Assembly);

    public static LoadableAsset<Sprite> Banner { get; } = new EclipseBundleSprite("Banner");

    public static LoadableAsset<GameObject> SkeldKitchen { get; } =
        new LoadableBundleAsset<GameObject>("SkeldKitchen", EcBundle);

    public static LoadableAsset<Sprite> SkeldKitchenMap { get; } =
        new LoadableBundleAsset<Sprite>("SkeldKitchenMap", EcBundle);

    public static LoadableAsset<GameObject> CoffeeMinigame { get; } =
        new LoadableBundleAsset<GameObject>("CoffeeMinigame", EcBundle);
}