using Il2CppInterop.Runtime.Attributes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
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

    [HideFromIl2Cpp] private OverlayKillAnimation? Overlay { get; set; }

    [HideFromIl2Cpp] private Il2CppArrayBase<SpriteRenderer>? Renderers { get; set; }

    public void LateUpdate()
    {
        if (Overlay == null || !VictimLooksGhoul(Overlay.victimParts)) return;

        Renderers ??= GetComponentsInChildren<SpriteRenderer>(true);
        foreach (var renderer in Renderers)
        {
            if (renderer == null) continue;

            var sprite = renderer.sprite;
            if (sprite != null && sprite.name.StartsWith(RaySpritePrefix, StringComparison.Ordinal)) Parts.Apply(renderer);
        }
    }

    public static void AttachTo(OverlayKillAnimation? overlay)
    {
        if (overlay == null || overlay.KillType != KillAnimType.RHM) return;

        var component = overlay.GetComponent<GhoulKillRay>();
        if (component == null) component = overlay.gameObject.AddComponent<GhoulKillRay>();

        component.Overlay = overlay;
        component.Renderers = null;
    }

    [HideFromIl2Cpp]
    private static bool VictimLooksGhoul(PoolablePlayer? victim)
    {
        if (victim == null || victim.cosmetics == null) return false;

        var body = victim.cosmetics.currentBodySprite;
        if (body == null || body.Type != PlayerBodyTypes.Normal) return false;

        return GhoulAppearance.IsGhoulColor(victim.cosmetics.bodyMatProperties.ColorId);
    }
}