using Godot;

namespace ottersimpletrain3d.Scripts;

public partial class TestTracks1 : Node3D
{
    [Export] private PackedScene _trainVehicleScene;
    private TrainVehicle _engine;
    private int _carCount = 0;

    public override void _Ready()
    {
        _engine = GetNode<TrainEngine>("TrainEngine");
    }

    private void Setup()
    {
        GD.Print("Setup");
        _engine.AddToTrack(GetNode<Track>("Tracks/Track"));
        var lastCar = _engine;
        for (var i = 0; i < _carCount; i++)
        {
            var car = _trainVehicleScene.Instantiate<TrainVehicle>();
            AddChild(car);
            lastCar.SetFollowerCar(car);
            lastCar = car;
        }
    }

    private void OnTimerTimeout()
    {
        Setup();
    }
}