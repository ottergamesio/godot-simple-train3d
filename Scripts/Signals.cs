using Godot;

namespace ottersimpletrain3d.Scripts;

[GlobalClass]
public partial class Signals : Node
{
    public static readonly Signals Events = new();
    
    [Signal] public delegate void PointsChangedEventHandler();
    [Signal] public delegate void BogieAtHeadEventHandler(Bogie bogie, float extra, bool isForward);
    [Signal] public delegate void BogieAtTailEventHandler(Bogie bogie, float extra, bool isForward);
    
    [Signal] public delegate void AtTrackHeadEventHandler(Bogie bogie, float extra, bool isForward);
    [Signal] public delegate void AtTrackTailEventHandler(Bogie bogie, float extra, bool isForward);
    [Signal] public delegate void MovedEventHandler(float distance, float leaderOffset, Bogie.DirectionEnum leaderDirection, Track leaderTrack, float leaderTrackLength);

}