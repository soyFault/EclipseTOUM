using MiraAPI.Utilities.Assets;
using Reactor.Utilities;
using UnityEngine;

namespace Eclipse.Assets;

public static class EclipseAssets
{
    private static AssetBundle? _bundle;
    private static bool _bundleTried;

    public static AssetBundle? EcBundle
    {
        get
        {
            if (_bundleTried)
            {
                return _bundle;
            }

            _bundleTried = true;
            try
            {
                _bundle = AssetBundleManager.Load("eclipse-assets");
            }
            catch (AssetBundleNotFoundException)
            {
                Warning("No hay un assetbundle 'eclipse-assets' incrustado todavía. Se usarán imágenes provisionales.");
            }

            return _bundle;
        }
    }

    public static LoadableAsset<Sprite> Banner { get; } = new EclipseBundleSprite("Banner");
}