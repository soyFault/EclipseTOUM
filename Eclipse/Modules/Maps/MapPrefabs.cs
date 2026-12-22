using System.Collections;
using Reactor.Utilities;
using UnityEngine;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace Eclipse.Modules.Maps;

public static class MapPrefabs
{
    private static bool _loading;

    public static ShipStatus? MiraHq { get; private set; }

    public static void LoadMiraHq()
    {
        if (_loading || MiraHq != null) return;

        _loading = true;
        Coroutines.Start(CoLoadMiraHq());
    }

    private static IEnumerator CoLoadMiraHq()
    {
        while (!AmongUsClient.Instance) yield return null;

        var reference = AmongUsClient.Instance.ShipPrefabs[(int)MapNames.MiraHQ];
        var handle = reference.OperationHandle.IsValid()
            ? reference.OperationHandle.Convert<GameObject>()
            : reference.LoadAsset<GameObject>();

        while (!handle.IsDone) yield return null;
        _loading = false;

        if (handle.Status == AsyncOperationStatus.Succeeded)
        {
            MiraHq = handle.Result.GetComponent<ShipStatus>();
            Info("MapPrefabs: Mira HQ loaded");
        }
        else
        {
            Warning("MapPrefabs: Mira HQ failed to load");
        }
    }
}