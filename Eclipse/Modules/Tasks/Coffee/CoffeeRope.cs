using UnityEngine;

namespace Eclipse.Modules.Tasks.Coffee;

internal sealed class CoffeeRope
{
    private const int MinBeansInJar = 5;
    private const float DropDistance = 4f;
    private const float MoveTime = 0.5f;
    private const float PullNeeded = 0.6f;
    private const float MaxPull = 1.2f;
    private const float ReturnSpeed = 6f;

    private enum State
    {
        Up,
        Dropping,
        Down,
        Pulled,
        Rising
    }

    private readonly Transform _root;
    private readonly Transform _rope;
    private readonly SpriteRenderer _renderer;
    private readonly float _upY;
    private readonly float _downY;

    private State _state;
    private float _time;
    private float _grabY;
    private float _pull;

    public CoffeeRope(Transform root)
    {
        _root = root;
        _rope = root.Find("Rope");
        _renderer = _rope.GetComponent<SpriteRenderer>();
        _upY = _rope.localPosition.y;
        _downY = _upY - DropDistance;
    }

    public bool Grab(Vector2 world)
    {
        if (_state != State.Down) return false;

        var bounds = _renderer.bounds;
        if (world.x < bounds.min.x || world.x > bounds.max.x || world.y < bounds.min.y || world.y > bounds.max.y)
            return false;

        _state = State.Pulled;
        _grabY = _root.InverseTransformPoint(world).y;
        return true;
    }

    public void Update(float dt, Vector2 world, bool pressed, int beansInJar, int reserve, Action release)
    {
        switch (_state)
        {
            case State.Up:
                if (beansInJar <= MinBeansInJar && reserve > 0) Start(State.Dropping);
                break;

            case State.Dropping:
                _time += dt;
                SetY(Mathf.Lerp(_upY, _downY, _time / MoveTime));
                if (_time >= MoveTime) _state = State.Down;
                break;

            case State.Down:
                _pull = Mathf.MoveTowards(_pull, 0f, ReturnSpeed * dt);
                SetY(_downY - _pull);
                break;

            case State.Pulled:
                _pull = Mathf.Clamp(_grabY - _root.InverseTransformPoint(world).y, 0f, MaxPull);
                SetY(_downY - _pull);
                if (pressed) break;

                if (_pull >= PullNeeded)
                {
                    release();
                    Start(State.Rising);
                }
                else
                {
                    _state = State.Down;
                }

                break;

            case State.Rising:
                _time += dt;
                SetY(Mathf.Lerp(_downY - _pull, _upY, _time / MoveTime));
                if (_time < MoveTime) break;

                _pull = 0f;
                _state = State.Up;
                break;
        }
    }

    private void Start(State state)
    {
        _state = state;
        _time = 0f;
    }

    private void SetY(float y)
    {
        var position = _rope.localPosition;
        _rope.localPosition = new Vector3(position.x, y, position.z);
    }
}