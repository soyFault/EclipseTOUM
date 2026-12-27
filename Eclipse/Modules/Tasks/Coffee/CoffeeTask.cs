using Eclipse.Assets;
using Eclipse.Modules.Maps;
using UnityEngine;

namespace Eclipse.Modules.Tasks.Coffee;

public static class CoffeeTask
{
    public const TaskTypes TaskType = (TaskTypes)230;

    private const string NameKey = "Eclipse.Task.MakeCoffee";
    private const string ConsoleTemplate = "Cafeteria/Ground/GarbageConsole";
    private const string ConsolePiece = "CoffeeSet";

    public static void Build(ShipStatus ship, Transform kitchen, Transform objects)
    {
        var console = ship.transform.Find(ConsoleTemplate);
        var piece = objects.Find(ConsolePiece);
        if (console == null || piece == null)
        {
            Warning("CoffeeTask: missing console or piece, coffee skipped");
            return;
        }

        var minigame = CustomTask.Add<CoffeeMinigame>(ship, kitchen, EclipseAssets.CoffeeMinigame.LoadAsset(),
            TaskType, NameKey, SystemTypes.Kitchen);
        if (minigame == null) return;

        MinigameFrame.Build(minigame.transform, CoffeeMinigame.FrameHalfSize);
        MinigameFrame.AddCloseButton(ship, minigame.transform, CoffeeMinigame.CloseButtonPosition);

        var coffeeConsole = SkeldKitchenTasks.AddConsole(console.GetComponent<Console>(), false, piece);
        coffeeConsole.TaskTypes = new[] { TaskType };
        coffeeConsole.ValidTasks = Array.Empty<TaskSet>();
    }
}