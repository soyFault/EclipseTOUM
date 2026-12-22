using System.Collections;
using UnityEngine;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace Eclipse.Modules.Maps;

public static class MapPrefabs
{
    public static ShipStatus? MiraHq { get; private set; }

    public static IEnumerator CoLoadMiraHq()
    {
        if (MiraHq != null) yield break;

        var handle = AmongUsClient.Instance.ShipPrefabs[(int)MapNames.MiraHQ].LoadAsset<GameObject>();
        yield return handle;

        if (handle.Status == AsyncOperationStatus.Succeeded) MiraHq = handle.Result.GetComponent<ShipStatus>();
        else Warning("MapPrefabs: Mira HQ failed to load");
    }
}