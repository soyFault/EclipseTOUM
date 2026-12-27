using TownOfUs.Patches.PrefabChanging;
using UnityEngine;

namespace Eclipse.Modules.Maps;

public static class SkeldKitchenTasks
{
    private const string FootObject = "Pie";

    private sealed record ConsoleSpec(string SourcePath, string Piece, bool OriginalArt = false);

    private sealed record TaskSpec(Func<ShipStatus?> Source, string TaskName, ConsoleSpec[] Consoles);

    private static readonly TaskSpec[] Tasks =
    {
        new(() => PrefabLoader.Airship, "BurgerTask", new[]
        {
            new ConsoleSpec("Kitchen/task_burgah", "Plate", true)
        }),
        new(() => PrefabLoader.Airship, "KitchenGarbage", new[]
        {
            new ConsoleSpec("Kitchen/task_garbage3", "TrashCan", true)
        }),
        new(() => PrefabLoader.Fungle, "CollectVegetablesTask", new[]
        {
            new ConsoleSpec("Rooms/Greenhouse/TaskConsoles/CollectVegetables (1)/CollectVegetablesConsole", "FreezerShelves"),
            new ConsoleSpec("Rooms/Kitchen/TaskConsoles/CollectVegetables (2)/CollectVegetablesConsole", "CuttingBoard")
        }),
        new(() => MapPrefabs.MiraHq, "BuyBeverage", new[]
        {
            new ConsoleSpec("Cafe/VendingMachineConsole", "VendingMachine", true)
        })
    };

    public static void Build(ShipStatus ship, Transform kitchen, Transform objects)
    {
        foreach (var spec in Tasks)
        {
            var source = spec.Source();
            if (source == null)
            {
                Warning($"SkeldKitchenTasks: source map not loaded, {spec.TaskName} skipped");
                continue;
            }

            var shortTask = source.ShortTasks.FirstOrDefault(t => t.name == spec.TaskName);
            var task = shortTask ?? source.LongTasks.FirstOrDefault(t => t.name == spec.TaskName);
            var consoles = spec.Consoles.Select(c => source.transform.Find(c.SourcePath)).ToArray();
            var pieces = spec.Consoles.Select(c => objects.Find(c.Piece)).ToArray();
            if (task == null || consoles.Any(c => c == null) || pieces.Any(p => p == null))
            {
                Warning($"SkeldKitchenTasks: {spec.TaskName} not found, skipped");
                continue;
            }

            for (var i = 0; i < consoles.Length; i++)
                AddConsole(consoles[i].GetComponent<Console>(), spec.Consoles[i].OriginalArt, pieces[i]);

            var copy = UnityEngine.Object.Instantiate(task, kitchen);
            copy.StartAt = SystemTypes.Kitchen;
            if (shortTask != null) ship.ShortTasks = ship.ShortTasks.Append(copy).ToArray();
            else ship.LongTasks = ship.LongTasks.Append(copy).ToArray();
        }
    }

    internal static Console AddConsole(Console original, bool originalArt, Transform piece)
    {
        piece.gameObject.SetActive(true);

        var console = UnityEngine.Object.Instantiate(original, piece);
        console.Room = SystemTypes.Kitchen;
        console.checkWalls = false;
        foreach (var collider in console.GetComponents<Collider2D>()) collider.isTrigger = true;

        var art = console.GetComponent<SpriteRenderer>();
        var image = piece.GetComponent<SpriteRenderer>();
        if (originalArt)
        {
            UseOriginalArt(console.transform, art, image);
            return console;
        }

        var foot = piece.Find(FootObject).position;
        console.transform.position = new Vector3(foot.x, foot.y, piece.position.z);

        image.sharedMaterial = art.sharedMaterial;
        art.enabled = false;
        console.Image = image;
        FitColliders(console, image.bounds);
        return console;
    }

    private static void UseOriginalArt(Transform console, SpriteRenderer art, SpriteRenderer image)
    {
        var target = image.bounds;
        console.localScale *= target.size.x / art.bounds.size.x;

        var offset = target.center - art.bounds.center;
        console.position += new Vector3(offset.x, offset.y, image.transform.position.z - console.position.z);
        image.enabled = false;
    }

    private static void FitColliders(Console console, Bounds bounds)
    {
        var transform = console.transform;
        var scale = transform.lossyScale;
        var size = new Vector2(bounds.size.x / scale.x, bounds.size.y / scale.y);
        var center = (Vector2)transform.InverseTransformPoint(bounds.center);
        var half = size / 2f;

        foreach (var collider in console.GetComponents<Collider2D>())
        {
            var box = collider.TryCast<BoxCollider2D>();
            if (box != null)
            {
                box.offset = center;
                box.size = size;
            }

            var circle = collider.TryCast<CircleCollider2D>();
            if (circle != null)
            {
                circle.offset = center;
                circle.radius = Mathf.Max(half.x, half.y);
            }

            var polygon = collider.TryCast<PolygonCollider2D>();
            if (polygon != null)
            {
                polygon.offset = Vector2.zero;
                polygon.pathCount = 1;
                polygon.points = new[]
                {
                    center + new Vector2(-half.x, -half.y),
                    center + new Vector2(half.x, -half.y),
                    center + new Vector2(half.x, half.y),
                    center + new Vector2(-half.x, half.y)
                };
            }
        }
    }
}