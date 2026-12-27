using UnityEngine;
using UnityEngine.SceneManagement;

namespace Eclipse.Modules.Tasks;

internal sealed class MinigameBody
{
    public Rigidbody2D Rb = null!;
    public Transform Transform = null!;
    public Transform Piece = null!;
    public float Depth;
    public SpriteRenderer? Renderer;
    public readonly List<Collider2D> Colliders = [];
    public float GravityScale;
    public float Frequency;
    public float Radius;
    public bool Active = true;
    public bool Held;
    public Vector2 Anchor;
    public Vector2 Target;
    public Vector2 Offset;

    public float UprightFrequency;
}

internal sealed class MinigamePhysics
{
    private const float Gravity = 9.81f;
    private const float SpringDamping = 1f;
    private const float SpringMaxForce = 10000f;
    private const float StepTime = 0.02f;
    private const int MaxStepsPerFrame = 5;
    private const int VelocityIterations = 8;
    private const int PositionIterations = 3;

    private readonly Transform _root;
    private readonly Scene _scene;
    private readonly PhysicsScene2D _world;
    private readonly List<MinigameBody> _bodies = [];
    private float _time;

    private readonly List<Collider2D> _solids = [];

    public MinigamePhysics(Transform root)
    {
        _root = root;
        _scene = SceneManager.CreateScene("MinigamePhysics" + root.GetInstanceID(),
            new CreateSceneParameters { localPhysicsMode = LocalPhysicsMode.Physics2D });
        _world = PhysicsSceneExtensions2D.GetPhysicsScene2D(_scene);
    }

    public bool Running { get; private set; }

    public Vector2 ToLocal(Vector3 world)
    {
        return _root.InverseTransformPoint(world);
    }

    public List<Collider2D> AddStatic(Transform piece, bool solid)
    {
        var copy = MakeCopy(piece);
        var colliders = AddShapes(piece, copy.gameObject);
        if (solid) _solids.AddRange(colliders.Where(c => !c.isTrigger));
        return colliders;
    }

    public MinigameBody AddBody(Transform piece, float mass, float drag, float angularDrag, float gravityScale,
        float frequency, bool solid, params Transform[] parts)
    {
        var copy = MakeCopy(piece);
        var body = new MinigameBody
        {
            Transform = copy,
            Piece = piece,
            Depth = _root.InverseTransformPoint(piece.position).z,
            Renderer = piece.GetComponent<SpriteRenderer>(),
            GravityScale = gravityScale,
            Frequency = frequency
        };

        body.Colliders.AddRange(AddShapes(piece, copy.gameObject));
        foreach (var part in parts)
        {
            var partCopy = new GameObject(part.name).transform;
            partCopy.SetParent(copy, false);
            partCopy.localPosition = part.localPosition;
            partCopy.localRotation = part.localRotation;
            partCopy.localScale = part.localScale;
            body.Colliders.AddRange(AddShapes(part, partCopy.gameObject));
        }

        var circle = body.Colliders.Select(c => c.TryCast<CircleCollider2D>()).FirstOrDefault(c => c != null);
        if (circle != null) body.Radius = circle.radius * copy.localScale.x;

        body.Rb = copy.gameObject.AddComponent<Rigidbody2D>();
        body.Rb.mass = mass;
        body.Rb.drag = drag;
        body.Rb.angularDrag = angularDrag;
        body.Rb.gravityScale = 0f;
        body.Rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        body.Rb.simulated = false;

        if (solid) _solids.AddRange(body.Colliders.Where(c => !c.isTrigger));
        _bodies.Add(body);
        return body;
    }

    public void SetRunning(bool running)
    {
        Running = running;
        foreach (var body in _bodies) body.Rb.simulated = running && body.Active;
    }

    public void SetActive(MinigameBody body, bool active, Vector2 position)
    {
        body.Active = active;
        body.Held = false;
        body.Transform.SetPositionAndRotation(position, Quaternion.identity);
        body.Rb.position = position;
        body.Rb.rotation = 0f;
        body.Rb.velocity = Vector2.zero;
        body.Rb.angularVelocity = 0f;
        body.Rb.simulated = active && Running;
        if (body.Renderer != null) body.Renderer.enabled = active;
    }

    public static void Freeze(MinigameBody body)
    {
        body.Active = false;
        body.Held = false;
        body.Rb.simulated = false;
    }

    public static void Hold(MinigameBody body, Vector2 point)
    {
        body.Held = true;
        body.Anchor = body.Transform.InverseTransformPoint(point);
        body.Target = point;
        body.Offset = Vector2.zero;
    }

    public static void HoldAbove(MinigameBody body, Vector2 point, float minHeight)
    {
        var center = body.Rb.worldCenterOfMass;
        Vector2 up = body.Transform.up;
        var anchor = center + up * Mathf.Max(Vector2.Dot(point - center, up), minHeight);
        body.Held = true;
        body.Anchor = body.Transform.InverseTransformPoint(anchor);
        body.Target = anchor;
        body.Offset = anchor - point;
    }

    public static void Ignore(IEnumerable<Collider2D> first, IEnumerable<Collider2D> second)
    {
        var others = second.ToList();
        foreach (var a in first)
        {
            foreach (var b in others) Physics2D.IgnoreCollision(a, b, true);
        }
    }

