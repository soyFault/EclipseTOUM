using Il2CppInterop.Runtime.Attributes;
using Reactor.Utilities.Attributes;
using UnityEngine;

namespace Eclipse.Modules.Ghoul;

[RegisterInIl2Cpp]
public sealed class GhoulScreenSwap(IntPtr cppPtr) : MonoBehaviour(cppPtr)
{
    private const string CooldownUvsProperty = "_NormalizedUvs";
    private static readonly SpritePartSwap Parts = new("GhoulMinigames", "GhoulButtons");

    private static readonly SpritePartSwap BodyParts = new("GhoulSprites");

    private int _hierarchyCount = -1;
    private bool _wasGhoul;
    private List<SpriteRenderer> _renderers = new();
    private List<SpriteRenderer> _next = new();

    [HideFromIl2Cpp] private Il2CppSystem.Collections.Generic.List<SpriteRenderer> Found { get; } = new();

    [HideFromIl2Cpp] private Dictionary<IntPtr, Sprite> Originals { get; } = new();

    [HideFromIl2Cpp] private Dictionary<IntPtr, bool> CooldownUvs { get; } = new();

    [HideFromIl2Cpp] private bool IncludeBody { get; set; }

    public void LateUpdate()
    {
        if (!GhoulAppearance.LocalLooksGhoul())
        {
            if (_wasGhoul) RestoreAll();

            return;
        }

        _wasGhoul = true;

        var hierarchyCount = transform.hierarchyCount;
        if (hierarchyCount != _hierarchyCount)
        {
            _hierarchyCount = hierarchyCount;
            Refresh();
        }

        foreach (var renderer in _renderers)
            if (renderer.m_CachedPtr != IntPtr.Zero) Swap(renderer);
    }

    public void OnDisable()
    {
        if (_wasGhoul) RestoreAll();
    }

    public static GhoulScreenSwap AttachTo(GameObject root, bool includeBody = false)
    {
        var component = root.GetComponent<GhoulScreenSwap>();
        if (component == null) component = root.AddComponent<GhoulScreenSwap>();

        component.IncludeBody |= includeBody;
        return component;
    }

    [HideFromIl2Cpp]
    private void Refresh()
    {
        GetComponentsInChildren(true, Found);
        _next.Clear();
        var count = Found.Count;
        for (var i = 0; i < count; i++) _next.Add(Found[i]);

        (_renderers, _next) = (_next, _renderers);
        _next.Clear();
    }

    [HideFromIl2Cpp]
    private void Swap(SpriteRenderer renderer)
    {
        var current = renderer.sprite;
        if (!Parts.Apply(renderer) && !(IncludeBody && BodyParts.Apply(renderer))) return;

        var pointer = renderer.Pointer;
        if (current is not null) Originals[pointer] = current;

        RefreshCooldownUvs(renderer, pointer);
    }

    [HideFromIl2Cpp]
    private void RestoreAll()
    {
        _wasGhoul = false;
        foreach (var renderer in _renderers)
            if (renderer != null && (Parts.IsOwn(renderer.sprite) || BodyParts.IsOwn(renderer.sprite)) &&
                Originals.TryGetValue(renderer.Pointer, out var original))
            {
                renderer.sprite = original;
                RefreshCooldownUvs(renderer, renderer.Pointer);
            }

        Originals.Clear();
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