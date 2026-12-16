using System;
using Backsight.Map.Editor.Models;
using Backsight.Model;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Backsight.Map.Editor.Windows;

internal partial class GetDistanceViewModel : PageModel
{
    private readonly WizardViewModel _parent;

    [ObservableProperty] private PointFeature? _fromPoint;
    
    /// <summary>
    /// The selected point feature for the distance measurement (null if distance was keyed in).
    /// </summary>
    [ObservableProperty] private PointFeature? _distancePoint;

    /// <summary>
    /// The keyed-in distance observation (null if an offset point was picked from the map).
    /// </summary>
    [ObservableProperty]
    private string? _distance;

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
    [ObservableProperty]
    private PointFeature? _pickingPoint;

    internal void StartPick(PickRequest request)
    {
        Console.WriteLine("start pick: " + request.Target);
        _pickRequest = request;
        ActivePickTarget = request.Target;
        PickingPoint = null;
        _parent.Tool.SetCursor(EditingCursors.PickCursor);
    }

    internal void StopPick()
    {
        if (_pickRequest is not null)
        {
            // If we've been entering the distance field via the keyboard, continue to allow it if
            // the user re-focuses
            //if (_pickRequest.Target == PickTarget.Distance)
            //    EnterDistance = Distance is not null;

            Console.WriteLine("stop pick");
            _pickRequest = null;
            ActivePickTarget = null;
            PickingPoint = null;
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
            PickingPoint = null; // in case
            return;
        }
        
        var pt = QueryPoint(p);

        if (!ReferenceEquals(pt, PickingPoint))
        {
            PickingPoint = pt;
            _parent.Tool.RefreshMapDisplay();
        }
    }

    private PointFeature? QueryPoint(IPosition p)
    {
        ILength size = new Length(_parent.Tool.Store.Settings.PointHeight * 0.5);
        return _parent.Tool.Store.Model.Index.QueryClosest(p, size, SpatialType.Point) as PointFeature;
    }

    internal void EscapePick()
    {
        // Allow data entry if the distance field currently has the focus
        if (_pickRequest?.Target == PickTarget.Distance)
        {
            StopPick();
            //EnterDistance = true;
        }
    }
    
    // Called when the user does a mouse click on the map
    internal bool PickPoint(IPosition p)
    {
        // Do nothing if the pick request relates to the distance, but the user has elected to
        // key in the value (the user may be doing some map navigation)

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
    //internal PointFeature? DistancePoint => _distancePoint;

    /*
    partial void OnPickDistanceChanged(bool value)
    {
        Distance = null;
        
        // If the user is currently focused on the distance field, ensure the map cursor
        // reflects whether we are now picking or not 
        //if (_pickRequest?.Target == PickTarget.Distance)
        _parent.Tool.SetCursor(value ? EditingCursors.PickCursor : null);
        
        // If the user doesn't want to pick, we should focus on the distance textbox
    }
*/
    partial void OnDistanceChanged(string? value)
    {
        Console.WriteLine("distance now: " + value);
        DistancePoint = null;
    }

    [RelayCommand]
    private void Pick(PickTarget target)
    {
        Console.WriteLine("pick " + target);

        // TODO: Cancel any outstanding pick request

        if (target == PickTarget.Distance)
        {
            Distance = null;
            _pickRequest = new PickRequest(PickTarget.Distance, OnPick);
            ActivePickTarget = target;
            PickingPoint = null;
        }
    }

    private void OnPick(PickRequest request)
    {
        if (ReferenceEquals(request, _pickRequest))
        {
            _pickRequest = null;
            ActivePickTarget = null;
            PickingPoint = null;
        }
    }
}