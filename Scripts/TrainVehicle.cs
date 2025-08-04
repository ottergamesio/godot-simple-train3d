using Godot;

namespace ottersimpletrain3d.Scripts;

[GlobalClass]
public partial class TrainVehicle : Node3D
{
    [Signal] private delegate void TowedMassChangedEventHandler(float massDelta);
    
    private float _bogieDistance = 50f;
    private float _followDistance = 10f;
    private float _mass = 10f;
    
    private float _towedMass;
    protected float TotalMass;

    protected Bogie FrontBogie;
    private Bogie _backBogie;
    private Node3D _body;

    public override void _Ready()
    {
        FrontBogie = GetNode<Bogie>("FrontBogie");
        _backBogie = GetNode<Bogie>("BackBogie");
        _body = GetNode<Node3D>("Body");
        
        TotalMass = _mass;
        
        FrontBogie.Connect("Moved", new Callable(_backBogie, "MoveAsFollower"));   
    }

    public override void _Process(double delta)
    {
        GlobalPosition = GlobalPosition.Lerp(FrontBogie.GlobalPosition, 0.8f);
        _body.LookAt(_backBogie.GlobalPosition);
    }

    public void AddToTrack(Track track, float offset = 1f)
    {
        FrontBogie.SetTrack(track);
        _backBogie.SetTrack(track);
        FrontBogie.Progress = offset;
        _backBogie.Follow(FrontBogie, _bogieDistance);
        GlobalPosition = FrontBogie.GlobalPosition;
    }

    public void SetFollowerCar(TrainVehicle car)
    {
        car.AddToTrack(_backBogie.CurrentTrack);
        car.FrontBogie.Follow(_backBogie, _followDistance);
        car._backBogie.Follow(car.FrontBogie, car._bogieDistance);
        _backBogie.Connect("Moved", new Callable(car.FrontBogie, "MoveAsFollower"));
        car.Connect("TowedMassChanged", new Callable(this, "ChangeTowedMass"));
        ChangeTowedMass(car.TotalMass);
    }

    private void RemoveFollowerCar(TrainVehicle car)
    {
        _backBogie.Disconnect("Moved", new Callable(car.FrontBogie, "MoveAsFollower"));
        car.Disconnect("TowedMassChanged", new Callable(this, "ChangeTowedMass"));
        ChangeTowedMass(-car.TotalMass);
    }

    protected virtual void ChangeTowedMass(float massDelta)
    {
        _towedMass += massDelta;
        TotalMass = _mass + _towedMass;
        EmitSignalTowedMassChanged(massDelta);
    }
}