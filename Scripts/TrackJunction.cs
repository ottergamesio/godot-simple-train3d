using Godot;

namespace ottersimpletrain3d.Scripts;

[GlobalClass]
public partial class TrackJunction : Area3D
{
    private bool _enabled;

    [Export] private NodePath _parent;
    [Export] private string _side;
    private Track _track;


    public override void _Ready()
    {
        _track = GetNode<Track>(_parent);
    }

    public void OnTrackJunctionAreaEntered(TrackJunction junction)
    {
        if (!_enabled || !junction._enabled) return;

        _track.LinkTrack(junction._track, _side, junction._side);
        _enabled = false;
        junction._enabled = false;
    }
}