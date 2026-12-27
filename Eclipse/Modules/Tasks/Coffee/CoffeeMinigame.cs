using Il2CppInterop.Runtime.Attributes;
using Reactor.Utilities.Attributes;
using UnityEngine;

namespace Eclipse.Modules.Tasks.Coffee;

/// <summary>
///     Minijuego «Preparar café» (tarea propia de la cocina de Skeld ampliado).
/// </summary>
/// <remarks>
///     Por qué Start y no Begin: Minigame.Begin y Close están inlined en Android, así que no se
///     sobrescriben. El juego llama a Begin (que guarda la tarea en MyNormTask) y en el fotograma
///     siguiente Unity llama a nuestro Start.
/// </remarks>
[RegisterInIl2Cpp]
public sealed class CoffeeMinigame(IntPtr cppPtr) : Minigame(cppPtr)
{
    internal static readonly Vector2 FrameHalfSize = new(6.34f, 3.58f);
    internal static readonly Vector3 CloseButtonPosition = new(-6.8f, 3.57f, -0.4f);

    private const float GrabRadius = 0.4f;
    private const float CupHoldHeight = 0.35f;
    private const float CupUpright = 3f;
    private const float RefillInterval = 0.06f;
    private const float RefillSpread = 0.6f;
    private const int CompleteTextOrder = 4000;

    private static readonly string[] SolidPieces =
    [
        "Background", "Jar/ContainerFront", "Machine/MachineBack", "Saucer/Plate"
    ];

    private readonly List<MinigameBody> _beans = [];
    private readonly List<MinigameBody> _heldBeans = [];
    private readonly List<MinigameBody> _reserveBeans = [];
    private readonly Queue<MinigameBody> _refill = new();

    private MinigameHand _hand = null!;
    private MinigamePhysics _physics = null!;
    private CoffeeMachine _machine = null!;
    private CoffeeRope _rope = null!;
    private CoffeeSaucer _saucer = null!;

    private MinigameBody _lid = null!;
    private MinigameBody _cup = null!;
    private MinigameBody? _dragged;
    private Collider2D _cupGrab = null!;
    private Collider2D _killzone = null!;
    private List<Collider2D> _cupBlocker = null!;
    private List<Collider2D> _beanBlocker = null!;
    private Vector2 _reserve;
    private Vector2 _jarMin;
    private Vector2 _jarMax;
    private float _refillTimer;
    private bool _pressed;
    private bool _done;

    public void Start()
    {
        var closeArea = MinigameFrame.HookCloseButton(transform, CloseFromButton);
        _hand = new MinigameHand(transform.Find("CoffeeBeanGrabber"), FrameHalfSize, closeArea);
        BuildPhysics();
    }

    public void OnDestroy()
    {
        Cursor.visible = true;
        _physics?.Unload();
    }

    public void Update()
    {
        if (amClosing != CloseState.None || _done)
        {
            _hand.Hide();
            if (_physics.Running) _physics.SetRunning(false);
            _physics.SyncPieces();
            return;
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Close();
            return;
        }

        var world = MinigameHand.PointerWorld();
        var pointer = _physics.ToLocal(world);
        var pressed = MinigameHand.Pressed;
        if (pressed && !_pressed) Grab(world, pointer);
        else if (!pressed && _pressed) Release();
        _pressed = pressed;
        Drag(pointer);

        var dt = Time.deltaTime;
        _physics.Step(dt);
        FeedFunnel();
        CheckKillzone();
        _physics.SyncPieces();

        _machine.Update(dt);
        _rope.Update(dt, world, pressed, BeansInJar(), _reserveBeans.Count, ReleaseReserve);
        Refill(dt);
        if (_saucer.Update(dt, _dragged == _cup, _machine.Fill, _lid.Active)) Complete();
        _hand.Update(world, pointer, pressed);
    }

    [HideFromIl2Cpp]
    private void BuildPhysics()
    {
        _physics = new MinigamePhysics(transform);
        foreach (var piece in SolidPieces) _physics.AddStatic(transform.Find(piece), true);

        var neck = _physics.AddStatic(transform.Find("Machine/Funnel"), true).First(c => c.isTrigger);
        _killzone = _physics.AddStatic(transform.Find("Killzone"), false)[0];
        var saucer = _physics.AddStatic(transform.Find("Saucer"), false)[0];
        _cupBlocker = _physics.AddStatic(transform.Find("Machine/CoffeeCupDragBlocker"), false);
        _beanBlocker = _physics.AddStatic(transform.Find("Machine/CoffeeBeanDragBlocker"), false);
        _reserve = _physics.ToLocal(transform.Find("Jar/OffscreenBeanPosition").position);

        _lid = _physics.AddBody(transform.Find("Jar/ContainerLid"), 30f, 5f, 5f, 5f, 5f, true);
        var cup = transform.Find("CoffeeCup");
        _cup = _physics.AddBody(cup, 40f, 5f, 10f, 10f, 5f, true, cup.Find("CupFront"));
        _cup.UprightFrequency = CupUpright;
        _cupGrab = _cup.Colliders.First(c => c.isTrigger);

        var beans = transform.Find("Jar/BeanParent");
        for (var i = 0; i < beans.childCount; i++)
            _beans.Add(_physics.AddBody(beans.GetChild(i), 20f, 3f, 3f, 3f, 10f, false));

        _machine = new CoffeeMachine(transform, _physics, cup.Find("CupInside"), neck, ToReserve);
        _rope = new CoffeeRope(transform);
        _saucer = new CoffeeSaucer(transform, saucer, _cupGrab, _lid.Colliders);
        var jar = transform.Find("Jar/ContainerFront").GetComponent<SpriteRenderer>().bounds;
        _jarMin = _physics.ToLocal(jar.min);
        _jarMax = _physics.ToLocal(jar.max);
        MinigamePhysics.Ignore(_cupBlocker, _lid.Colliders);
        foreach (var bean in _beans) IgnoreBlockers(bean);

        _physics.SetRunning(true);
        MinigamePhysics.HoldAbove(_cup, _cup.Rb.worldCenterOfMass, CupHoldHeight);
    }

