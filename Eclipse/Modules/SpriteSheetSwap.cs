using Eclipse.Assets;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Reactor.Utilities.Extensions;
using UnityEngine;

namespace Eclipse.Modules;
// This is currently unused but I don't delete it bc I may revisit this some time
// Claude made this btw
public sealed class SpriteSheetSwap
{
    private readonly Dictionary<string, string> _sheetNames;

    private readonly Dictionary<string, Texture2D?> _sheets = new();

    private readonly Dictionary<IntPtr, Sprite?> _cache = new();
    
    private readonly HashSet<IntPtr> _ownSprites = new();

    public SpriteSheetSwap(params (string GameSheet, string OwnSheet)[] sheets)
    {
        _sheetNames = sheets.ToDictionary(pair => pair.GameSheet, pair => pair.OwnSheet);
    }
    
    public bool IsOwn(Sprite? sprite) => sprite != null && _ownSprites.Contains(sprite.Pointer);
    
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
            sprite = Create(gameSprite);
            _cache[key] = sprite;
        }

        return sprite;
    }

    private Sprite? Create(Sprite gameSprite)
    {
        var gameSheet = gameSprite.texture;
        if (!_sheetNames.TryGetValue(gameSheet.name, out var ownName))
        {
            return null;
        }

        var ownSheet = LoadSheet(ownName);
        if (ownSheet == null || ownSheet.width != gameSheet.width || ownSheet.height != gameSheet.height)
        {
            return null;
        }

        var rect = gameSprite.rect;
        var pivot = new Vector2(gameSprite.pivot.x / rect.width, gameSprite.pivot.y / rect.height);
        var sprite = Sprite.Create(ownSheet, rect, pivot, gameSprite.pixelsPerUnit, 0, SpriteMeshType.FullRect, Vector4.zero, false);
        CopyGeometry(gameSprite, sprite);
        sprite.name = $"{ownName}_{gameSprite.name}";
        sprite.hideFlags |= HideFlags.DontUnloadUnusedAsset;
        _ownSprites.Add(sprite.Pointer);
        return sprite;
    }
    
    private static bool _geometryWarned;
    
    private static void CopyGeometry(Sprite gameSprite, Sprite ownSprite)
    {
        try
        {
            var gameVertices = gameSprite.vertices;
            var triangles = gameSprite.triangles;
            if (gameVertices == null || triangles == null || gameVertices.Length < 3 || triangles.Length < 3)
            {
                return;
            }

            var rect = gameSprite.rect;
            var pixelsPerUnit = gameSprite.pixelsPerUnit;
            var pivot = gameSprite.pivot;

            var vertices = new Il2CppStructArray<Vector2>(gameVertices.Length);
            for (var i = 0; i < gameVertices.Length; i++)
            {
                var vertex = gameVertices[i];
                vertices[i] = new Vector2(
                    Mathf.Clamp((vertex.x * pixelsPerUnit) + pivot.x, 0f, rect.width),
                    Mathf.Clamp((vertex.y * pixelsPerUnit) + pivot.y, 0f, rect.height));
            }

            ownSprite.OverrideGeometry(vertices, triangles);
        }
        catch (Exception e)
        {
            if (!_geometryWarned)
            {
                _geometryWarned = true;
                Warning($"SpriteSheetSwap: no se pudo copiar la malla de '{gameSprite.name}' ({e.Message}). Se usa el rectángulo entero.");
            }
        }
    }

    private Texture2D? LoadSheet(string name)
    {
        if (!_sheets.TryGetValue(name, out var sheet))
        {
            sheet = EclipseAssets.EcBundle.LoadAsset<Texture2D>(name);
            if (sheet != null)
            {
                sheet.hideFlags |= HideFlags.DontUnloadUnusedAsset;
            }

            _sheets[name] = sheet;
        }

        return sheet;
    }
}