    public bool IsSolid(Vector2 point)
    {
        for (var i = 0; i < _solids.Count; i++)
            if (_solids[i].OverlapPoint(point))
                return true;
        return false;
    }

    public void Step(float dt)
    {
        if (!Running) return;

        _time = Mathf.Min(_time + dt, StepTime * MaxStepsPerFrame);
        if (_time < StepTime) return;

        var velocityIterations = Physics2D.velocityIterations;
        var positionIterations = Physics2D.positionIterations;
        Physics2D.velocityIterations = VelocityIterations;
        Physics2D.positionIterations = PositionIterations;
        while (_time >= StepTime)
        {
            _time -= StepTime;
            ApplyForces(StepTime);
            _world.Simulate(StepTime);
        }

        Physics2D.velocityIterations = velocityIterations;
        Physics2D.positionIterations = positionIterations;
    }

    public void SyncPieces()
    {
        var rotation = _root.rotation;
        foreach (var body in _bodies)
        {
            Vector2 position = body.Transform.position;
            body.Piece.position = _root.TransformPoint(new Vector3(position.x, position.y, body.Depth));
            body.Piece.rotation = rotation * Quaternion.Euler(0f, 0f, body.Transform.eulerAngles.z);
        }
    }
    public void Unload()
    {
        if (_scene.IsValid()) SceneManager.UnloadSceneAsync(_scene);
    }

    private void ApplyForces(float dt)
    {
        foreach (var body in _bodies)
        {
            if (!body.Active) continue;

            body.Rb.AddForce(new Vector2(0f, -Gravity * body.GravityScale * body.Rb.mass));
            if (body.Held) Pull(body, dt);
        }
    }

    private static void Pull(MinigameBody body, float dt)
    {
        Vector2 anchor = body.Transform.TransformPoint(body.Anchor);
        var velocity = body.Rb.GetPointVelocity(anchor);
        var omega = 2f * Mathf.PI * body.Frequency;
        var next = (velocity + dt * omega * omega * (body.Target - anchor)) /
                   (1f + 2f * SpringDamping * omega * dt + omega * omega * dt * dt);
        var force = Vector2.ClampMagnitude(body.Rb.mass * (next - velocity) / dt, SpringMaxForce);
        body.Rb.AddForceAtPosition(force, anchor);
        if (body.UprightFrequency <= 0f) return;

        var turn = 2f * Mathf.PI * body.UprightFrequency;
        var angle = Mathf.DeltaAngle(0f, body.Rb.rotation) * Mathf.Deg2Rad;
        var spin = body.Rb.angularVelocity * Mathf.Deg2Rad;
        var nextSpin = (spin - dt * turn * turn * angle) / (1f + 2f * SpringDamping * turn * dt + turn * turn * dt * dt);
        body.Rb.angularVelocity = nextSpin * Mathf.Rad2Deg;
    }

    private Transform MakeCopy(Transform piece)
    {
        var copy = new GameObject(piece.name);
        SceneManager.MoveGameObjectToScene(copy, _scene);
        var scale = _root.lossyScale.x;
        var lossy = piece.lossyScale;
        Vector2 position = _root.InverseTransformPoint(piece.position);
        copy.transform.position = position;
        copy.transform.rotation = Quaternion.Euler(0f, 0f, piece.eulerAngles.z - _root.eulerAngles.z);
        copy.transform.localScale = new Vector3(lossy.x / scale, lossy.y / scale, 1f);
        return copy.transform;
    }

    private static List<Collider2D> AddShapes(Transform piece, GameObject target)
    {
        var made = new List<Collider2D>();
        foreach (var source in piece.GetComponents<Collider2D>())
        {
            var copy = Copy(source, target);
            if (copy == null) continue;

            copy.offset = source.offset;
            copy.isTrigger = source.isTrigger;
            made.Add(copy);
        }

        return made;
    }

    private static Collider2D? Copy(Collider2D source, GameObject target)
    {
        var polygon = source.TryCast<PolygonCollider2D>();
        if (polygon != null)
        {
            var copy = target.AddComponent<PolygonCollider2D>();
            copy.pathCount = polygon.pathCount;
            for (var i = 0; i < polygon.pathCount; i++) copy.SetPath(i, polygon.GetPath(i));
            return copy;
        }

        var edge = source.TryCast<EdgeCollider2D>();
        if (edge != null)
        {
            var copy = target.AddComponent<EdgeCollider2D>();
            copy.points = edge.points;
            return copy;
        }

        var box = source.TryCast<BoxCollider2D>();
        if (box != null)
        {
            var copy = target.AddComponent<BoxCollider2D>();
            copy.size = box.size;
            return copy;
        }

        var circle = source.TryCast<CircleCollider2D>();
        if (circle != null)
        {
            var copy = target.AddComponent<CircleCollider2D>();
            copy.radius = circle.radius;
            return copy;
        }

        var capsule = source.TryCast<CapsuleCollider2D>();
        if (capsule != null)
        {
            var copy = target.AddComponent<CapsuleCollider2D>();
            copy.size = capsule.size;
            copy.direction = capsule.direction;
            return copy;
        }

        return null;
    }
}