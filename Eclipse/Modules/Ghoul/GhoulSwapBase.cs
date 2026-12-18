using Il2CppInterop.Runtime.Attributes;
using UnityEngine;

namespace Eclipse.Modules.Ghoul;

public abstract class GhoulSwapBase(IntPtr cppPtr) : MonoBehaviour(cppPtr)
{
    private int _hierarchyCount = -1;
    private bool _wasGhoul;
    private readonly List<SpriteRenderer> _renderers = new();

    [HideFromIl2Cpp] private Il2CppSystem.Collections.Generic.List<SpriteRenderer> Found { get; } = new();

    [HideFromIl2Cpp] private Dictionary<IntPtr, Sprite> Originals { get; } = new();

    [HideFromIl2Cpp]
    protected abstract bool ShouldLookGhoul();

    [HideFromIl2Cpp]
    protected abstract bool ApplyGhoul(SpriteRenderer renderer);

    [HideFromIl2Cpp]
    protected abstract bool IsOwn(Sprite? sprite);

    [HideFromIl2Cpp]
    protected virtual void OnSpriteChanged(SpriteRenderer renderer)
    {
    }

    [HideFromIl2Cpp]
    protected void Tick()
    {
        if (!ShouldLookGhoul())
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
            if (!renderer.IsAlive()) continue;

            var current = renderer.sprite;
            if (!ApplyGhoul(renderer)) continue;

            if (current.IsAlive()) Originals[renderer.Pointer] = current;

            OnSpriteChanged(renderer);
        }
    }

    [HideFromIl2Cpp]
    protected void Stop()
    {
        if (_wasGhoul) RestoreAll();
    }

    [HideFromIl2Cpp]
    private void Refresh()
    {
        GetComponentsInChildren(true, Found);
        _renderers.Clear();
        var count = Found.Count;
        for (var i = 0; i < count; i++) _renderers.Add(Found[i]);
    }

    [HideFromIl2Cpp]
    private void RestoreAll()
    {
        _wasGhoul = false;
        foreach (var renderer in _renderers)
            if (renderer != null && IsOwn(renderer.sprite) &&
                Originals.TryGetValue(renderer.Pointer, out var original))
            {
                renderer.sprite = original;
                OnSpriteChanged(renderer);
            }

        Originals.Clear();
    }
}