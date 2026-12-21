using UnityEngine;

namespace Eclipse.Modules.Maps;

public static class SkeldKitchenVents
{
    private const string UpperEngineVentName = "LEngineVent";
    private const string CafeteriaGroundObject = "Cafeteria/Ground";
    private const string KitchenVentName = "KitchenVent";
    private const string PantryVentName = "PantryVent";
    private const string CafeteriaVentName = "CafeteriaKitchenVent";

    private static readonly Vector2 KitchenVentPosition = new(-13.80f, 3.09f);
    private static readonly Vector2 PantryVentPosition = new(-7.15f, 3.09f);
    private static readonly Vector2 CafeteriaVentPosition = new(-5.65f, 2.90f);

    private static Vent? _upperEngineVent;
    private static Vent? _kitchenVent;

    public static void Build(ShipStatus ship, Transform kitchen)
    {
        _upperEngineVent = null;
        _kitchenVent = null;

        Vent? upperEngine = null;
        var nextId = 0;
        foreach (var vent in ship.GetComponentsInChildren<Vent>(true))
        {
            if (vent.name == UpperEngineVentName) upperEngine = vent;
            nextId = Mathf.Max(nextId, vent.Id + 1);
        }

        if (upperEngine == null)
        {
            Warning($"SkeldKitchenVents: missing {UpperEngineVentName}");
            return;
        }

        var cafeteria = ship.transform.Find(CafeteriaGroundObject);
        if (cafeteria == null)
        {
            Warning($"SkeldKitchenVents: missing {CafeteriaGroundObject}");
            return;
        }

        var kitchenVent = CloneVent(upperEngine, kitchen, KitchenVentName, nextId, KitchenVentPosition);
        var pantryVent = CloneVent(upperEngine, kitchen, PantryVentName, nextId + 1, PantryVentPosition);
        var cafeteriaVent = CloneVent(upperEngine, cafeteria, CafeteriaVentName, nextId + 2, CafeteriaVentPosition);

        kitchenVent.Left = upperEngine;
        upperEngine.Right = kitchenVent;

        pantryVent.Right = cafeteriaVent;
        cafeteriaVent.Left = pantryVent;

        _upperEngineVent = upperEngine;
        _kitchenVent = kitchenVent;
    }

    public static void KeepLinks()
    {
        if (!_upperEngineVent.IsAlive() || !_kitchenVent.IsAlive()) return;
        if (_upperEngineVent.Right != _kitchenVent) _upperEngineVent.Right = _kitchenVent;
    }

    private static Vent CloneVent(Vent original, Transform parent, string name, int id, Vector2 position)
    {
        var vent = UnityEngine.Object.Instantiate(original, parent);
        vent.name = name;
        vent.Id = id;
        vent.Left = null;
        vent.Right = null;
        vent.Center = null;

        vent.transform.position = new Vector3(position.x, position.y, original.transform.position.z);
        return vent;
    }
}