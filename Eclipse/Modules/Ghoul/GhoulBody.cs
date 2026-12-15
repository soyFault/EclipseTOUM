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

    [HideFromIl2Cpp] private SpriteRenderer Renderer { get; set; } = null!;

    [HideFromIl2Cpp] private CosmeticsLayer Cosmetics { get; set; } = null!;

    [HideFromIl2Cpp] private Sprite? LastVanilla { get; set; }

    public void LateUpdate()
    {
        if (Owner == null && !IsIcon) return;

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

        if (IsHatVisible(Cosmetics.hat)) SetHatVisible(Cosmetics.hat, false);
        if (IsVisorVisible(Cosmetics.visor)) SetVisorVisible(Cosmetics.visor, false);
    }

    public void OnDisable()
    {
        if (_wasGhoul) StopLookingGhoul();
    }

    public static GhoulBody? AttachTo(PlayerControl player)
    {
        return Attach(player.cosmetics, player, false);
    }

    public static GhoulBody? AttachToIcon(PoolablePlayer icon)
    {
        return Attach(icon.cosmetics, null, true);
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
        if (effects.Count == 0) return;

        var isGhoul = owner.HasModifier<GhoulModifier>();
        for (var i = 0; i < effects.Count; i++)
        {
            var effect = effects[i];
            if (effect == null) continue;

            var ghoul = effect.effectType == RoleEffectAnimation.EffectType.Shapeshift ? isGhoul : looksGhoul;
            if (ghoul) Parts.Apply(effect.Renderer);
        }
    }

    [HideFromIl2Cpp]
    private static void ApplyToScanner(PlayerControl owner)
    {
        var scanners = owner.MyPhysics.Animations.scannersImages;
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

        if (LastVanilla != null && Parts.IsOwn(Renderer.sprite)) Renderer.sprite = LastVanilla;

        var visible = Cosmetics.Visible;
        SetHatVisible(Cosmetics.hat, visible);
        SetVisorVisible(Cosmetics.visor, visible);
    }

    [HideFromIl2Cpp]
    private static void SetHatVisible(HatParent hat, bool visible)
    {
        hat.FrontLayer.gameObject.SetActive(visible);
        hat.BackLayer.gameObject.SetActive(visible);
    }

    [HideFromIl2Cpp]
    private static void SetVisorVisible(VisorLayer visor, bool visible)
    {
        visor.Image.enabled = visible;
    }

    [HideFromIl2Cpp]
    private static bool IsHatVisible(HatParent hat)
    {
        return hat.FrontLayer.gameObject.activeSelf || hat.BackLayer.gameObject.activeSelf;
    }

    [HideFromIl2Cpp]
    private static bool IsVisorVisible(VisorLayer visor)
    {
        return visor.Image.enabled;
    }
}