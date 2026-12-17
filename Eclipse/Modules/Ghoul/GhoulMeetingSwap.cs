using Il2CppInterop.Runtime.Attributes;
using Reactor.Utilities.Attributes;
using UnityEngine;

namespace Eclipse.Modules.Ghoul;

[RegisterInIl2Cpp]
public sealed class GhoulMeetingSwap(IntPtr cppPtr) : MonoBehaviour(cppPtr)
{
    private static readonly SpritePartSwap Parts = new("GhoulTOUM");

    private int _hierarchyCount = -1;
    private bool _wasGhoul;
    private List<SpriteRenderer> _renderers = new();
    private List<SpriteRenderer> _next = new();

    [HideFromIl2Cpp] private Il2CppSystem.Collections.Generic.List<SpriteRenderer> Found { get; } = new();

    [HideFromIl2Cpp] private PlayerControl? Owner { get; set; }

    [HideFromIl2Cpp] private PlayerPhysics OwnerPhysics { get; set; } = null!;

    [HideFromIl2Cpp] private Dictionary<IntPtr, Sprite> Originals { get; } = new();

    public void LateUpdate()
    {
        if (Owner is null || Owner.m_CachedPtr == IntPtr.Zero || !GhoulAppearance.LooksGhoul(Owner, OwnerPhysics))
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
        {
            if (renderer.m_CachedPtr == IntPtr.Zero) continue;

            var current = renderer.sprite;
            if (Parts.Apply(renderer) && current is not null) Originals[renderer.Pointer] = current;
        }
    }

    public void OnDisable()
    {
        if (_wasGhoul) RestoreAll();
    }

    public static GhoulMeetingSwap AttachTo(PlayerVoteArea area)
    {
        var component = area.GetComponent<GhoulMeetingSwap>();
        if (component == null) component = area.gameObject.AddComponent<GhoulMeetingSwap>();

        var data = GameData.Instance.GetPlayerById(area.PlayerId);
        var owner = data == null ? null : data.Object;
        component.Owner = owner;
        if (owner != null) component.OwnerPhysics = owner.MyPhysics;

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
    private void RestoreAll()
    {
        _wasGhoul = false;
        foreach (var renderer in _renderers)
            if (renderer != null && Parts.IsOwn(renderer.sprite) &&
                Originals.TryGetValue(renderer.Pointer, out var original))
                renderer.sprite = original;

        Originals.Clear();
    }
}