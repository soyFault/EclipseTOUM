using UnityEngine;

namespace Eclipse.Modules.Tasks.Coffee;

internal sealed class CoffeeMachine
{
    private const float MachineDelay = 0.5f;
    private const float FlowTimePerBean = 0.5f;
    private const float ShrinkTime = 0.3f;

    private const float DropsPerSecond = 10f;
    private const float DropSpeed = 2.5f;
    private const float DropSpread = 5f;
    private const float FillPerDrop = 0.01f;
    private static readonly Vector2 StreamDropScale = new(0.32f, 0.34f);

    private const int SplashDrops = 2;
    private const int MaxSplashDrops = 4;
    private const float SplashSpeed = 2.5f;
    private const float SplashSpread = 70f;
    private const float SplashGravity = 30f;
    private const float SplashLife = 0.6f;
    private const float SplashDropScale = 0.1f;

    private static readonly Color32 CoffeeColor = new(51, 0, 0, 255);
    private const byte VisibleAlpha = 51;
    private const int FillStep = 2;

    private static Sprite? _tintedFrom;
    private static Texture2D? _tinted;
    private static RectInt _tintedVisible;

    private sealed class Drop
    {
        public Transform Transform = null!;
        public Vector2 Velocity;
        public bool Splash;
        public bool InCup;
        public float Life;
    }

    private sealed class Shrinking
    {
        public MinigameBody Bean = null!;
        public Vector3 Scale;
        public float Time;
    }

    private readonly Transform _root;
    private readonly MinigamePhysics _physics;
    private readonly Collider2D _neck;
    private readonly Action<MinigameBody> _spent;

    private readonly Transform _lights;
    private readonly Vector2 _nozzle;
    private readonly Transform _dropTemplate;

    private readonly Transform _inside;
    private readonly SpriteRenderer _coffee;
    private readonly Sprite _bowl;
    private readonly RectInt _visible;
    private readonly Vector2 _bowlCenter;
    private readonly Vector2 _bowlRadius;
    private readonly Dictionary<int, Sprite> _coffeeSprites = [];
    private int _coffeeHeight = -1;

    private readonly List<Drop> _drops = [];
    private readonly List<Drop> _free = [];
    private readonly List<Shrinking> _shrinking = [];

    private int _beans;
    private float _delay;
    private float _flow;
    private float _emit;
    private bool _starting;
    private bool _on;

    public CoffeeMachine(Transform root, MinigamePhysics physics, Transform cupInside, Collider2D neck,
        Action<MinigameBody> spent)
    {
        _root = root;
        _physics = physics;
        _neck = neck;
        _spent = spent;

        _lights = root.Find("Machine/MachineLights");
        _nozzle = root.InverseTransformPoint(root.Find("Machine/CoffeeStream").position);
        _dropTemplate = root.Find("Droplet");
        _inside = cupInside;
        _coffee = cupInside.GetComponent<SpriteRenderer>();
        _bowl = _coffee.sprite;
        _visible = Tint(_bowl);
        var ppu = _bowl.pixelsPerUnit;
        _bowlCenter = (_visible.center - _bowl.pivot) / ppu;
        _bowlRadius = (Vector2)_visible.size / (2f * ppu);
        _coffee.enabled = false;
    }

    public float Fill { get; private set; }

    public bool Feed(MinigameBody bean)
    {
        if (!_neck.OverlapPoint(bean.Rb.position)) return false;

        MinigamePhysics.Freeze(bean);
        _shrinking.Add(new Shrinking { Bean = bean, Scale = bean.Piece.localScale });
        _beans++;
        return true;
    }

    public void Update(float dt)
    {
        UpdateShrinking(dt);
        UpdateMachine(dt);
        UpdateDrops(dt);
        UpdateCoffee();
    }

    private void UpdateShrinking(float dt)
    {
        for (var i = _shrinking.Count - 1; i >= 0; i--)
        {
            var item = _shrinking[i];
            item.Time += dt;
            var left = Mathf.Clamp01(1f - item.Time / ShrinkTime);
            item.Bean.Piece.localScale = item.Scale * left;
            if (left > 0f) continue;

            item.Bean.Piece.localScale = item.Scale;
            _shrinking.RemoveAt(i);
            _spent(item.Bean);
        }
    }

    private void UpdateMachine(float dt)
    {
        if (!_on)
        {
            if (_beans == 0) return;

            if (!_starting)
            {
                _starting = true;
                _delay = MachineDelay;
            }

            _delay -= dt;
            if (_delay > 0f) return;

            _starting = false;
            _on = true;
            _flow = FlowTimePerBean;
            MinigameArt.SetFrame(_lights, "on");
        }

        _emit += dt * DropsPerSecond;
        while (_emit >= 1f)
        {
            _emit -= 1f;
            var angle = UnityEngine.Random.Range(-DropSpread, DropSpread);
            Spawn(_nozzle, Rotate(new Vector2(0f, -DropSpeed), angle), false);
        }

        _flow -= dt;
        if (_flow > 0f) return;

        _beans--;
        if (_beans > 0)
        {
            _flow += FlowTimePerBean;
            return;
        }

        _on = false;
        _emit = 0f;
        MinigameArt.SetFrame(_lights, "off");
    }

