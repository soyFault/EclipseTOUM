using System.Globalization;
using Eclipse.Assets;
using HarmonyLib;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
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

    [HarmonyPatch(typeof(MainMenuManager), nameof(MainMenuManager.Start))]
    [HarmonyPostfix]
    public static void MainMenuStartPostfix()
    {
        Apply();
    }

    [HarmonyPatch(typeof(GameStartManager), nameof(GameStartManager.Start))]
    [HarmonyPostfix]
    public static void GameStartManagerStartPostfix()
    {
        Apply();
    }

    [HarmonyPatch(typeof(HudManager), nameof(HudManager.Start))]
    [HarmonyPostfix]
    public static void HudManagerStartPostfix()
    {
        Apply();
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
    }

    public static bool IsSwapped(Texture? texture)
    {
        return texture != null && texture.name.EndsWith(SwappedMark, StringComparison.Ordinal);
    }

    private static bool Compose(Texture2D target, string name, List<Sprite> pieces)
    {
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
            var where = piece.name[(name.Length + 2)..].Split('_');
            var x = int.Parse(where[0], CultureInfo.InvariantCulture);
            var y = int.Parse(where[1], CultureInfo.InvariantCulture);
            var rect = piece.textureRect;
            var pieceWidth = (int)rect.width;
            var pieceHeight = (int)rect.height;
            if (x + pieceWidth > width || y + pieceHeight > target.height)
            {
                Warning($"UiTextureSwap: '{piece.name}' does not fit in '{target.name}'.");
                continue;
            }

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

        if (Composed.Count + 1 >= _regions!.Count) _sheetPixels = null;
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
            if (sprite.texture != null) sprite.texture.hideFlags |= HideFlags.DontUnloadUnusedAsset;

            var texture = sprite.name[..separator];
            if (!_regions.TryGetValue(texture, out var list)) _regions[texture] = list = [];
            list.Add(sprite);
        }

        return _regions;
    }
}