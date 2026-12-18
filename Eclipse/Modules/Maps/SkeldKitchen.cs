using Eclipse.Assets;
using Reactor.Utilities.Extensions;
using UnityEngine;

namespace Eclipse.Modules.Maps;

public static class SkeldKitchen
{
    private const string PrefabName = "SkeldKitchen";

    private const string RoomObject = "Sala";
    private const string AreaObject = "Sala/Area";

    private const string HallwayObject = "NorthHallway";
    private const string CafeteriaRoomObject = "Cafeteria/Room";
    private const string CafeteriaGroundObject = "Cafeteria/Ground";

    private static GameObject? _prefab;

    public static void Build(ShipStatus ship)
    {
        var prefab = LoadPrefab();
        if (prefab == null) return;

        var kitchen = UnityEngine.Object.Instantiate(prefab, ship.transform);
        kitchen.name = PrefabName;

        UseShipMaterial(ship, kitchen);
        AddRoom(ship, kitchen.transform);
        OpenHallwayWall(ship);
    }

    private static GameObject? LoadPrefab()
    {
        if (_prefab != null) return _prefab;

        _prefab = EclipseAssets.EcBundle.LoadAsset<GameObject>(PrefabName);
        if (_prefab == null)
        {
            Warning($"SkeldKitchen: missing prefab '{PrefabName}'");
            return null;
        }

        _prefab.hideFlags |= HideFlags.DontUnloadUnusedAsset;
        return _prefab;
    }

    private static void UseShipMaterial(ShipStatus ship, GameObject kitchen)
    {
        var ground = ship.transform.Find(CafeteriaGroundObject);
        var source = ground != null ? ground.GetComponent<SpriteRenderer>() : null;
        if (source == null)
        {
            Warning($"SkeldKitchen: missing {CafeteriaGroundObject}");
            return;
        }

        foreach (var renderer in kitchen.GetComponentsInChildren<SpriteRenderer>(true))
            renderer.sharedMaterial = source.sharedMaterial;
    }

    private static void AddRoom(ShipStatus ship, Transform kitchen)
    {
        var roomTransform = kitchen.Find(RoomObject);
        var area = kitchen.Find(AreaObject);
        if (roomTransform == null || area == null)
        {
            Warning($"SkeldKitchen: missing {AreaObject}");
            return;
        }

        var room = roomTransform.gameObject.AddComponent<SkeldShipRoom>();
        room.RoomId = SystemTypes.Kitchen;
        room.roomArea = area.GetComponent<Collider2D>();

        var cafeteria = ship.transform.Find(CafeteriaRoomObject);
        var cafeteriaRoom = cafeteria != null ? cafeteria.GetComponent<SkeldShipRoom>() : null;
        if (cafeteriaRoom != null) room.FootStepSounds = cafeteriaRoom.FootStepSounds;
    }

    private static void OpenHallwayWall(ShipStatus ship)
    {
        var hallway = ship.transform.Find(HallwayObject);
        if (hallway == null)
        {
            Warning($"SkeldKitchen: missing {HallwayObject}");
            return;
        }

        foreach (var edge in hallway.GetComponents<EdgeCollider2D>())
            if (edge.pointCount == 2) edge.enabled = false;
    }
}