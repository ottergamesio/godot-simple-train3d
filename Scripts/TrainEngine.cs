using Godot;
using Godot.Collections;

namespace ottersimpletrain3d.Scripts;

[GlobalClass]
public partial class TrainEngine : TrainVehicle
{
    [Signal] private delegate void TrainInfoEventHandler(Dictionary stats);
    
    private float _maxForce = 1000f;
    private float _gravity = 9.8f;
    private float _frictionCoefficient = 0.1f;
    private float _rollingResistanceCoefficient = 0.005f;
    private float _airResistanceCoefficient = 0.10f;
    private float _airDensity = 1.0f;
    private float _velocityMultiplier = 1.5f;
    private float _brakePower = 12.0f;
    public float BrakeApplicationSpeed = 5.0f;

    private float _frictionForce;
    public float TargetForcePercent;
    private float _appliedForce;
    public float BrakeForce;
    private float _velocity;

    public override void _Ready()
    {
        base._Ready();
        UpdateFrictions();
    }

    protected override void ChangeTowedMass(float massDelta)
    {
        base.ChangeTowedMass(massDelta);
        UpdateFrictions();
    }

    public override void _Process(double delta)
    {
        base._Process(delta);
        
        EmitSignalTrainInfo( new Dictionary
        {
            {"Throttle", TargetForcePercent },
            {"ForceApplied", _appliedForce },
            {"ForceMax", _maxForce},
            {"Brake", BrakeForce},
            {"TotalMass", TotalMass},
            {"Velocity", _velocity},
            {"Friction", _frictionForce},
            {"Drag", DragForce()},
        });
    }

    public override void _PhysicsProcess(double delta)
    {
        var deltaF = (float) delta;
        UpdatedAppliedForce(deltaF);
        if (_velocity != 0 || _appliedForce != 0)
        {
            MoveWithFriction(deltaF);
        }
    }
    
    private void UpdatedAppliedForce(float delta)
    {
        _appliedForce = Mathf.Lerp(_appliedForce, _maxForce * TargetForcePercent, delta);
        if (_appliedForce < 0.1f)
        {
            _appliedForce = 0f;
        }
    }

    private void MoveWithFriction(float delta)
    {
        var resistance = _frictionForce + DragForce();
        if (_appliedForce == 0f && Mathf.Abs(_velocity) < resistance / TotalMass * delta)
        {
            _velocity = 0f;
        }
        else
        {
            _velocity += _velocity switch
            {
                > 0f => (_appliedForce - resistance) / TotalMass * delta,
                < 0f => (_appliedForce + resistance) / TotalMass * delta,
                _ => _appliedForce / TotalMass * delta
            };
        }
        
        ApplyBrake(delta);
        FrontBogie.Move(_velocity * _velocityMultiplier * delta);
    }

    private void ApplyBrake(float delta)
    {
        switch (_velocity)
        {
            case 0f:
                return;
            case > 0f:
                _velocity = Mathf.Max(_velocity - BrakeForce * _brakePower * delta, 0f);
                break;
            default:
                _velocity = Mathf.Min(_velocity + BrakeForce * _brakePower * delta, 0f);
                break;
        }
    }

    private void UpdateFrictions()
    {
        _frictionForce = _frictionCoefficient * TotalMass * _gravity;
        _frictionForce += _rollingResistanceCoefficient * TotalMass * _gravity;
    }

    private float DragForce()
    {
        return _airResistanceCoefficient * _airDensity * (Mathf.Pow(_velocity, 2) / 2);
    }
}