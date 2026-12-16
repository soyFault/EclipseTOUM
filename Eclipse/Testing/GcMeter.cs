/* This is for testing only. To check if I'm imploding the garbage collector lol
using HarmonyLib;
using Reactor.Utilities.Attributes;
using TMPro;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Eclipse.Testing;

[RegisterInIl2Cpp]
public sealed class GcMeter(IntPtr cppPtr) : MonoBehaviour(cppPtr)
{
    private const float HitchFactor = 2f;
    private const float MinHitchSeconds = 1f / 30f;

    private TextMeshPro _text = null!;

    private float _elapsed;
    private int _frames;
    private float _worst;
    private int _hitches;

    private float _lastAverage = 1f / 60f;
    private int _totalHitches;

    private long _lastAllocated;
    private int _lastModsGc;
    private int _lastGameGc;

    public void Start()
    {
        _lastAllocated = GC.GetTotalAllocatedBytes(false);
        _lastModsGc = GC.CollectionCount(0);
        _lastGameGc = Il2CppSystem.GC.CollectionCount(0);
    }

    public void Update()
    {
        var delta = Time.unscaledDeltaTime;
        _elapsed += delta;
        _frames++;
        if (delta > _worst) _worst = delta;
        if (delta > _lastAverage * HitchFactor && delta > MinHitchSeconds) _hitches++;

        if (_elapsed >= 1f) Report();
    }

    private void Report()
    {
        var allocated = GC.GetTotalAllocatedBytes(false);
        var modsGc = GC.CollectionCount(0);
        var gameGc = Il2CppSystem.GC.CollectionCount(0);
        var gameMemory = Il2CppSystem.GC.GetTotalMemory(false);

        var allocatedPerSecond = (allocated - _lastAllocated) / 1024f / _elapsed;
        _totalHitches += _hitches;

        _text.text = $"Mods {allocatedPerSecond:0} KB/s | GC mods {modsGc - _lastModsGc} ({modsGc}) | " +
                     $"GC juego {gameGc - _lastGameGc} ({gameGc})\nJuego {gameMemory / 1048576f:0} MB | " +
                     $"Peor {_worst * 1000f:0} ms | Tirones {_hitches} ({_totalHitches})";

        _lastAverage = _elapsed / _frames;
        _lastAllocated = allocated;
        _lastModsGc = modsGc;
        _lastGameGc = gameGc;
        _elapsed = 0f;
        _frames = 0;
        _worst = 0f;
        _hitches = 0;
    }

    [HarmonyPatch(typeof(HudManager), nameof(HudManager.Start))]
    public static class CreatePatch
    {
        public static void Postfix(HudManager __instance)
        {
            var ping = __instance.GetComponentInChildren<PingTracker>(true);
            var copy = Object.Instantiate(ping.gameObject, ping.transform.parent);
            copy.name = "EclipseGcMeter";

            var tracker = copy.GetComponent<PingTracker>();
            var meter = copy.AddComponent<GcMeter>();
            meter._text = tracker.text;

            Object.DestroyImmediate(tracker);

            meter._text.text = "Midiendo…";
            meter._text.enableWordWrapping = false;

            var position = copy.GetComponent<AspectPosition>();
            position.Alignment = AspectPosition.EdgeAlignments.Bottom;
            position.DistanceFromEdge = new Vector3(0f, 1.1f, -50f);
            position.AdjustPosition();

            copy.SetActive(true);
        }
    }
} 
*/