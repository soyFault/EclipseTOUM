using Il2CppInterop.Runtime.Attributes;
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

    [HideFromIl2Cpp] private PlayerPhysics Physics { get; set; } = null!;

    [HideFromIl2Cpp] private Il2CppSystem.Collections.Generic.List<RoleEffectAnimation> Effects { get; set; } = null!;

    [HideFromIl2Cpp] private SpriteRenderer[] Scanners { get; set; } = [];

    [HideFromIl2Cpp] private GameObject[] HatLayers { get; set; } = [];

    [HideFromIl2Cpp] private SpriteRenderer? VisorImage { get; set; }

    [HideFromIl2Cpp] private Sprite? LastVanilla { get; set; }

    public void LateUpdate()
    {
        bool looksGhoul;
        if (Owner is null)
        {
            if (!IsIcon) return;

            looksGhoul = GhoulAppearance.IsGhoulColor(Cosmetics.bodyMatProperties.ColorId);
        }
        else
        {
            looksGhoul = GhoulAppearance.LooksGhoul(Owner, Physics);
            var isGhoul = GhoulAppearance.IsGhoul(Owner.PlayerId);
            if (looksGhoul || isGhoul) ApplyToRoleEffects(looksGhoul, isGhoul);
        }

        if (!looksGhoul)
        {
            if (_wasGhoul) StopLookingGhoul();

            return;
        }

        _wasGhoul = true;

        foreach (var scanner in Scanners) Parts.Apply(scanner);

        var current = Renderer.sprite;
        if (Parts.Apply(Renderer)) LastVanilla = current;
        SetHeadwearVisible(false);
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
        component.HatLayers = GetHatLayers(cosmetics.hat);
        var visor = cosmetics.visor;
        component.VisorImage = visor == null ? null : visor.Image;

        if (owner != null)
        {
            component.Physics = owner.MyPhysics;
            component.Effects = owner.currentRoleAnimations;
            component.Scanners = owner.MyPhysics.Animations.scannersImages.ToArray();
        }

        return component;
    }

    [HideFromIl2Cpp]
    private void ApplyToRoleEffects(bool looksGhoul, bool isGhoul)
    {
        var count = Effects.Count;
        if (count == 0) return;

        for (var i = 0; i < count; i++)
        {
            var effect = Effects[i];
            if (effect == null) continue;

            var ghoul = effect.effectType == RoleEffectAnimation.EffectType.Shapeshift ? isGhoul : looksGhoul;
            if (ghoul) Parts.Apply(effect.Renderer);
        }
    }

    [HideFromIl2Cpp]
    private void StopLookingGhoul()
    {
        _wasGhoul = false;

        if (LastVanilla != null && Parts.IsOwn(Renderer.sprite)) Renderer.sprite = LastVanilla;
        SetHeadwearVisible(Cosmetics.Visible);
    }

    [HideFromIl2Cpp]
    private void SetHeadwearVisible(bool visible)
    {
        foreach (var layer in HatLayers) layer.SetActive(visible);

        if (VisorImage != null) VisorImage.enabled = visible;
    }

    [HideFromIl2Cpp]
    private static GameObject[] GetHatLayers(HatParent hat)
    {
        if (hat == null) return [];

        var layers = new List<GameObject>();
        if (hat.FrontLayer != null) layers.Add(hat.FrontLayer.gameObject);
        if (hat.BackLayer != null) layers.Add(hat.BackLayer.gameObject);

        return layers.ToArray();
    }
}