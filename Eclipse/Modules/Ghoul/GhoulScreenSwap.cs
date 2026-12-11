using Il2CppInterop.Runtime.Attributes;
using Reactor.Utilities.Attributes;
using UnityEngine;

namespace Eclipse.Modules.Ghoul;

[RegisterInIl2Cpp]
public sealed class GhoulScreenSwap(IntPtr cppPtr) : MonoBehaviour(cppPtr)
{
    private const float RefreshInterval = 0.5f;
    private const string CooldownUvsProperty = "_NormalizedUvs";
    private static readonly SpritePartSwap Parts = new("GhoulMinigames", "GhoulButtons");
    
    private static readonly SpritePartSwap BodyParts = new("GhoulSprites");

    private float _nextRefresh;
    private bool _wasGhoul;

    [HideFromIl2Cpp] private List<SpriteRenderer> Renderers { get; } = new();

    [HideFromIl2Cpp] private Dictionary<IntPtr, Sprite> Originals { get; } = new();
    [HideFromIl2Cpp] private bool IncludeBody { get; set; }

    public void LateUpdate()
    {
        if (!GhoulAppearance.LooksGhoul(PlayerControl.LocalPlayer))
        {
            if (_wasGhoul) RestoreAll();

            return;
        }

        _wasGhoul = true;

        if (Time.unscaledTime >= _nextRefresh)
        {
            _nextRefresh = Time.unscaledTime + RefreshInterval;
            Renderers.Clear();
            foreach (var renderer in GetComponentsInChildren<SpriteRenderer>(true)) Renderers.Add(renderer);
        }

        foreach (var renderer in Renderers)
        {
            if (renderer == null) continue;

            var current = renderer.sprite;
            if (!Parts.Apply(renderer) && !(IncludeBody && BodyParts.Apply(renderer))) continue;

            if (current != null) Originals[renderer.Pointer] = current;

            RefreshCooldownUvs(renderer);
        }
    }

    public void OnDisable()
    {
        if (_wasGhoul) RestoreAll();
    }

    public static GhoulScreenSwap? AttachTo(GameObject? root, bool includeBody = false)
    {
        if (root == null) return null;

        var component = root.GetComponent<GhoulScreenSwap>();
        if (component == null) component = root.AddComponent<GhoulScreenSwap>();
        
        component.IncludeBody |= includeBody;
        return component;
    }

    [HideFromIl2Cpp]
    private void RestoreAll()
    {
        _wasGhoul = false;
        foreach (var renderer in Renderers)
            if (renderer != null && (Parts.IsOwn(renderer.sprite) || BodyParts.IsOwn(renderer.sprite)) &&
                Originals.TryGetValue(renderer.Pointer, out var original)
                && original != null)
            {
                renderer.sprite = original;
                RefreshCooldownUvs(renderer);
            }

        Originals.Clear();
    }

    [HideFromIl2Cpp]
    private static void RefreshCooldownUvs(SpriteRenderer renderer)
    {
        var material = renderer.sharedMaterial;
        if (material != null && material.HasProperty(CooldownUvsProperty)) renderer.SetCooldownNormalizedUvs();
    }
}