using Il2CppInterop.Runtime.Attributes;
using Reactor.Utilities.Attributes;
using UnityEngine;

namespace Eclipse.Modules.Ghoul;

[RegisterInIl2Cpp]

public sealed class GhoulScreenSwap(IntPtr cppPtr) : GhoulSwapBase(cppPtr)
{
    private const string CooldownUvsProperty = "_NormalizedUvs";

    private static readonly SpritePartSwap Parts = new("GhoulMinigames", "GhoulButtons", "GhoulMeetingButtons");

    private static readonly SpritePartSwap BodyParts = new("GhoulSprites");

    [HideFromIl2Cpp] private Dictionary<IntPtr, bool> CooldownUvs { get; } = new();

    [HideFromIl2Cpp] private bool IncludeBody { get; set; }

    public void LateUpdate()
    {
        Tick();
    }

    public void OnDisable()
    {
        Stop();
    }

    public static GhoulScreenSwap AttachTo(GameObject root, bool includeBody = false)
    {
        var component = root.GetComponent<GhoulScreenSwap>();
        if (component == null) component = root.AddComponent<GhoulScreenSwap>();

        component.IncludeBody |= includeBody;
        return component;
    }

    [HideFromIl2Cpp]
    protected override bool ShouldLookGhoul()
    {
        return GhoulAppearance.LocalLooksGhoul();
    }

    [HideFromIl2Cpp]
    protected override bool ApplyGhoul(SpriteRenderer renderer)
    {
        return Parts.Apply(renderer) || (IncludeBody && BodyParts.Apply(renderer));
    }

    [HideFromIl2Cpp]
    protected override bool IsOwn(Sprite? sprite)
    {
        return Parts.IsOwn(sprite) || BodyParts.IsOwn(sprite);
    }

    [HideFromIl2Cpp]
    protected override void OnSpriteChanged(SpriteRenderer renderer)
    {
        RefreshCooldownUvs(renderer, renderer.Pointer);
    }

    [HideFromIl2Cpp]
    private void RefreshCooldownUvs(SpriteRenderer renderer, IntPtr pointer)
    {
        if (!CooldownUvs.TryGetValue(pointer, out var hasUvs))
        {
            var material = renderer.sharedMaterial;
            hasUvs = material != null && material.HasProperty(CooldownUvsProperty);
            CooldownUvs[pointer] = hasUvs;
        }

        if (hasUvs) renderer.SetCooldownNormalizedUvs();
    }
}