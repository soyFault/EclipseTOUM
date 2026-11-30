using MiraAPI.Utilities.Assets;
using Reactor.Utilities.Extensions;
using UnityEngine;

namespace Eclipse.Assets;


public sealed class EclipseBundleSprite(string name) : LoadableAsset<Sprite>
{
    public override Sprite LoadAsset()
    {
        if (LoadedAsset != null)
        {
            return LoadedAsset;
        }

        var bundle = EclipseAssets.EcBundle;
        if (bundle != null)
        {
            var sprite = bundle.LoadAsset<Sprite>(name);

         
            if (sprite != null)
            {
                LoadedAsset = sprite;
                return sprite;
            }

            // Si llegamos aquí, el nombre no coincide con nada del bundle: listamos lo que SÍ hay para corregirlo.
            Warning($"El bundle no contiene un sprite llamado '{name}'. Se usa uno provisional.");
        }

        LoadedAsset = CreatePlaceholder();
        return LoadedAsset;
    }

    // Cuadrado gris de 64x64 generado por código (no necesita ningún archivo).
    private static Sprite CreatePlaceholder()
    {
        var texture = new Texture2D(64, 64, TextureFormat.ARGB32, false);
        var pixels = new Color[64 * 64];
        for (var i = 0; i < pixels.Length; i++)
        {
            pixels[i] = new Color(0.55f, 0.55f, 0.55f, 1f);
        }

        texture.SetPixels(pixels);
        texture.Apply();
        return Sprite.Create(texture, new Rect(0, 0, 64, 64), new Vector2(0.5f, 0.5f), 100f);
    }
}