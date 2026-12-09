using Il2CppInterop.Runtime.Attributes;
using Reactor.Utilities.Attributes;
using UnityEngine;

namespace Eclipse.Modules.Ghoul;

[RegisterInIl2Cpp]
public sealed class GhoulScreenSwap(IntPtr cppPtr) : MonoBehaviour(cppPtr)
{
    private static readonly SpritePartSwap Parts = new("GhoulMinigames", "GhoulButtons");

    private static readonly SpriteSheetSwap Sprites = new(
        ("BoardingPass", "Ghoul_BoardingPass"),
        ("CardSlide", "Ghoul_CardSlide"),
        ("WashUp", "Ghoul_WashUp"),
        ("TalkingEmblems", "Ghoul_TalkingEmblems"),
        ("HauntSheet", "Ghoul_HauntSheet"),
        ("Buttons", "Ghoul_Buttons"));

    private const float RefreshInterval = 0.5f;

    [HideFromIl2Cpp] private List<SpriteRenderer> Renderers { get; } = new();

    [HideFromIl2Cpp] private Dictionary<IntPtr, Sprite> Originals { get; } = new();

    private float _nextRefresh;
    private bool _wasGhoul;

    public static GhoulScreenSwap? AttachTo(GameObject? root)
    {
        if (root == null)
        {
            return null;
        }

        var component = root.GetComponent<GhoulScreenSwap>();
        if (component == null)
        {
            component = root.AddComponent<GhoulScreenSwap>();
        }

        return component;
    }

    public void LateUpdate()
    {
        if (!GhoulAppearance.LooksGhoul(PlayerControl.LocalPlayer))
        {
            if (_wasGhoul)
            {
                RestoreAll();
            }

            return;
        }

        _wasGhoul = true;

        if (Time.unscaledTime >= _nextRefresh)
        {
            _nextRefresh = Time.unscaledTime + RefreshInterval;
            Renderers.Clear();
            foreach (var renderer in GetComponentsInChildren<SpriteRenderer>(true))
            {
                Renderers.Add(renderer);
            }
        }

        foreach (var renderer in Renderers)
        {
            if (renderer == null)
            {
                continue;
            }

            var current = renderer.sprite;
            if ((Parts.Apply(renderer) || Sprites.Apply(renderer)) && current != null)
            {
                Originals[renderer.Pointer] = current;
            }
        }
    }
    
    public void OnDisable()
    {
        if (_wasGhoul)
        {
            RestoreAll();
        }
    }

    [HideFromIl2Cpp]
    private void RestoreAll()
    {
        _wasGhoul = false;
        foreach (var renderer in Renderers)
        {
            if (renderer != null && (Parts.IsOwn(renderer.sprite) || Sprites.IsOwn(renderer.sprite)) && Originals.TryGetValue(renderer.Pointer, out var original)
                && original != null)
            {
                renderer.sprite = original;
            }
        }

        Originals.Clear();
    }
}