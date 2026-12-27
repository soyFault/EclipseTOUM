using Il2CppInterop.Runtime.Attributes;
using Reactor.Utilities.Attributes;
using UnityEngine;

namespace Eclipse.Modules.Ghoul;

[RegisterInIl2Cpp]

public sealed class GhoulTouAnimSwap(IntPtr cppPtr) : GhoulSwapBase(cppPtr)
{
    private static readonly SpritePartSwap Parts = new("GhoulTOUM");

    public void LateUpdate()
    {
        Tick();
    }

    public void OnDisable()
    {
        Stop();
    }

    public static void AttachTo(GameObject root)
    {
        if (root.GetComponent<GhoulTouAnimSwap>() == null) root.AddComponent<GhoulTouAnimSwap>();
    }

    [HideFromIl2Cpp]
    protected override bool ShouldLookGhoul()
    {
        return true;
    }

    [HideFromIl2Cpp]
    protected override bool ApplyGhoul(SpriteRenderer renderer)
    {
        return Parts.Apply(renderer);
    }

    [HideFromIl2Cpp]
    protected override bool IsOwn(Sprite? sprite)
    {
        return Parts.IsOwn(sprite);
    }
}