using System.Globalization;
using Eclipse.Assets;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Reactor.Utilities.Extensions;
using UnityEngine;

namespace Eclipse.Modules;

public static class UiTextureSwap
{
    private const string SheetName = "TemaAzul";

    private const int BlockSize = 4;

    private static readonly string[] BlockSheets = ["TemaAzul_ETC2", "TemaAzul_ASTC4x4"];

    private static Dictionary<string, List<Sprite>>? _regions;

    private static Dictionary<string, List<Sprite>>? _blockRegions;

    private static Il2CppStructArray<Color32>? _sheetPixels;

    private static readonly Dictionary<string, Texture2D> Composed = new();

    private static readonly Dictionary<string, Texture2D?> Whole = new();

    private static HashSet<string>? _wholeNames;
    
    private static readonly HashSet<int> Swapped = new();
    private static readonly HashSet<int> Processed = new();
    public static void ApplyTo(Texture2D texture)
    {
        if (!Processed.Add(texture.GetInstanceID())) return;

        var pieces = FindPieces(texture.name);
        if (pieces == null) return;

        if (Compose(texture, texture.name, pieces)) Swapped.Add(texture.GetInstanceID());
    }

    public static void Apply()
    {
        foreach (var asset in Resources.FindObjectsOfTypeAll(Il2CppType.Of<Texture2D>()))
        {
            var target = asset.TryCast<Texture2D>();
            if (target == null) continue;
            
            var name = target.name.Replace('|', '_');
            var pieces = FindPieces(name);
            if (pieces == null || !Processed.Add(target.GetInstanceID())) continue;

            if (Compose(target, name, pieces)) Swapped.Add(target.GetInstanceID());
        }
        _sheetPixels = null;
    }

    public static bool IsSwapped(Texture? texture)
    {
        return texture != null && Swapped.Contains(texture.GetInstanceID());
    }

    public static bool IsSwapped(SpriteRenderer renderer)
    {
        return renderer.sprite != null && IsSwapped(renderer.sprite.texture);
    }

    private static List<Sprite>? FindPieces(string name)
    {
        if (GetRegions().TryGetValue(name, out var pieces)) return pieces;

        return GetWholeNames().Contains(name) ? [] : null;
    }