    private void UpdateDrops(float dt)
    {
        for (var i = _drops.Count - 1; i >= 0; i--)
        {
            var drop = _drops[i];
            var position = (Vector2)drop.Transform.localPosition + drop.Velocity * dt;
            drop.Transform.localPosition = new Vector3(position.x, position.y, drop.Transform.localPosition.z);

            if (drop.Splash)
            {
                drop.Velocity.y -= SplashGravity * dt;
                drop.Life -= dt;
                drop.Transform.localScale = Vector3.one * (SplashDropScale * Mathf.Max(drop.Life, 0f) / SplashLife);
                if (drop.Life <= 0f) Recycle(i);
                continue;
            }

            if (ReachesCoffee(drop, _inside.InverseTransformPoint(_root.TransformPoint(position))) ||
                !drop.InCup && _physics.IsSolid(position))
                Recycle(i);
        }
    }

    private bool ReachesCoffee(Drop drop, Vector2 local)
    {
        var inside = ((local - _bowlCenter) / _bowlRadius).sqrMagnitude <= 1f;
        if (!drop.InCup)
        {
            drop.InCup = inside;
            return false;
        }

        var surface = _bowlCenter.y - _bowlRadius.y + 2f * _bowlRadius.y * Fill;
        if (inside && local.y > surface) return false;

        Fill = Mathf.Min(1f, Fill + FillPerDrop);
        Splash(drop.Transform.localPosition);
        return true;
    }

    private void Splash(Vector2 at)
    {
        var alive = 0;
        foreach (var drop in _drops)
            if (drop.Splash)
                alive++;

        for (var i = 0; i < SplashDrops && alive < MaxSplashDrops; i++, alive++)
        {
            var angle = UnityEngine.Random.Range(-SplashSpread, SplashSpread);
            var speed = SplashSpeed * UnityEngine.Random.Range(0.6f, 1f);
            Spawn(at, Rotate(new Vector2(0f, speed), angle), true);
        }
    }

    private void UpdateCoffee()
    {
        var height = Fill <= 0f
            ? 0
            : _visible.yMin + Mathf.RoundToInt(_visible.height * Fill / FillStep) * FillStep;
        if (height == _coffeeHeight) return;

        _coffeeHeight = height;
        _coffee.enabled = height > 0;
        if (height == 0) return;

        if (!_coffeeSprites.TryGetValue(height, out var sprite) || !sprite)
        {
            var width = _bowl.rect.width;
            sprite = Sprite.Create(_tinted, new Rect(0f, 0f, width, height),
                new Vector2(_bowl.pivot.x / width, _bowl.pivot.y / height), _bowl.pixelsPerUnit, 0,
                SpriteMeshType.FullRect);
            _coffeeSprites[height] = sprite;
        }

        _coffee.sprite = sprite;
    }

    private static RectInt Tint(Sprite source)
    {
        if (_tintedFrom == source && _tinted) return _tintedVisible;

        var texture = source.texture;
        var rect = source.rect;
        var previous = RenderTexture.active;
        var target = RenderTexture.GetTemporary(texture.width, texture.height, 0, RenderTextureFormat.ARGB32);
        Graphics.Blit(texture, target);
        RenderTexture.active = target;
        var tinted = new Texture2D((int)rect.width, (int)rect.height, TextureFormat.RGBA32, false);
        tinted.ReadPixels(rect, 0, 0);
        RenderTexture.active = previous;
        RenderTexture.ReleaseTemporary(target);

        var pixels = tinted.GetPixels32();
        int minX = tinted.width, minY = tinted.height, maxX = -1, maxY = -1;
        for (var i = 0; i < pixels.Length; i++)
        {
            var alpha = pixels[i].a;
            pixels[i] = new Color32(CoffeeColor.r, CoffeeColor.g, CoffeeColor.b, alpha);
            if (alpha < VisibleAlpha) continue;

            int x = i % tinted.width, y = i / tinted.width;
            minX = Math.Min(minX, x);
            maxX = Math.Max(maxX, x);
            minY = Math.Min(minY, y);
            maxY = Math.Max(maxY, y);
        }

        tinted.SetPixels32(pixels);
        tinted.Apply();
        tinted.hideFlags |= HideFlags.DontUnloadUnusedAsset;

        _tintedFrom = source;
        _tinted = tinted;
        _tintedVisible = new RectInt(minX, minY, maxX - minX + 1, maxY - minY + 1);
        return _tintedVisible;
    }

    private void Spawn(Vector2 at, Vector2 velocity, bool splash)
    {
        Drop drop;
        if (_free.Count > 0)
        {
            drop = _free[^1];
            _free.RemoveAt(_free.Count - 1);
        }
        else
        {
            drop = new Drop { Transform = UnityEngine.Object.Instantiate(_dropTemplate, _root) };
        }

        drop.Velocity = velocity;
        drop.Splash = splash;
        drop.InCup = false;
        drop.Life = SplashLife;
        drop.Transform.localPosition = new Vector3(at.x, at.y, _dropTemplate.localPosition.z);
        drop.Transform.localScale = splash
            ? Vector3.one * SplashDropScale
            : new Vector3(StreamDropScale.x, StreamDropScale.y, 1f);
        drop.Transform.gameObject.SetActive(true);
        _drops.Add(drop);
    }

    private void Recycle(int index)
    {
        var drop = _drops[index];
        _drops.RemoveAt(index);
        drop.Transform.gameObject.SetActive(false);
        _free.Add(drop);
    }

    private static Vector2 Rotate(Vector2 vector, float degrees)
    {
        return Quaternion.Euler(0f, 0f, degrees) * vector;
    }
}