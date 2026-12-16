using Il2CppInterop.Runtime.Attributes;
using Reactor.Utilities.Attributes;
using UnityEngine;

namespace Eclipse.Modules.Ghoul;
/*
 * Yeah, for some reason Innersloth decided the victim silhouette sprite lives in the impostor side so this is needed to change the sprites when killing a ghoul/undead.
 */
[RegisterInIl2Cpp]
public sealed class GhoulKillRay(IntPtr cppPtr) : MonoBehaviour(cppPtr)
{
    private const string RaySpritePrefix = "killRHM_impskin";

    private static readonly SpritePartSwap Parts = new("GhoulSprites");

    private static readonly Dictionary<IntPtr, bool> RaySprites = new();

    [HideFromIl2Cpp] private CosmeticsLayer VictimCosmetics { get; set; } = null!;

    [HideFromIl2Cpp] private PlayerBodySprite? VictimBody { get; set; }

    [HideFromIl2Cpp] private SpriteRenderer[]? Renderers { get; set; }

    public void LateUpdate()
    {
        if (!VictimLooksGhoul()) return;

        Renderers ??= GetComponentsInChildren<SpriteRenderer>(true).ToArray();
        foreach (var renderer in Renderers)
        {
            var sprite = renderer.sprite;
            if (sprite is not null && IsRaySprite(sprite)) Parts.Apply(renderer);
        }
    }

    public static void AttachTo(OverlayKillAnimation overlay)
    {
        if (overlay.KillType != KillAnimType.RHM) return;

        var component = overlay.GetComponent<GhoulKillRay>();
        if (component == null) component = overlay.gameObject.AddComponent<GhoulKillRay>();

        component.VictimCosmetics = overlay.victimParts.cosmetics;
        component.Renderers = null;
    }

    [HideFromIl2Cpp]
    private bool VictimLooksGhoul()
    {
        if (!GhoulAppearance.IsGhoulColor(VictimCosmetics.bodyMatProperties.ColorId)) return false;

        VictimBody = VictimCosmetics.currentBodySprite;
        return VictimBody != null && VictimBody.Type == PlayerBodyTypes.Normal;
    }

    [HideFromIl2Cpp]
    private static bool IsRaySprite(Sprite sprite)
    {
        var pointer = sprite.Pointer;
        if (!RaySprites.TryGetValue(pointer, out var isRay))
        {
            isRay = sprite.name.StartsWith(RaySpritePrefix, StringComparison.Ordinal);
            RaySprites[pointer] = isRay;
        }

        return isRay;
    }
}