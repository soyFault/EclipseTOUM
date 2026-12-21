/* This won't be in the final release
using System.Diagnostics.CodeAnalysis;
using Eclipse.Options;
using HarmonyLib;
using MiraAPI.LocalSettings;

namespace Eclipse.Modules;

[HarmonyPatch]
public static class SmoothGc
{
    private const long Threshold = 8L * 1024 * 1024;
    private static int _lastCollections;
    private static long _lastAllocated;
    private static BepInEx.Configuration.ConfigEntry<bool>? _enabled;

    [HarmonyPatch(typeof(HudManager), nameof(HudManager.Update))]
    [HarmonyPostfix]
    [SuppressMessage("Major Code Smell", "S1215", Justification = "Calling GC.Collect early to remove high cache processors stuttering (tested on 5700x3d)")]
    public static void HudManagerUpdatePostfix()
    {
        _enabled ??= LocalSettingsTabSingleton<EclipseLocalSettings>.Instance.SmoothGc;
        if (!_enabled.Value) return;
        var collections = GC.CollectionCount(0);
        var allocated = GC.GetTotalAllocatedBytes();

        if (collections != _lastCollections)
        {
            _lastCollections = collections;
            _lastAllocated = allocated;
            return;
        }

        if (allocated - _lastAllocated < Threshold) return;

        GC.Collect(0, GCCollectionMode.Forced, true);
        _lastCollections = GC.CollectionCount(0);
        _lastAllocated = GC.GetTotalAllocatedBytes();
    }
} 

*/