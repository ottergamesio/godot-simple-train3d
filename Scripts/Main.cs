using Godot;

namespace ottersimpletrain3d.Scripts;

public partial class Main : Node3D
{
    private Button _testTracks1Button;

    public override void _Ready()
    {
        _testTracks1Button = GetNode<Button>("CanvasLayer/TestTracks1Button");
        _testTracks1Button.Pressed += TestTracks1;
    }

    private void TestTracks1()
    {
        GD.Print("TestTracks1");    
        var scene = GD.Load<PackedScene>("res://scenes/test_tracks_1.tscn");
        GetTree().ChangeSceneToPacked(scene);
    }
}