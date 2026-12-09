using Il2CppInterop.Runtime.Attributes;
using Reactor.Utilities.Attributes;
using UnityEngine;

namespace Eclipse.Modules.Ghoul;

[RegisterInIl2Cpp]
public sealed class GhoulBody(IntPtr cppPtr) : MonoBehaviour(cppPtr)
{
    private static readonly SpritePartSwap Parts = new("GhoulSprites");

    private static readonly SpriteSheetSwap Sprites = new(
        ("PlayerAnimations", "Ghoul_PlayerAnimations"),
        ("MeetingHud", "Ghoul_MeetingHud"),
        ("Dead", "Ghoul_Dead"),
        ("EmergencyMeeting", "Ghoul_EmergencyMeeting")
        
        );

    [HideFromIl2Cpp] private PlayerControl? Owner { get; set; }

    [HideFromIl2Cpp] private bool IsIcon { get; set; }

    [HideFromIl2Cpp] private SpriteRenderer? Renderer { get; set; }

    [HideFromIl2Cpp] private CosmeticsLayer? Cosmetics { get; set; }

    [HideFromIl2Cpp] private Sprite? LastVanilla { get; set; }

    private bool _wasGhoul;

    public static GhoulBody? AttachTo(PlayerControl? player)
    {
        return player == null ? null : Attach(player.cosmetics, player, false);
    }

    public static GhoulBody? AttachToIcon(PoolablePlayer? icon)
    {
        return icon == null ? null : Attach(icon.cosmetics, null, true);
    }
    
    [HideFromIl2Cpp]
    private static GhoulBody? Attach(CosmeticsLayer cosmetics, PlayerControl? owner, bool isIcon)
    {
        var body = cosmetics.currentBodySprite;
        if (body == null || body.BodySprite == null || body.Type != PlayerBodyTypes.Normal)
        {
            return null;
        }

        var renderer = body.BodySprite;
        var component = renderer.GetComponent<GhoulBody>();
        if (component == null)
        {
            component = renderer.gameObject.AddComponent<GhoulBody>();
        }

        component.Owner = owner;
        component.IsIcon = isIcon;
        component.Renderer = renderer;
        component.Cosmetics = cosmetics;
        return component;
    }

    public void LateUpdate()
    {
        if (Renderer == null || Cosmetics == null || (Owner == null && !IsIcon))
        {
            return;
        }

        var looksGhoul = Owner != null
            ? GhoulAppearance.LooksGhoul(Owner)
            : GhoulAppearance.IsGhoulColor(Cosmetics.bodyMatProperties.ColorId);
        if (!looksGhoul)
        {
            if (_wasGhoul)
            {
                StopLookingGhoul();
            }

            return;
        }

        _wasGhoul = true;

        var current = Renderer.sprite;
        if (Parts.Apply(Renderer) || Sprites.Apply(Renderer))
        {
            LastVanilla = current;
        }

        if (Cosmetics != null)
        {
            if (IsHatVisible(Cosmetics.hat))
            {
                SetHatVisible(Cosmetics.hat, false);
            }

            if (IsVisorVisible(Cosmetics.visor))
            {
                SetVisorVisible(Cosmetics.visor, false);
            }
        }
    }

    public void OnDisable()
    {
        if (_wasGhoul)
        {
            StopLookingGhoul();
        }
    }

    public void OnDestroy()
    {
        if (_wasGhoul)
        {
            StopLookingGhoul();
        }
    }

    [HideFromIl2Cpp]
    private void StopLookingGhoul()
    {
        _wasGhoul = false;

        if (Renderer != null && LastVanilla != null && (Parts.IsOwn(Renderer.sprite) || Sprites.IsOwn(Renderer.sprite)))
        {
            Renderer.sprite = LastVanilla;
        }

        if (Cosmetics != null)
        {
            var visible = Cosmetics.Visible;
            SetHatVisible(Cosmetics.hat, visible);
            SetVisorVisible(Cosmetics.visor, visible);
        }
    }

    [HideFromIl2Cpp]
    private static void SetHatVisible(HatParent? hat, bool visible)
    {
        if (hat == null)
        {
            return;
        }

        if (hat.FrontLayer != null)
        {
            hat.FrontLayer.gameObject.SetActive(visible);
        }

        if (hat.BackLayer != null)
        {
            hat.BackLayer.gameObject.SetActive(visible);
        }
    }

    [HideFromIl2Cpp]
    private static void SetVisorVisible(VisorLayer? visor, bool visible)
    {
        if (visor != null && visor.Image != null)
        {
            visor.Image.enabled = visible;
        }
    }

    [HideFromIl2Cpp]
    private static bool IsHatVisible(HatParent? hat)
    {
        return hat != null
               && ((hat.FrontLayer != null && hat.FrontLayer.gameObject.activeSelf)
                   || (hat.BackLayer != null && hat.BackLayer.gameObject.activeSelf));
    }

    [HideFromIl2Cpp]
    private static bool IsVisorVisible(VisorLayer? visor)
    {
        return visor != null && visor.Image != null && visor.Image.enabled;
    }
}