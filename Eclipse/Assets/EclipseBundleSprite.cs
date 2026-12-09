using MiraAPI.Utilities.Assets;
using Reactor.Utilities;
using Reactor.Utilities.Extensions;
using UnityEngine;

namespace Eclipse.Assets;

public sealed class EclipseBundleSprite(string name) : LoadableAsset<Sprite>
{
    private bool _missing;

    public override Sprite LoadAsset()
    {

        if (LoadedAsset != null)
        {
            return LoadedAsset;
        }

        if (!_missing)
        {
            var sprite = EclipseAssets.EcBundle.LoadAsset<Sprite>(name);
            if (sprite != null)
            {
                LoadedAsset = sprite;
                return sprite;
            }

            _missing = true;
            Warning($"El bundle no contiene un sprite llamado '{name}'. Se usa NoIcon.");
        }

        return EclipseAssets.NoIcon.LoadAsset();
    }
}