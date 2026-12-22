using UnityEngine;

namespace Eclipse.Modules.Maps;

public static class SkeldKitchenDoors
{
    private static readonly Vector2 DoorPosition = new(-11.41f, 2.12f);
    private const float DoorBottomY = 1.58f;

    public static void Build(ShipStatus ship, Transform kitchen, OpenableDoor template)
    {
        var door = UnityEngine.Object.Instantiate(template, kitchen);
        door.Room = SystemTypes.Kitchen;
        door.Id = ship.AllDoors.Max(d => d.Id) + 1;

        door.transform.position = new Vector3(DoorPosition.x, DoorPosition.y, (DoorBottomY + SkeldKitchen.PlayerFootOffset) / 1000f);

        ship.AllDoors = ship.AllDoors.Append(door).ToArray();
    }
}