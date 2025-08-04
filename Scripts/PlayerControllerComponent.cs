using System.Collections.Generic;
using Godot;

namespace ottersimpletrain3d.Scripts;

public partial class PlayerControllerComponent : Node
{
    private TrainEngine _engine;
    private readonly Dictionary<string, float> _throttleMap = new()
    {
        { "set_throttle_10", 0.1f },
        { "set_throttle_20", 0.2f },
        { "set_throttle_30", 0.3f },
        { "set_throttle_40", 0.4f },
        { "set_throttle_50", 0.5f },
        { "set_throttle_60", 0.6f },
        { "set_throttle_70", 0.7f },
        { "set_throttle_80", 0.8f },
        { "set_throttle_90", 0.9f },
        { "set_throttle_100", 1.0f }
    };

    public override void _Ready()
    {
        _engine = GetParent<TrainEngine>();
    }

    public override void _Process(double delta)
    {
        var deltaF = (float) delta;
        UpdateThrottle(deltaF);
        UpdateBrake(deltaF);
    }

    public override void _Input(InputEvent @event)
    {
        if (!@event.IsPressed()) return;

        foreach (var (action, value) in _throttleMap)
        {
            if (!@event.IsActionPressed(action)) continue;
            
            _engine.TargetForcePercent = value;
            break;
        }
    }

    private void UpdateBrake(float delta)
    {
        if (Input.IsActionPressed("brake"))
        {
            _engine.BrakeForce = Mathf.Clamp(_engine.BrakeForce + _engine.BrakeApplicationSpeed * delta, 0, 1);
        }
        else if (_engine.BrakeForce > 0)
        {
            _engine.BrakeForce = Mathf.Clamp(_engine.BrakeForce - _engine.BrakeApplicationSpeed * delta, 0, 1);
        }
    }

    private void UpdateThrottle(float delta)
    {
        if (Input.IsActionPressed("throttle_up"))
        {
            _engine.TargetForcePercent = Mathf.Min(_engine.TargetForcePercent + delta / 10, 1);
        }
        else if (Input.IsActionPressed("throttle_down"))
        {
            _engine.TargetForcePercent = Mathf.Max(_engine.TargetForcePercent - delta / 10, -1);
        }
        else if (Input.IsActionJustPressed("cut_throttle"))
        {
            _engine.TargetForcePercent = 0;
        }
    }
}