using System.Globalization;
using Eclipse.Assets;
using HarmonyLib;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using MiraAPI.Utilities.Assets;
using UnityEngine;

namespace Eclipse.Patches;

[HarmonyPatch]
public static class UiTextureSwap
{
    private const string SheetName = "TemaAzul";

    private static Dictionary<string, List<Sprite>>? _regions;

    private static Il2CppStructArray<Color32>? _sheetPixels;

    private static readonly Dictionary<string, Texture2D> Composed = new();

    private const string SwappedMark = " (Eclipse)";
    private const string SkippedMark = " (Eclipse: original)";

    [HarmonyPatch(typeof(HudManager), nameof(HudManager.Start))]
    [HarmonyPostfix]
    public static void HudManagerStartPostfix()
    {
        Apply();
    }

    [HarmonyPatch(typeof(SpriteTools), nameof(SpriteTools.LoadTextureFromResourcePath))]
    [HarmonyPostfix]
    public static void LoadTextureFromResourcePathPostfix(Texture2D __result)
    {
        if (!GetRegions().TryGetValue(__result.name, out var pieces)) return;

        __result.name += Compose(__result, __result.name, pieces) ? SwappedMark : SkippedMark;
    }

    public static void Apply()
    {
        var regions = GetRegions();

        foreach (var asset in Resources.FindObjectsOfTypeAll(Il2CppType.Of<Texture2D>()))
        {
            var target = asset.TryCast<Texture2D>();
            if (target == null) continue;

            var name = target.name.Replace('|', '_');
            if (!regions.TryGetValue(name, out var pieces)) continue;

            target.name += Compose(target, name, pieces) ? SwappedMark : SkippedMark;
        }
        _sheetPixels = null;
    }

    public static bool IsSwapped(Texture? texture)
    {
        return texture != null && texture.name.EndsWith(SwappedMark, StringComparison.Ordinal);
    }

    public static bool IsSwapped(SpriteRenderer renderer)
    {
        return renderer.sprite != null && IsSwapped(renderer.sprite.texture);
    }

    private static bool Compose(Texture2D target, string name, List<Sprite> pieces)
    {
        if (target.isReadable) return Paint(target, name, pieces);

        if (target.format == TextureFormat.BC7) return CopyBlocks(target, name, pieces);

        if (target.format != TextureFormat.DXT5 && target.format != TextureFormat.RGBA32)
        {
            Warning($"UiTextureSwap: '{target.name}' is {target.format}. Keeping the original.");
            return false;
        }

        if (!Composed.TryGetValue(name, out var result))
        {
            result = Build(target, name, pieces);
            result.hideFlags |= HideFlags.DontUnloadUnusedAsset;
            Composed[name] = result;
        }

        if (result.width != target.width || result.height != target.height || result.format != target.format ||
            result.mipmapCount != target.mipmapCount)
        {
            Warning($"UiTextureSwap: '{target.name}' is {target.width}x{target.height} {target.format} " +
                    $"({target.mipmapCount} mips), the blue version is {result.width}x{result.height} " +
                    $"{result.format} ({result.mipmapCount} mips). Keeping the original.");
            return false;
        }

        Graphics.CopyTexture(result, target);
        return true;
    }

    private static bool Paint(Texture2D target, string name, List<Sprite> pieces)
    {
        var page = pieces[0].texture;
        var temporary = RenderTexture.GetTemporary(page.width, page.height, 0, RenderTextureFormat.ARGB32);
        Graphics.Blit(page, temporary);
        var previous = RenderTexture.active;
        RenderTexture.active = temporary;

        var pixels = target.GetPixels32();
        var width = target.width;
        foreach (var piece in pieces)
        {
            var (x, y, rect) = Place(piece, name, target);
            if (x < 0) continue;

            var pieceWidth = (int)rect.width;
            var pieceHeight = (int)rect.height;
            var region = new Texture2D(pieceWidth, pieceHeight, TextureFormat.RGBA32, false);
            region.ReadPixels(new Rect(rect.x, rect.y, pieceWidth, pieceHeight), 0, 0);
            var piecePixels = region.GetPixels32();
            UnityEngine.Object.Destroy(region);

            for (var row = 0; row < pieceHeight; row++)
            {
                var to = (y + row) * width + x;
                for (var column = 0; column < pieceWidth; column++)
                {
                    var pixel = piecePixels[row * pieceWidth + column];
                    if (pixel.a > 8 || pixels[to + column].a <= 8) pixels[to + column] = pixel;
                }
            }
        }

        RenderTexture.active = previous;
        RenderTexture.ReleaseTemporary(temporary);

        target.SetPixels32(pixels);
        target.Apply(false);
        return true;
    }

