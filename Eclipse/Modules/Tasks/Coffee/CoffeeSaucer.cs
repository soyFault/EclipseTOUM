using UnityEngine;

namespace Eclipse.Modules.Tasks.Coffee;

internal sealed class CoffeeSaucer
{
    public const float MinFill = 0.5f;

    private const float SparkleFps = 30f;

    private readonly Collider2D _zone;
    private readonly Collider2D _cupZone;
    private readonly List<Collider2D> _lid;
    private readonly Transform _sparkles;
    private readonly int _sparkleFrames;
    private float _time;

    public CoffeeSaucer(Transform root, Collider2D zone, Collider2D cupZone, List<Collider2D> lid)
    {
        _zone = zone;
        _cupZone = cupZone;
        _lid = lid;
        _sparkles = root.Find("Saucer/CupRemind");
        _sparkleFrames = MinigameArt.FrameCount(_sparkles);
    }

    public bool Update(float dt, bool cupHeld, float fill, bool lidActive)
    {
        var free = !lidActive || !_lid.Any(c => c.Distance(_zone).isOverlapped);
        var enough = fill >= MinFill;

        var sparkle = cupHeld && enough && free;
        if (sparkle != _sparkles.gameObject.activeSelf) _sparkles.gameObject.SetActive(sparkle);
        if (sparkle)
        {
            _time += dt;
            MinigameArt.SetFrame(_sparkles, (int)(_time * SparkleFps) % _sparkleFrames);
        }

        return !cupHeld && enough && free && _cupZone.Distance(_zone).isOverlapped;
    }

    public void Hide()
    {
        _sparkles.gameObject.SetActive(false);
    }
}