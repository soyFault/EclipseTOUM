using Eclipse.Assets;
using UnityEngine;

namespace Eclipse.Modules.Maps;

public static class SkeldKitchenMap
{
    private const string NameTemplate = "RoomNames (1)/MedBay";
    private const string DoorButtonTemplate = "Medbay";
    private const string CounterTemplate = "MedBay";

    private static readonly Vector3 PiecePosition = new(-1.84f, 2.145f, -0.001f);

    private static readonly Vector2 NamePosition = new(-1.84f, 2.36f);
    private static readonly Vector2 CounterPosition = new(-2.41f, 2.85f);
    private static readonly Vector2 DoorButtonPosition = new(-1.805f, 2.01f);

    private static SpriteRenderer? _background;
    private static SpriteRenderer? _piece;

    public static void Build(MapBehaviour map)
    {
        AddPiece(map.ColorControl.GetComponent<SpriteRenderer>());
        AddName(map.transform.Find(NameTemplate));
        AddDoorButton(map.infectedOverlay);
        AddCounter(map.countOverlay);
    }

    public static void FollowColor()
    {
        if (!_piece.IsAlive() || !_background.IsAlive()) return;
        _piece.color = _background.color;
    }

    private static void AddPiece(SpriteRenderer background)
    {
        var piece = new GameObject("KitchenMap") { layer = background.gameObject.layer }.AddComponent<SpriteRenderer>();
        piece.transform.SetParent(background.transform, false);
        piece.transform.localPosition = PiecePosition;
        piece.sprite = EclipseAssets.SkeldKitchenMap.LoadAsset();
        piece.sharedMaterial = background.sharedMaterial;
        piece.sortingLayerID = background.sortingLayerID;
        piece.sortingOrder = background.sortingOrder;
        piece.color = background.color;

        _background = background;
        _piece = piece;
    }

    private static void AddName(Transform template)
    {
        var name = UnityEngine.Object.Instantiate(template, template.parent);
        name.GetComponent<RectTransform>().anchoredPosition = NamePosition;

        name.GetComponent<TextTranslatorTMP>().TargetText = StringNames.Kitchen;
    }

    private static void AddDoorButton(InfectedOverlay overlay)
    {
        var template = overlay.transform.Find(DoorButtonTemplate).GetComponent<MapRoom>();
        var room = UnityEngine.Object.Instantiate(template, overlay.transform);
        room.room = SystemTypes.Kitchen;
        room.transform.localPosition =
            new Vector3(DoorButtonPosition.x, DoorButtonPosition.y, template.transform.localPosition.z);

        overlay.rooms = overlay.rooms.Append(room).ToArray();
    }

    private static void AddCounter(MapCountOverlay overlay)
    {
        var template = overlay.transform.Find(CounterTemplate).GetComponent<CounterArea>();
        var counter = UnityEngine.Object.Instantiate(template, overlay.transform);
        counter.RoomType = SystemTypes.Kitchen;
        counter.transform.localPosition =
            new Vector3(CounterPosition.x, CounterPosition.y, template.transform.localPosition.z);

        overlay.CountAreas = overlay.CountAreas.Append(counter).ToArray();
    }
}