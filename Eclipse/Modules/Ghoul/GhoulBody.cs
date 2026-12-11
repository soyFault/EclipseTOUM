using Eclipse.Modifiers.Game.Universal;
using Il2CppInterop.Runtime.Attributes;
using MiraAPI.Modifiers;
using Reactor.Utilities.Attributes;
using UnityEngine;

namespace Eclipse.Modules.Ghoul;

[RegisterInIl2Cpp]
public sealed class GhoulBody(IntPtr cppPtr) : MonoBehaviour(cppPtr)
{
    private static readonly SpritePartSwap Parts = new("GhoulSprites");

    private bool _wasGhoul;

    [HideFromIl2Cpp] private PlayerControl? Owner { get; set; }

    [HideFromIl2Cpp] private bool IsIcon { get; set; }

    [HideFromIl2Cpp] private SpriteRenderer? Renderer { get; set; }

    [HideFromIl2Cpp] private CosmeticsLayer? Cosmetics { get; set; }

    [HideFromIl2Cpp] private Sprite? LastVanilla { get; set; }

    public void LateUpdate()
    {
        if (Renderer == null || Cosmetics == null || (Owner == null && !IsIcon)) return;

        var looksGhoul = Owner != null
            ? GhoulAppearance.LooksGhoul(Owner)
            : GhoulAppearance.IsGhoulColor(Cosmetics.bodyMatProperties.ColorId);

        if (Owner != null) ApplyToRoleEffects(Owner, looksGhoul);

        if (!looksGhoul)
        {
            if (_wasGhoul) StopLookingGhoul();

            return;
        }

        _wasGhoul = true;

        if (Owner != null) ApplyToScanner(Owner);

        var current = Renderer.sprite;
        if (Parts.Apply(Renderer)) LastVanilla = current;

        if (Cosmetics != null)
        {
            if (IsHatVisible(Cosmetics.hat)) SetHatVisible(Cosmetics.hat, false);

            if (IsVisorVisible(Cosmetics.visor)) SetVisorVisible(Cosmetics.visor, false);
        }
    }

    public void OnDisable()
    {
        if (_wasGhoul) StopLookingGhoul();
    }

    public void OnDestroy()
    {
        if (_wasGhoul) StopLookingGhoul();
    }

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
        if (body == null || body.BodySprite == null || body.Type != PlayerBodyTypes.Normal) return null;

        var renderer = body.BodySprite;
        var component = renderer.GetComponent<GhoulBody>();
        if (component == null) component = renderer.gameObject.AddComponent<GhoulBody>();

        component.Owner = owner;
        component.IsIcon = isIcon;
        component.Renderer = renderer;
        component.Cosmetics = cosmetics;
        return component;
    }

    [HideFromIl2Cpp]
    private static void ApplyToRoleEffects(PlayerControl owner, bool looksGhoul)
    {
        var effects = owner.currentRoleAnimations;
        if (effects == null || effects.Count == 0) return;

        var isGhoul = owner.HasModifier<GhoulModifier>();
        for (var i = 0; i < effects.Count; i++)
        {
            var effect = effects[i];
            if (effect == null || effect.Renderer == null) continue;

            var ghoul = effect.effectType == RoleEffectAnimation.EffectType.Shapeshift ? isGhoul : looksGhoul;
            if (ghoul) Parts.Apply(effect.Renderer);
        }
    }

    [HideFromIl2Cpp]
    private static void ApplyToScanner(PlayerControl owner)
    {
        var animations = owner.MyPhysics == null ? null : owner.MyPhysics.Animations;
        var scanners = animations == null ? null : animations.scannersImages;
        if (scanners == null) return;

        for (var i = 0; i < scanners.Length; i++)
        {
            var scanner = scanners[i];
            if (scanner != null && scanner.gameObject.activeInHierarchy) Parts.Apply(scanner);
        }
    }

    [HideFromIl2Cpp]
    private void StopLookingGhoul()
    {
        _wasGhoul = false;

        if (Renderer != null && LastVanilla != null && Parts.IsOwn(Renderer.sprite)) Renderer.sprite = LastVanilla;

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
        if (hat == null) return;

        if (hat.FrontLayer != null) hat.FrontLayer.gameObject.SetActive(visible);

        if (hat.BackLayer != null) hat.BackLayer.gameObject.SetActive(visible);
    }

    [HideFromIl2Cpp]
    private static void SetVisorVisible(VisorLayer? visor, bool visible)
    {
        if (visor != null && visor.Image != null) visor.Image.enabled = visible;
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