using Eclipse.Assets;
using Il2CppInterop.Runtime;
using UnityEngine;

namespace Eclipse.Modules;

public sealed class SpritePartSwap
{
    private const string Separator = "__";

    private const int MaxPages = 64;

    private readonly string[] _groups;

    private Dictionary<string, Sprite>? _byName;

    private readonly Dictionary<IntPtr, Sprite?> _cache = new();

    private readonly HashSet<IntPtr> _ownSprites = new();

    public SpritePartSwap(params string[] groups)
    {
        _groups = groups;
    }

    public bool IsOwn(Sprite? sprite) => sprite != null && _ownSprites.Contains(sprite.Pointer);

    public bool Has(Sprite? gameSprite) => gameSprite != null && GetVersion(gameSprite) != null;

    public bool Apply(SpriteRenderer renderer)
    {
        var current = renderer.sprite;
        if (current == null || IsOwn(current))
        {
            return false;
        }

        var own = GetVersion(current);
        if (own == null)
        {
            return false;
        }

        renderer.sprite = own;
        return true;
    }

    private Sprite? GetVersion(Sprite gameSprite)
    {
        var key = gameSprite.Pointer;
        if (!_cache.TryGetValue(key, out var sprite))
        {
            var texture = gameSprite.texture;
            var name = texture == null ? null : texture.name + Separator + gameSprite.name;
            sprite = name != null && Load().TryGetValue(name, out var found) ? found : null;
            _cache[key] = sprite;
        }

        return sprite;
    }

    private Dictionary<string, Sprite> Load()
    {
        if (_byName != null)
        {
            return _byName;
        }

        _byName = new Dictionary<string, Sprite>();
        var spriteType = Il2CppType.Of<Sprite>();
        foreach (var group in _groups)
        {
            var pages = 0;
            for (var n = 0; n < MaxPages; n++)
            {
                var assets = EclipseAssets.EcBundle.LoadAssetWithSubAssets($"{group}_{n}", spriteType);
                if (assets == null || assets.Length == 0)
                {
                    break;
                }

                pages++;
                foreach (var asset in assets)
                {
                    var sprite = asset?.TryCast<Sprite>();
                    if (sprite == null)
                    {
                        continue;
                    }

                    sprite.hideFlags |= HideFlags.DontUnloadUnusedAsset;
                    if (sprite.texture != null)
                    {
                        sprite.texture.hideFlags |= HideFlags.DontUnloadUnusedAsset;
                    }

                    if (!_byName.TryAdd(sprite.name, sprite))
                    {
                        Warning($"SpritePartSwap: el corte '{sprite.name}' está repetido en '{group}'; se usa el primero.");
                        continue;
                    }

                    _ownSprites.Add(sprite.Pointer);
                }
            }

            if (pages == 0)
            {
                Info($"SpritePartSwap: no hay páginas '{group}_N' en el bundle; se usan las hojas enteras o las del juego.");
            }
        }

        return _byName;
    }
}