    [HideFromIl2Cpp]
    private void CloseFromButton()
    {
        if (amClosing == CloseState.None && !_done) Close();
    }

    [HideFromIl2Cpp]
    private void Complete()
    {
        _done = true;
        Release();
        _saucer.Hide();
        _physics.SetRunning(false);
        foreach (var renderer in HudManager.Instance.TaskCompleteOverlay.GetComponentsInChildren<Renderer>(true))
            renderer.sortingOrder = Math.Max(renderer.sortingOrder, CompleteTextOrder);
        MyNormTask.NextStep();
        StartCoroutine(CoStartClose(0.75f));
    }

    [HideFromIl2Cpp]
    private void IgnoreBlockers(MinigameBody bean)
    {
        MinigamePhysics.Ignore(_cupBlocker, bean.Colliders);
        MinigamePhysics.Ignore(_beanBlocker, bean.Colliders);
    }

    [HideFromIl2Cpp]
    private void Grab(Vector2 world, Vector2 pointer)
    {
        if (_rope.Grab(world)) return;

        if (_lid.Active && _lid.Colliders.Any(c => !c.isTrigger && c.OverlapPoint(pointer)))
        {
            MinigamePhysics.Hold(_lid, pointer);
            _dragged = _lid;
            return;
        }

        if (_cupGrab.OverlapPoint(pointer))
        {
            MinigamePhysics.HoldAbove(_cup, pointer, CupHoldHeight);
            _dragged = _cup;
            return;
        }

        foreach (var bean in _beans)
        {
            if (!bean.Active || Vector2.Distance(bean.Rb.position, pointer) > GrabRadius + bean.Radius) continue;

            MinigamePhysics.Hold(bean, pointer);
            bean.Anchor = Vector2.zero;
            _heldBeans.Add(bean);
        }
    }

    [HideFromIl2Cpp]
    private void Release()
    {
        if (_dragged != null) _dragged.Held = false;
        _dragged = null;
        foreach (var bean in _heldBeans) bean.Held = false;
        _heldBeans.Clear();
    }

    [HideFromIl2Cpp]
    private void Drag(Vector2 pointer)
    {
        if (_dragged != null) _dragged.Target = pointer + _dragged.Offset;
        foreach (var bean in _heldBeans) bean.Target = pointer;
    }

    [HideFromIl2Cpp]
    private void FeedFunnel()
    {
        foreach (var bean in _beans)
            if (bean.Active && _machine.Feed(bean))
                _heldBeans.Remove(bean);
    }

    [HideFromIl2Cpp]
    private void CheckKillzone()
    {
        foreach (var bean in _beans)
            if (bean.Active && _killzone.OverlapPoint(bean.Rb.position))
                ToReserve(bean);

        if (!_lid.Active || !_killzone.OverlapPoint(_lid.Rb.worldCenterOfMass)) return;

        if (_dragged == _lid) _dragged = null;
        _physics.SetActive(_lid, false, _lid.Rb.position);
    }

    [HideFromIl2Cpp]
    private void ToReserve(MinigameBody bean)
    {
        _heldBeans.Remove(bean);
        _physics.SetActive(bean, false, _reserve);
        _reserveBeans.Add(bean);
    }

    [HideFromIl2Cpp]
    private void ReleaseReserve()
    {
        foreach (var bean in _reserveBeans) _refill.Enqueue(bean);
        _reserveBeans.Clear();
        _refillTimer = 0f;
    }

    [HideFromIl2Cpp]
    private void Refill(float dt)
    {
        if (_refill.Count == 0) return;

        _refillTimer -= dt;
        if (_refillTimer > 0f) return;

        _refillTimer = RefillInterval;
        var bean = _refill.Dequeue();
        var spread = UnityEngine.Random.Range(-RefillSpread, RefillSpread);
        _physics.SetActive(bean, true, _reserve + new Vector2(spread, 0f));
        IgnoreBlockers(bean);
    }

    [HideFromIl2Cpp]
    private int BeansInJar()
    {
        var count = 0;
        foreach (var bean in _beans)
        {
            var p = bean.Rb.position;
            if (bean.Active && p.x > _jarMin.x && p.x < _jarMax.x && p.y > _jarMin.y && p.y < _jarMax.y) count++;
        }

        return count;
    }
}