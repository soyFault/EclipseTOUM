using Il2CppInterop.Runtime.InteropTypes.Arrays;
using UnityEngine;

namespace Eclipse.Modules.Tasks;

internal static class CustomTask
{
    private const string BaseTaskName = "StabilizeSteeringTask";

    public static T? Add<T>(ShipStatus ship, Transform parent, GameObject prefab, TaskTypes type, string nameKey,
        SystemTypes room) where T : Minigame
    {
        var baseTask = ship.ShortTasks.FirstOrDefault(t => t.name == BaseTaskName);
        if (baseTask == null)
        {
            Warning($"CustomTask: no {BaseTaskName} on this ship, {nameKey} skipped");
            return null;
        }

        var holder = new GameObject(prefab.name + "Template");
        holder.SetActive(false);
        holder.transform.SetParent(parent, false);
        var minigame = UnityEngine.Object.Instantiate(prefab, holder.transform).AddComponent<T>();
        minigame.TransType = TransitionType.SlideBottom;
        minigame.OpenSound = baseTask.MinigamePrefab.OpenSound;
        minigame.CloseSound = baseTask.MinigamePrefab.CloseSound;

        var task = UnityEngine.Object.Instantiate(baseTask, parent);
        task.TaskType = type;
        task.MinigamePrefab = minigame;
        task.StartAt = room;
        task.MaxStep = 1;
        task.ShowTaskStep = false;
        ship.ShortTasks = ship.ShortTasks.Append(task).ToArray();

        RegisterName(type, nameKey);
        return minigame;
    }

    private static void RegisterName(TaskTypes type, string nameKey)
    {
        var names = TranslationController.TaskTypesToStringNames;
        var index = (int)type;
        if (names.Length <= index)
        {
            var longer = new Il2CppStructArray<StringNames>(index + 1);
            for (var i = 0; i < names.Length; i++) longer[i] = names[i];
            TranslationController.TaskTypesToStringNames = names = longer;
        }

        names[index] = MiraLocaleManager.GetOrCreateLocaleString(nameKey);
    }
}