    private static bool CopyBlocks(Texture2D target, string name, List<Sprite> pieces)
    {
        var page = pieces[0].texture;
        if (page.format != target.format)
        {
            Warning($"UiTextureSwap: '{target.name}' is {target.format}, '{SheetName}' is {page.format}. " +
                    "Keeping the original.");
            return false;
        }

        foreach (var piece in pieces)
        {
            var (x, y, rect) = Place(piece, name, target);
            if (x < 0) continue;

            Graphics.CopyTexture(page, 0, 0, (int)rect.x, (int)rect.y, (int)rect.width, (int)rect.height,
                target, 0, 0, x, y);
        }

        return true;
    }

    private static (int X, int Y, Rect Rect) Place(Sprite piece, string name, Texture2D target)
    {
        var where = piece.name[(name.Length + 2)..].Split('_');
        var x = int.Parse(where[0], CultureInfo.InvariantCulture);
        var y = int.Parse(where[1], CultureInfo.InvariantCulture);
        var rect = piece.rect;
        if (x + (int)rect.width <= target.width && y + (int)rect.height <= target.height) return (x, y, rect);

        Warning($"UiTextureSwap: '{piece.name}' does not fit in '{target.name}'.");
        return (-1, -1, rect);
    }

    private static Texture2D Build(Texture2D target, string name, List<Sprite> pieces)
    {
        var page = pieces[0].texture;
        if (_sheetPixels == null)
        {
            var sheet = ReadBack(page, false);
            _sheetPixels = sheet.GetPixels32();
            UnityEngine.Object.Destroy(sheet);
        }

        var copy = ReadBack(target, target.mipmapCount > 1);
        var pixels = copy.GetPixels32();
        var width = target.width;

        foreach (var piece in pieces)
        {
            var (x, y, rect) = Place(piece, name, target);
            if (x < 0) continue;

            var pieceWidth = (int)rect.width;
            var pieceHeight = (int)rect.height;
            for (var row = 0; row < pieceHeight; row++)
            {
                var from = ((int)rect.y + row) * page.width + (int)rect.x;
                var to = (y + row) * width + x;
                for (var column = 0; column < pieceWidth; column++)
                {
                    var pixel = _sheetPixels[from + column];
                    if (pixel.a > 8) pixels[to + column] = pixel;
                }
            }
        }

        copy.SetPixels32(pixels);
        copy.Apply(true);
        if (target.format == TextureFormat.DXT5)
        {
            copy.Compress(true);
            copy.Apply(false);
        }
        copy.name = $"{target.name} (Eclipse)";
        return copy;
    }

    private static Texture2D ReadBack(Texture2D source, bool mipChain)
    {
        var temporary = RenderTexture.GetTemporary(source.width, source.height, 0, RenderTextureFormat.ARGB32);
        Graphics.Blit(source, temporary);

        var previous = RenderTexture.active;
        RenderTexture.active = temporary;
        var copy = new Texture2D(source.width, source.height, TextureFormat.RGBA32, mipChain);
        copy.ReadPixels(new Rect(0, 0, source.width, source.height), 0, 0);
        RenderTexture.active = previous;
        RenderTexture.ReleaseTemporary(temporary);
        return copy;
    }

    private static Dictionary<string, List<Sprite>> GetRegions()
    {
        if (_regions != null) return _regions;

        _regions = new Dictionary<string, List<Sprite>>();
        var assets = EclipseAssets.EcBundle.LoadAssetWithSubAssets(SheetName, Il2CppType.Of<Sprite>());
        if (assets == null || assets.Length == 0)
        {
            Warning($"UiTextureSwap: '{SheetName}' is not in the bundle.");
            return _regions;
        }

        foreach (var asset in assets)
        {
            var sprite = asset?.TryCast<Sprite>();
            if (sprite == null) continue;

            var separator = sprite.name.IndexOf("__", StringComparison.Ordinal);
            if (separator <= 0) continue;

            sprite.hideFlags |= HideFlags.DontUnloadUnusedAsset;
            sprite.texture.hideFlags |= HideFlags.DontUnloadUnusedAsset;

            var texture = sprite.name[..separator];
            if (!_regions.TryGetValue(texture, out var list)) _regions[texture] = list = [];
            list.Add(sprite);
        }

        return _regions;
    }
}