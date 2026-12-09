using Il2CppInterop.Runtime.Attributes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Reactor.Utilities.Attributes;
using UnityEngine;

namespace Eclipse.Modules.Marksman;

[RegisterInIl2Cpp]
public sealed class MarksmanRevealArrow(IntPtr cppPtr) : MonoBehaviour(cppPtr)
{
    private const float CloseDistance = 1.3f;
    private const float MinDirectionDistance = 0.75f;
    private const float DirectionSmoothing = 8f;
    private static readonly Vector2 OwnDirection = Vector2.up;

    private const float MinMoveStep = 0.005f;

    private static readonly SpritePartSwap Skin = new("MarksmanReveal", "NMArrowBase");
    private static readonly Color Tint = Palette.ImpostorRed;

    private Vector2 _direction;
    private bool _hasDirection;
    private float _interval;
    private float _sinceUpdate;
    private bool _following;
    private bool _isOwn;

    private Vector2 _lastTarget;
    private bool _hasLastTarget;
    private Vector2 _moveDirection;
    private bool _hasMoveDirection;

    [HideFromIl2Cpp] private NoisemakerArrow Arrow { get; set; } = null!;

    [HideFromIl2Cpp] private Transform Pivot { get; set; } = null!;

    [HideFromIl2Cpp] private Il2CppArrayBase<SpriteRenderer> Renderers { get; set; } = null!;

    [HideFromIl2Cpp] private PlayerControl? Followed { get; set; }

    [HideFromIl2Cpp]
    public static MarksmanRevealArrow Create(PlayerControl followed, float seconds, bool isOwn, float interval)
    {
        var noisemaker = RoleManager.Instance.GetRole(AmongUs.GameOptions.RoleTypes.Noisemaker).Cast<NoisemakerRole>();

        Vector2 position = followed.transform.position;
        var arrow = Instantiate(noisemaker.deathArrowPrefab, position, Quaternion.identity).GetComponent<NoisemakerArrow>();
        arrow.gameObject.name = "EclipseMarksmanRevealArrow";
        arrow.SetDuration(seconds);
        arrow.alwaysMaxSize = isOwn;
        arrow.gameObject.SetActive(true);
        arrow.target = position;

        var reveal = arrow.gameObject.AddComponent<MarksmanRevealArrow>();
        reveal.Arrow = arrow;
        reveal.Pivot = arrow.transform.Find("Pivot");
        reveal.Renderers = arrow.GetComponentsInChildren<SpriteRenderer>(true);
        reveal._isOwn = isOwn;
        reveal.Followed = followed;
        reveal._interval = interval;
        reveal._following = true;
        reveal.ApplySkin();
        return reveal;
    }

    [HideFromIl2Cpp]
    public void Snap()
    {
        if (Followed == null || Followed.inVent)
        {
            return;
        }

        Arrow.target = Followed.transform.position;
        _sinceUpdate = 0f;
    }

    [HideFromIl2Cpp]
    public void Restart(float seconds)
    {
        Arrow.StopAllCoroutines();
        Arrow.SetDuration(seconds);
    }

    [HideFromIl2Cpp]
    public void FadeOut()
    {
        _following = false;
        Restart(1f);
    }
    
    [HideFromIl2Cpp]
    public void Remove()
    {
        Destroy(gameObject);
    }

    public void LateUpdate()
    {
        if (_following && Followed != null)
        {
            _sinceUpdate += Time.deltaTime;
            if (!Followed.inVent && (_interval <= 0f || _sinceUpdate >= _interval))
            {
                Arrow.target = Followed.transform.position;
                _sinceUpdate = 0f;
            }
        }

        TrackMovement();
        Arrow.UpdatePosition();
        PlaceOnScreen();
        
        ApplySkin();
    }

    [HideFromIl2Cpp]
    private void ApplySkin()
    {
        foreach (var renderer in Renderers)
        {
            Skin.Apply(renderer);
            if (Skin.IsOwn(renderer.sprite))
            {
                renderer.color = new Color(Tint.r, Tint.g, Tint.b, renderer.color.a);
            }
        }
    }

    [HideFromIl2Cpp]
    private void TrackMovement()
    {
        Vector2 target = Arrow.target;
        if (_hasLastTarget)
        {
            var step = target - _lastTarget;
            if (step.magnitude > MinMoveStep)
            {
                _moveDirection = step.normalized;
                _hasMoveDirection = true;
            }
        }

        _lastTarget = target;
        _hasLastTarget = true;
    }

    [HideFromIl2Cpp]
    private void PlaceOnScreen()
    {
        var cam = Camera.main;
        var target = Arrow.target;

        var viewport = cam.WorldToViewportPoint(target);
        var onScreen = viewport.x > 0f && viewport.x < 1f && viewport.y > 0f && viewport.y < 1f;
        if (!onScreen)
        {
            return;
        }

        Vector2 fromCamera = target - cam.transform.position;
        Vector2 desired;
        if (!_isOwn && fromCamera.magnitude > MinDirectionDistance)
        {
            desired = fromCamera.normalized;
        }
        else if (_hasMoveDirection)
        {
            desired = _moveDirection;
        }
        else
        {
            desired = _hasDirection ? _direction : OwnDirection;
        }

        if (!_hasDirection)
        {
            _direction = desired;
            _hasDirection = true;
        }
        else
        {
            var t = 1f - Mathf.Exp(-DirectionSmoothing * Time.deltaTime);
            var blended = Vector2.Lerp(_direction, desired, t);
            _direction = blended.sqrMagnitude > 0.0001f ? blended.normalized : desired;
        }

        var position = (Vector2)target - (_direction * CloseDistance);
        transform.position = new Vector3(position.x, position.y, transform.position.z);

        var toTarget = target - Pivot.position;
        var angle = Mathf.Atan2(toTarget.y, toTarget.x);
        if (Pivot.lossyScale.x < 0f)
        {
            angle += Mathf.PI;
        }

        Pivot.rotation = Quaternion.Euler(0f, 0f, angle * Mathf.Rad2Deg);
    }
}