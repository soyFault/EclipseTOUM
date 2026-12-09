using UnityEngine;
using Object = UnityEngine.Object;

namespace Eclipse.Modules.Marksman;

public sealed class MarksmanWalls
{
    private readonly List<(Collider2D Collider, bool WasEnabled)> _hidden = [];
    private readonly Dictionary<Collider2D, PlainDoor> _doorShadows = [];
    private bool _isHidden;

    public void Hide()
    {
        if (_isHidden)
        {
            return;
        }

        _isHidden = true;

        foreach (var door in Object.FindObjectsOfType<PlainDoor>())
        {
            if (door != null && door.shadowCollider != null)
            {
                _doorShadows[door.shadowCollider] = door;
            }
        }

        foreach (var collider in Object.FindObjectsOfType<Collider2D>(true))
        {
            if (collider == null || collider.isTrigger || !IsShadowLayer(collider.gameObject.layer))
            {
                continue;
            }

            _hidden.Add((collider, collider.enabled));
            collider.enabled = false;
        }
    }
    public void KeepHidden()
    {
        if (!_isHidden)
        {
            return;
        }

        foreach (var (collider, _) in _hidden)
        {
            if (collider != null && collider.enabled)
            {
                collider.enabled = false;
            }
        }
    }
    
    public void Restore()
    {
        if (!_isHidden)
        {
            return;
        }

        foreach (var (collider, wasEnabled) in _hidden)
        {
            if (collider == null)
            {
                continue;
            }
            
            collider.enabled = _doorShadows.TryGetValue(collider, out var door) && door != null ? !door.Open : wasEnabled;
        }

        _hidden.Clear();
        _doorShadows.Clear();
        _isHidden = false;
    }

    private static bool IsShadowLayer(int layer)
    {
        return (Constants.ShadowMask & (1 << layer)) != 0;
    }
}