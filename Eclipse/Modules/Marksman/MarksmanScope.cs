using Eclipse.Assets;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Eclipse.Modules.Marksman;

public sealed class MarksmanScope
{
    private const float MarkWorldHeight = 0.75f;
    private const float ClickRadius = 0.5f;
    private const float TouchRadiusFactor = 1.5f;
    private const int MarkSortingOrder = 1000;
    private readonly Dictionary<byte, SpriteRenderer> _marks = [];
    private readonly List<PlayerControl> _visible = [];
    private readonly float _zoom;
    private readonly Func<PlayerControl, bool> _canShoot;
    private GameObject? _root;

    public MarksmanScope(float zoom, Func<PlayerControl, bool> canShoot)
    {
        _zoom = zoom;
        _canShoot = canShoot;
        _root = new GameObject("EclipseMarksmanScope");
    }
    
    public PlayerControl? Frame()
    {
        if (_root == null)
        {
            return null;
        }

        _visible.Clear();
        foreach (var player in PlayerControl.AllPlayerControls)
        {
            if (player == null)
            {
                continue;
            }

            var show = _canShoot(player);
            var mark = show ? GetOrCreateMark(player.PlayerId) : _marks.GetValueOrDefault(player.PlayerId);
            if (mark == null)
            {
                continue;
            }

            mark.gameObject.SetActive(show);
            if (show)
            {
                var position = player.transform.position;
                mark.transform.position = new Vector3(position.x, position.y, position.z - 1f);
                _visible.Add(player);
            }
        }

        return PickFromInput();
    }
    
    public void Destroy()
    {
        if (_root != null)
        {
            Object.Destroy(_root);
        }

        _root = null;
        _marks.Clear();
        _visible.Clear();
    }
    private PlayerControl? PickFromInput()
    {
        if (Input.touchCount > 0)
        {
            for (var i = 0; i < Input.touchCount; i++)
            {
                var touch = Input.GetTouch(i);
                if (touch.phase != TouchPhase.Began)
                {
                    continue;
                }

                var hit = PickTarget(touch.position, TouchRadiusFactor);
                if (hit != null)
                {
                    return hit;
                }
            }

            return null;
        }

        return Input.GetMouseButtonDown(0) ? PickTarget(Input.mousePosition, 1f) : null;
    }

    private PlayerControl? PickTarget(Vector2 screenPosition, float radiusFactor)
    {
        var camera = Camera.main;
        if (camera == null)
        {
            return null;
        }
        
        Vector2 click = camera.ScreenToWorldPoint(screenPosition);
        var radius = ClickRadius * _zoom * radiusFactor;
        var best = radius * radius;
        PlayerControl? hit = null;
        foreach (var player in _visible)
        {
            var squared = ((Vector2)player.transform.position - click).sqrMagnitude;
            if (squared <= best)
            {
                best = squared;
                hit = player;
            }
        }

        return hit;
    }
    
    private SpriteRenderer GetOrCreateMark(byte playerId)
    {
        if (_marks.TryGetValue(playerId, out var existing) && existing != null)
        {
            return existing;
        }

        var gameObject = new GameObject($"Mark{playerId}");
        gameObject.transform.SetParent(_root!.transform, false);

        var renderer = gameObject.AddComponent<SpriteRenderer>();
        renderer.sprite = EclipseImpAssets.MarksmanMarkSprite.LoadAsset();
        renderer.sortingOrder = MarkSortingOrder;

        var height = renderer.sprite != null ? renderer.sprite.bounds.size.y : 1f;
        var scale = MarkWorldHeight * _zoom / Mathf.Max(0.01f, height);
        gameObject.transform.localScale = new Vector3(scale, scale, 1f);

        _marks[playerId] = renderer;
        return renderer;
    }
}