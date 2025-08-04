using System;
using Godot;

namespace ottersimpletrain3d.Scripts;

[GlobalClass]
public partial class Track : Path3D
{
    [Signal] public delegate void PointsChangedEventHandler();
    [Signal] public delegate void BogieAtHeadEventHandler(Bogie bogie, float extra, bool isForward);
    [Signal] public delegate void BogieAtTailEventHandler(Bogie bogie, float extra, bool isForward);
    
    private PathFollow3D _headPoint;
    private PathFollow3D _tailPoint;
    private Vector3[] _curvePoints = [];

    public override void _Ready()
    {
        SetProcess(Engine.IsEditorHint());
        
        _headPoint = GetNode<PathFollow3D>("HeadPoint");
        _tailPoint = GetNode<PathFollow3D>("TailPoint");
        
        UpdatePoints();
    }

    public override void _Process(double delta)
    {
        if (Math.Abs(Curve.GetBakedLength() - _curvePoints.Length) < 0.001f)
        {
            UpdatePoints();
        }
    }

    public void OnBogieAtHead(Bogie bogie, float extra, bool isForward)
    {
        EmitSignalBogieAtHead(bogie, extra, isForward);
    }

    public void OnBogieAtTail(Bogie bogie, float extra, bool isForward)
    {
        EmitSignalBogieAtTail(bogie, extra, isForward);
    }

    public void LinkTrack(Track otherTrack, string fromSide, string toSide)
    {
        Connect($"BogieAt{fromSide}", new Callable(this, $"EnterFrom{toSide}"));
        Connect($"BogieAt{toSide}", new Callable(otherTrack, $"EnterFrom{fromSide}"));
    }

    private void EnterFromHead(Bogie bogie, float extra, bool isForward)
    {
        bogie.SetTrack(this);
        bogie.Progress = extra;
        if (isForward)
        {
            bogie.HeadToTail();
        }
        else
        {
            bogie.TailToHead();
        }
    }

    private void EnterFromTail(Bogie bogie, float extra, bool isForward)
    {
        bogie.SetTrack(this);
        bogie.ProgressRatio = 1f;
        bogie.Progress -= extra;
        if (isForward)
        {
            bogie.TailToHead();
        }
        else
        {
            bogie.HeadToTail();
        }
    }

    private void UpdatePoints()
    {
        _curvePoints = Curve.GetBakedPoints();
        UpdateHeadAndTail();
        EmitSignalPointsChanged();
    }

    private void UpdateHeadAndTail()
    {
        _headPoint.ProgressRatio = 0f;
        _tailPoint.ProgressRatio = 1f;
    }
}