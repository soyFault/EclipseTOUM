using UnityEngine;

namespace Eclipse.Modules.Tasks;

internal sealed class MinigameHand
{
    private readonly Transform _hand;
    private readonly SpriteRenderer _renderer;
    private readonly Vector2 _frameHalfSize;
    private readonly Collider2D? _closeArea;
    private bool _closed;
    private bool _shown = true;

    public MinigameHand(Transform hand, Vector2 frameHalfSize, Collider2D? closeArea)
    {
        _hand = hand;
        _renderer = hand.GetComponent<SpriteRenderer>();
        _renderer.material = HatManager.Instance.PlayerMaterial;
        PlayerMaterial.SetColors(PlayerControl.LocalPlayer.Data.DefaultOutfit.ColorId, _renderer);
        _frameHalfSize = frameHalfSize;
        _closeArea = closeArea;
        Hide();
    }
    public static bool Pressed => Input.GetMouseButton(0) || Input.touchCount > 0;
    public static Vector2 PointerWorld()
    {
        var screen = Input.touchCount > 0 ? (Vector3)Input.GetTouch(0).position : Input.mousePosition;
        return Camera.main.ScreenToWorldPoint(screen);
    }

    public void Update(Vector2 world, Vector2 local, bool pressed)
    {
        if (pressed != _closed)
        {
            _closed = pressed;
            MinigameArt.SetFrame(_hand, pressed ? "Closed" : "Open");
        }

        _hand.position = new Vector3(world.x, world.y, _hand.position.z);
        Show(MinigameFrame.Contains(local, _frameHalfSize) && (_closeArea == null || !_closeArea.OverlapPoint(world)));
    }

    public void Hide()
    {
        Show(false);
    }

    private void Show(bool show)
    {
        if (show == _shown) return;

        _shown = show;
        _renderer.enabled = show;
        Cursor.visible = !show;
    }
}