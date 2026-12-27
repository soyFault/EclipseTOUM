using Eclipse.Assets;
using Eclipse.Modules.Tasks;
using Eclipse.Modules.Tasks.Coffee;
using UnityEngine;

namespace Eclipse.Modules.Maps;

public static class SkeldKitchen
{
    private const string RoomObject = "Sala";
    private const string AreaObject = "Sala/Area";
    private const string ObjectsObject = "Objetos";
    private const string FootObject = "Pie";

    private const string HallwayObject = "NorthHallway";
    private const string CafeteriaRoomObject = "Cafeteria/Room";
    private const string CafeteriaGroundObject = "Cafeteria/Ground";
    private const string CafeteriaDoorObject = "Cafeteria/LowerDoor";

    private const int NorthWallPoints = 2;
    internal const float PlayerFootOffset = 0.3636f;

    private static Transform? _kitchen;

    public static bool IsBuilt => _kitchen.IsAlive();

    public static void Build(ShipStatus ship)
    {
        var ground = ship.transform.Find(CafeteriaGroundObject);
        var cafeteria = ship.transform.Find(CafeteriaRoomObject);
        var hallway = ship.transform.Find(HallwayObject);
        var door = ship.transform.Find(CafeteriaDoorObject);
        if (ground == null || cafeteria == null || hallway == null || door == null)
        {
            Warning("SkeldKitchen: Skeld layout changed, kitchen skipped");
            return;
        }

        var kitchen = UnityEngine.Object.Instantiate(EclipseAssets.SkeldKitchen.LoadAsset(), ship.transform).transform;
        var objects = kitchen.Find(ObjectsObject);
        _kitchen = kitchen;

        UseShipMaterial(ground, kitchen);
        AddRoom(kitchen, cafeteria);
        OpenHallwayWall(hallway);
        SortObjects(objects);
        SkeldKitchenVents.Build(ship, kitchen, ground);
        SkeldKitchenTasks.Build(ship, kitchen, objects);
        SkeldKitchenDoors.Build(ship, kitchen, door.GetComponent<OpenableDoor>());
        CoffeeTask.Build(ship, kitchen, objects);
    }

    private static void UseShipMaterial(Transform ground, Transform kitchen)
    {
        var material = ground.GetComponent<SpriteRenderer>().sharedMaterial;
        foreach (var renderer in kitchen.GetComponentsInChildren<SpriteRenderer>(true))
            renderer.sharedMaterial = material;
    }

    private static void AddRoom(Transform kitchen, Transform cafeteria)
    {
        var room = kitchen.Find(RoomObject).gameObject.AddComponent<SkeldShipRoom>();
        room.RoomId = SystemTypes.Kitchen;
        room.roomArea = kitchen.Find(AreaObject).GetComponent<Collider2D>();
        room.FootStepSounds = cafeteria.GetComponent<SkeldShipRoom>().FootStepSounds;
    }

    private static void OpenHallwayWall(Transform hallway)
    {
        foreach (var edge in hallway.GetComponents<EdgeCollider2D>())
            if (edge.pointCount == NorthWallPoints) edge.enabled = false;
    }

    private static void SortObjects(Transform objects)
    {
        for (var i = 0; i < objects.childCount; i++)
        {
            var piece = objects.GetChild(i);
            var foot = piece.Find(FootObject);
            if (foot == null) continue;

            var position = piece.position;
            position.z = (foot.position.y + PlayerFootOffset) / 1000f;
            piece.position = position;
        }
    }
}