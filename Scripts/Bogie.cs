using Godot;

namespace ottersimpletrain3d.Scripts;

[GlobalClass]
public partial class Bogie : PathFollow3D
{
    [Signal] public delegate void AtTrackHeadEventHandler(Bogie bogie, float extra, bool isForward);
    [Signal] public delegate void AtTrackTailEventHandler(Bogie bogie, float extra, bool isForward);
    [Signal] public delegate void MovedEventHandler(float distance, float leaderOffset, Bogie.DirectionEnum leaderDirection, Track leaderTrack, float leaderTrackLength);
    
    public enum DirectionEnum { Headward, Tailward }

    public  DirectionEnum Direction;

    private float _followDistance;
    public Track CurrentTrack;
    public float CurrentTrackLength;

    public void SetTrack(Path3D track)
    {
        DisconnectFromTrack();
        
        Reparent(track, false);
        CurrentTrack = track as Track;
        CurrentTrackLength = CurrentTrack!.Curve.GetBakedLength();
        
        Connect(SignalName.AtTrackHead, new Callable(CurrentTrack, "OnBogieAtHead"));
        Connect(SignalName.AtTrackTail, new Callable(CurrentTrack, "OnBogieAtTail"));
    }

    public void HeadToTail()
    {
        Direction = DirectionEnum.Tailward;
    }

    public void TailToHead()
    {
        Direction = DirectionEnum.Headward;
    }

    public void Follow(Bogie leader, float distance)
    {
        _followDistance = distance;
        Direction = leader.Direction;;
        SetTrack(leader.CurrentTrack);
        Progress = leader.Progress;
        MoveAsFollower(-distance, leader.Progress, leader.Direction, leader.CurrentTrack, leader.CurrentTrackLength);
    }

    public void Move(float distance)
    {
        if (CurrentTrack == null) return;

        var originalOffset = Progress;
        Progress += Direction == DirectionEnum.Tailward ? distance : -distance;
        
        ChangeTrackIfEnd(originalOffset, distance);
        EmitSignalMoved(distance, Progress, Direction, CurrentTrack, CurrentTrackLength);
    }

    private void ChangeTrackIfEnd(float originalOffset, float distance)
    {
        if (CurrentTrack == null) return;

        switch (ProgressRatio)
        {
            case <= 0.0f:
                EmitSignalAtTrackHead(this, Mathf.Abs(originalOffset - Mathf.Abs(distance)), distance > 0);
                break;
            case >= 1.0f:
                EmitSignalAtTrackTail(this, originalOffset + Mathf.Abs(distance) - CurrentTrackLength, distance > 0);
                break;
        }
    }

    private void MoveAsFollower(float distance, float leaderOffset, DirectionEnum leaderDirection, Track leaderTrack, float leaderTrackLength)
    {
        if (leaderOffset > _followDistance && leaderOffset < leaderTrackLength - _followDistance)
        {
            if (leaderTrack != CurrentTrack)
            {
                PutOnLeaderTrack(leaderTrack, leaderDirection);
            }
            SetAtDistanceFromLeader(distance, leaderOffset, leaderDirection);
        }
        else
        {
            Move(distance);
        }
    }

    private void SetAtDistanceFromLeader(float distance, float leaderOffset, DirectionEnum leaderDirection)
    {
        var originalOffset = Progress;
        Progress = leaderDirection == DirectionEnum.Tailward ? leaderOffset - distance : leaderOffset + distance;
        ChangeTrackIfEnd(originalOffset, distance);
        EmitSignalMoved(distance, Progress, Direction, CurrentTrack, CurrentTrackLength);
    }

    private void PutOnLeaderTrack(Track leaderTrack, DirectionEnum leaderDirection)
    {
        if (leaderTrack == CurrentTrack) return;
        
        SetTrack(leaderTrack);
        if (leaderDirection == DirectionEnum.Tailward)
        {
            HeadToTail();
        }
        else
        {
            TailToHead();
        }
    }

    private void DisconnectFromTrack()
    {
        if (CurrentTrack == null) return;
        
        Disconnect(SignalName.AtTrackHead, new Callable(CurrentTrack, "OnBogieAtHead"));
        Disconnect(SignalName.AtTrackTail, new Callable(CurrentTrack, "OnBogieAtTail"));
    }
}