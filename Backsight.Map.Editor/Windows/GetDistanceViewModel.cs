using System;
using Backsight.Map.Editor.Models;
using Backsight.Model;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Backsight.Map.Editor.Windows;

internal partial class GetDistanceViewModel : PageModel
{
    private readonly WizardViewModel _parent;
    
    /// <summary>
    /// The point feature at the center of the distance circle.
    /// </summary>
    [ObservableProperty]
    private PointFeature? _fromPoint;
    
    /// <summary>
    /// The point feature on the circumference of the distance circle (null if <see cref="Distance"/> has been defined).
    /// </summary>
    [ObservableProperty]
    private PointFeature? _distancePoint;

    /// <summary>
    /// The keyed-in distance observation (null if <see cref="DistancePoint"/> has been defined).
    /// </summary>
    [ObservableProperty]
    private string? _distance;

    /// <summary>
    /// The data entry field that currently has focus (and which supports data entry by picking
    /// something from the map display).
    /// <remarks>
    /// Pick targets require code-behind as part of the view class
    /// (e.g. see <see cref="GetDistancePage.SetupFocusTracking"/>)
    /// </remarks>
    /// </summary>
    [ObservableProperty]
    private PickTarget? _activePickTarget;

    /// <summary>
    /// The data entry field that currently has focus, and which can be filled in by
    /// picking something from the map.
    /// </summary>
    private PickRequest? _pickRequest;

    /// <summary>
    /// The point that the mouse is hovering over while actively picking a point.
    /// Null if <see cref="_pickRequest"/> is undefined, or the last mouse position
    /// does not overlap any point."/> 
    /// </summary>
    //private PointFeature? _pickingPoint;

    private PointFeature? PickingPoint => _pickRequest?.Result;
    
    internal void StartPick(PickRequest request)
    {
        Console.WriteLine("start pick: " + request.Target);
        _pickRequest = request;
        ActivePickTarget = request.Target;
        //PickingPoint = null;
        _parent.Tool.SetCursor(EditingCursors.PickCursor);
    }

    internal void StopPick()
    {
        if (_pickRequest is not null)
        {
            Console.WriteLine("stop pick");
            _pickRequest = null;
            ActivePickTarget = null;
            //PickingPoint = null;
            _parent.Tool.SetCursor(null);
        }
    }

    internal GetDistanceViewModel(WizardViewModel parent)
    {
        _parent = parent;
    }

    internal void MouseMove(IPosition p)
    {
        if (_pickRequest is null)
        {
            //PickingPoint = null; // in case
            return;
        }
        
        var pt = QueryPoint(p);

        if (!ReferenceEquals(pt, _pickRequest.Result))
        {
            _pickRequest = _pickRequest with { Result = pt };
            _parent.Tool.RefreshMapDisplay();
        }
    }

    private PointFeature? QueryPoint(IPosition p)
    {
        ILength size = new Length(_parent.Tool.Store.Settings.PointHeight * 0.5);
        return _parent.Tool.Store.Model.Index.QueryClosest(p, size, SpatialType.Point) as PointFeature;
    }
    
    // Called when the user does a mouse click on the map (and the action does not relate
    // to map navigation)
    internal bool PickPoint(IPosition p)
    {
        if (_pickRequest is null)
            return false;

        if (TrySelect(p))
            _pickRequest.OnPick(_pickRequest);
        
        return false;
    }

    private bool TrySelect(IPosition p)
    {
        if (_pickRequest is null)
            return false;

        var pt = QueryPoint(p);
        if (pt is null)
            return false;

        if (_pickRequest.Target == PickTarget.FromPoint)
        {
            FromPoint = pt;
        }
        else if (_pickRequest.Target == PickTarget.Distance)
        {
            Distance = null;
            DistancePoint = pt;
        }

        return true;
    }

    internal PointFeature? PickingFromPoint => _pickRequest?.Target == PickTarget.FromPoint ? PickingPoint : null;
    internal PointFeature? PickingDistance => _pickRequest?.Target == PickTarget.Distance ? PickingPoint : null;

    partial void OnDistanceChanged(string? value)
    {
        Console.WriteLine("distance now: " + value);

        // Refresh the map display if the user previously defined the distance by
        // picking a point, but has now keyed-in a distance 
        if (value is not null && DistancePoint is not null)
        {
            DistancePoint = null;
            _parent.Tool.RefreshMapDisplay();
        }
    }
}