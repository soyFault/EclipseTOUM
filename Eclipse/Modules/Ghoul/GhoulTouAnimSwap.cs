using Il2CppInterop.Runtime.Attributes;
using Reactor.Utilities.Attributes;
using UnityEngine;

namespace Eclipse.Modules.Ghoul;

// Ghoul version of the TOU animations created on the map for one player: the Hex Bomb death and the Medusa stone.
// It is only attached when that player is a Ghoul, so it never has to check again.
[RegisterInIl2Cpp]

public sealed class GhoulTouAnimSwap(IntPtr cppPtr) : GhoulSwapBase(cppPtr)
{
    private static readonly SpritePartSwap Parts = new("GhoulTOUM");
    
    private static readonly SpritePartSwap BodyParts = new("GhoulSprites");

    [HideFromIl2Cpp] private bool IncludeBody { get; set; }

    [HideFromIl2Cpp] private CosmeticsLayer? Cosmetics { get; set; }

    public void LateUpdate()
    {
        Tick();
        if (IncludeBody) HideHatAndVisor();
    }

    public void OnDisable()
    {
        Stop();
    }

    public static void AttachTo(GameObject root, bool includeBody = false)
    {
        var component = root.GetComponent<GhoulTouAnimSwap>();
        if (component == null) component = root.AddComponent<GhoulTouAnimSwap>();

        component.IncludeBody |= includeBody;
    }

    [HideFromIl2Cpp]
    protected override bool ShouldLookGhoul()
    {
        return true;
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
    private void HideHatAndVisor()
    {
        if (Cosmetics == null) Cosmetics = GetComponentInChildren<CosmeticsLayer>(true);
        if (Cosmetics == null) return;

        Cosmetics.hat.FrontLayer.gameObject.SetActive(false);
        Cosmetics.hat.BackLayer.gameObject.SetActive(false);
        Cosmetics.visor.Image.enabled = false;
    }
}