    private static bool Compose(Texture2D target, string name, List<Sprite> pieces)
    {
        if (target.isReadable) return pieces.Count > 0 && Paint(target, name, pieces);

        if (CopyWhole(target, name)) return true;

        if (target.format is TextureFormat.BC7 or TextureFormat.ETC2_RGBA8 or TextureFormat.ASTC_4x4)
            return CopyBlocks(target, name, pieces);

        if (pieces.Count == 0) return false;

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
    
    private static bool CopyWhole(Texture2D target, string name)
    {
        if (!Whole.TryGetValue(name, out var sheet))
        {
            sheet = EclipseAssets.EcBundle.LoadAsset<Texture2D>($"{SheetName}_{name}");
            if (sheet != null) sheet.hideFlags |= HideFlags.DontUnloadUnusedAsset;
            Whole[name] = sheet;
        }

        if (sheet == null) return false;

        if (sheet.width != target.width || sheet.height != target.height || sheet.format != target.format ||
            sheet.mipmapCount != target.mipmapCount)
        {
            Warning($"UiTextureSwap: '{sheet.name}' is {sheet.width}x{sheet.height} {sheet.format} ({sheet.mipmapCount} mips), " +
                    $"'{target.name}' is {target.width}x{target.height} {target.format} ({target.mipmapCount} mips). Using the pieces.");
            return false;
        }

        Graphics.CopyTexture(sheet, target);
        return true;
    }

    private static bool Paint(Texture2D target, string name, List<Sprite> pieces)
    {
        var pixels = target.GetPixels32();
        CopyPieces(pixels, target, name, pieces, overwriteTransparent: true);

        target.SetPixels32(pixels);
        target.Apply(false);
        return true;
    }

    private static bool CopyBlocks(Texture2D target, string name, List<Sprite> pieces)
    {
        var sources = GetBlockRegions().TryGetValue(name, out var blockPieces)
            ? blockPieces.Where(piece => piece.texture.format == target.format).ToList()
            : [];
        if (sources.Count == 0) sources = pieces.Where(piece => piece.texture.format == target.format).ToList();

        if (sources.Count == 0)
        {
            Warning($"UiTextureSwap: '{target.name}' is {target.format} and no '{SheetName}' sheet has that format. " +
                    "Keeping the original.");
            return false;
        }

        foreach (var piece in sources)
        {
            var (x, y, rect) = Place(piece, name, target);
            if (x < 0) continue;

            if (!IsBlockAligned(x, y, rect))
            {
                Warning($"UiTextureSwap: '{piece.name}' is not aligned to {BlockSize}x{BlockSize} blocks. Skipping it.");
                continue;
            }

            Graphics.CopyTexture(piece.texture, 0, 0, (int)rect.x, (int)rect.y, (int)rect.width, (int)rect.height,
                target, 0, 0, x, y);
        }

        return true;
    }

    private static bool IsBlockAligned(int x, int y, Rect rect)
    {
        return x % BlockSize == 0 && y % BlockSize == 0 && (int)rect.x % BlockSize == 0 && (int)rect.y % BlockSize == 0 &&
               (int)rect.width % BlockSize == 0 && (int)rect.height % BlockSize == 0;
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
        var copy = ReadBack(target, target.mipmapCount > 1);
        var pixels = copy.GetPixels32();
        CopyPieces(pixels, target, name, pieces, overwriteTransparent: false);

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

    private static void CopyPieces(Il2CppStructArray<Color32> pixels, Texture2D target, string name,
        List<Sprite> pieces, bool overwriteTransparent)
    {
        var page = pieces[0].texture;
        var sheet = GetSheetPixels(page);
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
                    var pixel = sheet[from + column];
                    if (pixel.a > 8 || (overwriteTransparent && pixels[to + column].a <= 8)) pixels[to + column] = pixel;
                }
            }
        }
    }
    
    private static Il2CppStructArray<Color32> GetSheetPixels(Texture2D page)
    {
        if (_sheetPixels != null) return _sheetPixels;

        var sheet = ReadBack(page, false);
        _sheetPixels = sheet.GetPixels32();
        UnityEngine.Object.Destroy(sheet);
        return _sheetPixels;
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
        if (!LoadPieces(SheetName, _regions)) Warning($"UiTextureSwap: '{SheetName}' is not in the bundle.");
        return _regions;
    }

    private static HashSet<string> GetWholeNames()
    {
        if (_wholeNames != null) return _wholeNames;

        var prefix = $"{SheetName}_";
        _wholeNames = EclipseAssets.EcBundle.GetAllAssetNames()
            .Select(Path.GetFileNameWithoutExtension)
            .Where(file => file != null && file.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            .Select(file => file![prefix.Length..])
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
        return _wholeNames;
    }

    private static Dictionary<string, List<Sprite>> GetBlockRegions()
    {
        if (_blockRegions != null) return _blockRegions;

        _blockRegions = new Dictionary<string, List<Sprite>>();
        foreach (var sheet in BlockSheets) LoadPieces(sheet, _blockRegions);
        return _blockRegions;
    }

    private static bool LoadPieces(string sheet, Dictionary<string, List<Sprite>> regions)
    {
        var assets = EclipseAssets.EcBundle.LoadAssetWithSubAssets(sheet, Il2CppType.Of<Sprite>());
        if (assets == null || assets.Length == 0) return false;

        foreach (var asset in assets)
        {
            var sprite = asset?.TryCast<Sprite>();
            if (sprite == null) continue;

            var separator = sprite.name.IndexOf("__", StringComparison.Ordinal);
            if (separator <= 0) continue;

            sprite.hideFlags |= HideFlags.DontUnloadUnusedAsset;
            sprite.texture.hideFlags |= HideFlags.DontUnloadUnusedAsset;

            var texture = sprite.name[..separator];
            if (!regions.TryGetValue(texture, out var list)) regions[texture] = list = [];
            list.Add(sprite);
        }

        return true;
    }
}