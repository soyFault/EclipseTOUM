using Il2CppInterop.Runtime.Attributes;
using Reactor.Utilities.Attributes;
using UnityEngine;

namespace Eclipse.Modules.Ghoul;

[RegisterInIl2Cpp]
public sealed class GhoulMeetingSwap(IntPtr cppPtr) : MonoBehaviour(cppPtr)
{
    private const float RefreshInterval = 0.5f;
    private static readonly SpritePartSwap Parts = new("GhoulTOUM");

    private float _nextRefresh;
    private int _lastChildCount = -1;
    private bool _wasGhoul;

    [HideFromIl2Cpp] private PlayerVoteArea? Area { get; set; }
    [HideFromIl2Cpp] private List<SpriteRenderer> Renderers { get; } = new();
    [HideFromIl2Cpp] private Dictionary<IntPtr, Sprite> Originals { get; } = new();

    public void LateUpdate()
    {
        if (Area == null) return;

        if (!GhoulAppearance.LooksGhoul(GetOwner(Area)))
        {
            if (_wasGhoul) RestoreAll();

            return;
        }

        _wasGhoul = true;

        if (NeedsRefresh())
        {
            _nextRefresh = Time.unscaledTime + RefreshInterval;
            _lastChildCount = transform.childCount;
            Renderers.Clear();
            foreach (var renderer in GetComponentsInChildren<SpriteRenderer>(true)) Renderers.Add(renderer);
        }

        foreach (var renderer in Renderers)
        {
            if (renderer == null) continue;

            var current = renderer.sprite;
            if (Parts.Apply(renderer) && current != null) Originals[renderer.Pointer] = current;
        }
    }

    public void OnDisable()
    {
        if (_wasGhoul) RestoreAll();
    }
    
    public static GhoulMeetingSwap? AttachTo(PlayerVoteArea? area)
    {
        if (area == null) return null;

        var component = area.GetComponent<GhoulMeetingSwap>();
        if (component == null) component = area.gameObject.AddComponent<GhoulMeetingSwap>();

        component.Area = area;
        return component;
    }

    [HideFromIl2Cpp]
    private static PlayerControl? GetOwner(PlayerVoteArea area)
    {
        if (GameData.Instance == null) return null;

        var data = GameData.Instance.GetPlayerById(area.PlayerId);
        return data == null ? null : data.Object;
    }
    
    [HideFromIl2Cpp]
    private bool NeedsRefresh()
    {
        return transform.childCount != _lastChildCount || Time.unscaledTime >= _nextRefresh
               || Renderers.Exists(renderer => renderer == null);
    }

    [HideFromIl2Cpp]
    private void RestoreAll()
    {
        _wasGhoul = false;
        foreach (var renderer in Renderers)
            if (renderer != null && Parts.IsOwn(renderer.sprite) &&
                Originals.TryGetValue(renderer.Pointer, out var original) && original != null)
                renderer.sprite = original;

        Originals.Clear();
    }
}