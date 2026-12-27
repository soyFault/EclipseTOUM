using UnityEngine;
using UnityEngine.UI;

namespace Eclipse.Modules.Tasks;

internal static class MinigameFrame
{
    private const string CloseButtonName = "CloseButton";
    private const float Border = 0.15f;
    private const int BorderOrder = 2400;
    private const int CloseButtonOrder = 3000;
    private static readonly Color BorderColor = Color.black;

    private static Sprite? _square;

    public static void Build(Transform root, Vector2 halfSize)
    {
        var frame = new GameObject("Frame") { layer = root.gameObject.layer };
        frame.transform.SetParent(root, false);
        frame.transform.localPosition = new Vector3(0f, 0f, -BorderOrder / 10000f);

        var outer = halfSize + new Vector2(Border / 2f, Border / 2f);
        var width = 2f * (halfSize.x + Border);
        AddBar(frame.transform, new Vector2(0f, outer.y), new Vector2(width, Border));
        AddBar(frame.transform, new Vector2(0f, -outer.y), new Vector2(width, Border));
        AddBar(frame.transform, new Vector2(-outer.x, 0f), new Vector2(Border, 2f * halfSize.y));
        AddBar(frame.transform, new Vector2(outer.x, 0f), new Vector2(Border, 2f * halfSize.y));

        var mask = new GameObject("Mask") { layer = root.gameObject.layer };
        mask.transform.SetParent(frame.transform, false);
        mask.transform.localScale = new Vector3(2f * halfSize.x, 2f * halfSize.y, 1f);
        mask.AddComponent<SpriteMask>().sprite = Square();
    }

    public static bool Contains(Vector2 local, Vector2 halfSize)
    {
        return Mathf.Abs(local.x) <= halfSize.x + Border && Mathf.Abs(local.y) <= halfSize.y + Border;
    }

    public static void AddCloseButton(ShipStatus ship, Transform root, Vector3 position)
    {
        var prefabs = ship.ShortTasks.Concat(ship.CommonTasks).Concat(ship.LongTasks)
            .Select(t => t.MinigamePrefab)
            .Where(m => m != null);
        foreach (var prefab in prefabs)
        {
            var vanilla = prefab.GetComponentsInChildren<PassiveButton>(true)
                .FirstOrDefault(b => b.name.Contains("close", StringComparison.OrdinalIgnoreCase));
            if (vanilla == null) continue;

            var button = UnityEngine.Object.Instantiate(vanilla, root);
            button.name = CloseButtonName;
            button.transform.localPosition = position;
            var size = vanilla.transform.lossyScale.x / prefab.transform.lossyScale.x / root.localScale.x;
            button.transform.localScale = new Vector3(size, size, 1f);
            button.OnClick = new Button.ButtonClickedEvent();
            button.ClickMask = null;
            foreach (var renderer in button.GetComponentsInChildren<SpriteRenderer>(true))
                renderer.sortingOrder += CloseButtonOrder;
            return;
        }

        Warning("MinigameFrame: no vanilla close button found, the minigame closes with Escape only");
    }

    public static Collider2D? HookCloseButton(Transform root, Action close)
    {
        var button = root.Find(CloseButtonName);
        if (!button) return null;

        button.GetComponent<PassiveButton>().OnClick.AddListener(close);
        return button.GetComponentInChildren<Collider2D>();
    }

    private static void AddBar(Transform frame, Vector2 position, Vector2 size)
    {
        var bar = new GameObject("Bar") { layer = frame.gameObject.layer };
        bar.transform.SetParent(frame, false);
        bar.transform.localPosition = position;
        bar.transform.localScale = new Vector3(size.x, size.y, 1f);
        var renderer = bar.AddComponent<SpriteRenderer>();
        renderer.sprite = Square();
        renderer.color = BorderColor;
        renderer.sortingOrder = BorderOrder;
    }

    private static Sprite Square()
    {
        if (_square) return _square!;

        var texture = Texture2D.whiteTexture;
        _square = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), new Vector2(0.5f, 0.5f),
            texture.width);
        _square.hideFlags |= HideFlags.DontUnloadUnusedAsset;
        return _square;
    }
}