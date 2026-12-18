using Il2CppInterop.Runtime.Attributes;
using Reactor.Utilities.Attributes;
using UnityEngine;

namespace Eclipse.Modules.Ghoul;

[RegisterInIl2Cpp]

public sealed class GhoulMeetingSwap(IntPtr cppPtr) : GhoulSwapBase(cppPtr)
{
    private static readonly SpritePartSwap Parts = new("GhoulTOUM");

    [HideFromIl2Cpp] private PlayerControl? Owner { get; set; }

    [HideFromIl2Cpp] private PlayerPhysics OwnerPhysics { get; set; } = null!;

    public void LateUpdate()
    {
        Tick();
    }

    public void OnDisable()
    {
        Stop();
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
    protected override bool ShouldLookGhoul()
    {
        return Owner.IsAlive() && GhoulAppearance.LooksGhoul(Owner, OwnerPhysics);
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