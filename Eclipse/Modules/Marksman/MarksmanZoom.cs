using System.Collections;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Eclipse.Modules.Marksman;

public sealed class MarksmanZoom
{
    private float _mainSize = -1f;
    private float _shadowCamSize = -1f;
    private Vector3 _shadowQuadScale;
    private readonly List<(AspectPosition Anchor, Camera? OriginalCam)> _anchors = [];
    private ShadowCollab? _shadow;
    private int _version;

    public bool IsZoomed => _mainSize > 0f;

    public float Progress { get; private set; }

    public void Begin()
    {
        _mainSize = Camera.main.orthographicSize;
        PinUiAnchors(HudManager.Instance);

        _shadow = Object.FindObjectOfType<ShadowCollab>();
        _shadowCamSize = _shadow.ShadowCamera.orthographicSize;
        _shadowQuadScale = _shadow.ShadowQuad.transform.localScale;

        Progress = 0f;
        _version++;
    }

    public IEnumerator CoZoomOut(float multiplier, float seconds)
    {
        return CoTween(0f, 1f, multiplier, seconds, restoreAtEnd: false);
    }

    public IEnumerator CoZoomBack(float multiplier, float seconds)
    {
        return CoTween(Progress, 0f, multiplier, seconds, restoreAtEnd: true);
    }

    public void Restore()
    {
        _version++;
        Progress = 0f;

        if (!IsZoomed)
        {
            return;
        }

        var main = Camera.main;
        if (main != null)
        {
            main.orthographicSize = _mainSize;
        }

        // If the game ends while zooming out, the scene could be destroyed already.
        if (_shadow != null)
        {
            _shadow.ShadowCamera.orthographicSize = _shadowCamSize;
            _shadow.ShadowQuad.transform.localScale = _shadowQuadScale;
        }

        _mainSize = -1f;
        _shadowCamSize = -1f;
        _shadow = null;

        UnpinUiAnchors();
    }

    private IEnumerator CoTween(float from, float to, float multiplier, float seconds, bool restoreAtEnd)
    {
        var version = _version;
        for (var t = 0f; t < seconds; t += Time.deltaTime)
        {
            if (version != _version || !IsZoomed)
            {
                yield break;
            }

            SetProgress(Mathf.Lerp(from, to, Mathf.SmoothStep(0f, 1f, t / seconds)), multiplier);
            yield return null;
        }

        if (version != _version || !IsZoomed)
        {
            yield break;
        }

        if (restoreAtEnd)
        {
            Restore();
        }
        else
        {
            SetProgress(to, multiplier);
        }
    }

    private void SetProgress(float progress, float multiplier)
    {
        var main = Camera.main;
        if (main == null)
        {
            return;
        }

        Progress = progress;

        var size = _mainSize * Mathf.Lerp(1f, multiplier, progress);
        main.orthographicSize = size;

        if (_shadow != null)
        {
            _shadow.ShadowCamera.orthographicSize = size;
            _shadow.ShadowQuad.transform.localScale = new Vector3(size * main.aspect, size, 1f) * 2f;
        }
    }
    
    private void PinUiAnchors(HudManager hud)
    {
        _anchors.Clear();
        var uiCamera = hud.UICamera;
        foreach (var anchor in hud.GetComponentsInChildren<AspectPosition>(true))
        {
            _anchors.Add((anchor, anchor.parentCam));
            anchor.parentCam = uiCamera;
            if (anchor.isActiveAndEnabled)
            {
                anchor.AdjustPosition();
            }
        }
    }

    private void UnpinUiAnchors()
    {
        foreach (var (anchor, originalCam) in _anchors)
        {
            if (anchor == null)
            {
                continue;
            }

            anchor.parentCam = originalCam;
            if (anchor.isActiveAndEnabled)
            {
                anchor.AdjustPosition();
            }
        }

        _anchors.Clear();
    }
}