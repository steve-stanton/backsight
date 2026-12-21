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
    internal PointFeature? FromPoint { get; private set; }
    
    /// <summary>
    /// The point feature on the circumference of the distance circle (null if <see cref="Distance"/> has been defined).
    /// </summary>
    internal PointFeature? DistancePoint { get; private set; }

    /// <summary>
    /// The keyed-in distance observation (null if <see cref="DistancePoint"/> has been defined).
    /// </summary>
    [ObservableProperty]
    private string? _distance;

    /// <summary>
    /// The data entry field that currently has focus, and which can be filled in by
    /// picking something from the map.
    /// </summary>
    private IPickRequest? _pickRequest;

    internal PickHandler? PickHandler { get; private set; }
    
    private Action<PointFeature?> GetSelectAction(PickTarget target)
    {
        return target switch
        {
            PickTarget.FromPoint => (p) => { FromPoint = p; },
            PickTarget.Distance => (p) => { DistancePoint = p; },
            _ => throw new NotSupportedException(target.ToString())
        };
    }
    
    /// <summary>
    /// Performs initialization to allow data entry via a selection from the map. 
    /// </summary>
    /// <param name="request">The request that identifies the data entry field that
    /// currently has the input focus.</param>
    internal void StartPick(IPickRequest request)
    {
        PickHandler?.Stop();
        
        bool hasText = request.Target == PickTarget.Distance && !String.IsNullOrWhiteSpace(Distance);
        
        PickHandler = new PickHandler(
            _parent.Tool,
            request,
            GetSelectedPoint(request.Target),
            !hasText,
            GetSelectAction(request.Target));

        
        // Deactivate any previous pick... but what if you've already picked something and a further pick
        // has been started by virtue of re-selecting the previous field. We should only clear when
        // the user actually picks something else.
        /*
        if (_pickRequest is not null && _pickRequest.State != PickState.Picked)
        {
            _pickRequest.SelectedItem = null;
            _pickRequest.State = PickState.None;
        }
        */
        StopPick();
        
        
        
        Console.WriteLine("start pick: " + request.Target);
        
        // Ensure the map display gets refreshed in a situation where a previously selected point
        // is being picked again
        var needRefresh = ClearSelectedPoint(request.Target);
        
        _pickRequest = request;
        ActivatePick();
        
        if (needRefresh)
            _parent.Tool.RefreshMapDisplay();
    }

    private void ActivatePick()
    {
        if (_pickRequest is not null)
        {
            _pickRequest.State = PickState.Active;
            _parent.Tool.SetCursor(EditingCursors.PickCursor);
        }
    }

    private void DeactivatePick()
    {
        if (_pickRequest is not null)
        {
            _pickRequest.State = PickState.None;
            _pickRequest.SelectedItem = null;
        }
            
        _parent.Tool.SetCursor(null);
    }

    private PointFeature? GetSelectedPoint(PickTarget target)
    {
        return target switch
        {
            PickTarget.FromPoint => FromPoint,
            PickTarget.Distance => DistancePoint,
            _ => null
        };
    }

    private bool ClearSelectedPoint(PickTarget target)
    {
        var p = GetSelectedPoint(target);
        if (p is null)
            return false;
        
        if (target == PickTarget.FromPoint)
            FromPoint = null;
        else if (target == PickTarget.Distance)
            DistancePoint = null;

        return true;
    }

    /// <summary>
    /// Concludes the pick handling that was initialized via a prior call to <see cref="StartPick"/>.
    /// </summary>
    internal void StopPick()
    {
        if (_pickRequest is null)
            return;

        // If a map selection has not been made, but something was previously select, make sure the
        // pick state reflects that (this ensures that the correct hint gets displayed by the view)
        if (_pickRequest.State == PickState.Active && GetSelectedPoint(_pickRequest.Target) is not null)
            _pickRequest.State = PickState.Picked;

        _pickRequest = null;
        _parent.Tool.SetCursor(null);
    }

    internal GetDistanceViewModel(WizardViewModel parent)
    {
        _parent = parent;
    }

    internal void MouseMove(IPosition p)
    {
        if (_pickRequest is null)
            return;
        
        var pt = QueryPoint(p);

        if (!ReferenceEquals(pt, _pickRequest.SelectedItem))
        {
            _pickRequest.SelectedItem = pt;
            _parent.Tool.RefreshMapDisplay();
        }
    }

    private PointFeature? QueryPoint(IPosition p)
    {
        ILength size = new Length(_parent.Tool.Store.Settings.PointHeight * 0.5);
        return _parent.Tool.Store.Model.Index.QueryClosest(p, size, SpatialType.Point) as PointFeature;
    }
    
    // Called when the user does a mouse click on the map (and the action does not relate 0to map navigation)
    internal bool PickPoint(IPosition p)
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

        _pickRequest.SelectedItem = pt;
        _pickRequest.State = PickState.Picked;

        return true;
    }

    internal PointFeature? PickingFromPoint => _pickRequest?.Target == PickTarget.FromPoint ? PickingPoint : null;
    internal PointFeature? PickingDistance => _pickRequest?.Target == PickTarget.Distance ? PickingPoint : null;
    private PointFeature? PickingPoint => _pickRequest?.SelectedItem;

    partial void OnDistanceChanged(string? value)
    {
        if (String.IsNullOrWhiteSpace(value))
        {
            // Ensure the picker gets turned back on
            if (_pickRequest?.Target == PickTarget.Distance)
                ActivatePick();
        }
        else
        {
            // Disable picking (and clear anything previously selected)
            if (_pickRequest?.Target == PickTarget.Distance) // I expect it should be
                DeactivatePick();
            
            // Refresh the map display if the user previously defined the distance by
            // picking a point, but has now keyed-in a distance 
            if (DistancePoint is not null)
            {
                DistancePoint = null;
                _parent.Tool.RefreshMapDisplay();
            }
        }
    }
}