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
    /// Handler for the data entry field that currently has focus (and which can be filled in by
    /// picking something from the map).
    /// </summary>
    internal PickHandler? PickHandler { get; private set; }
    
    /// <summary>
    /// Gets the action that will assign the property for a field that supports data entru
    /// by picking something from the map.
    /// </summary>
    /// <param name="target">The meaning of the field.</param>
    /// <returns>The action that will assign the selected map feature to the associated data entry property.</returns>
    /// <exception cref="NotSupportedException">The specified target is not associated with a data entry property.</exception>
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
        
        PickHandler = new PickHandler(
            _parent.Tool,
            request,
            GetSelectedPoint(request.Target),
            GetSelectAction(request.Target),
            GetEnteredText(request.Target));
    }

    internal void StopPick()
    {
        PickHandler?.Stop();
        PickHandler = null;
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

    private string? GetEnteredText(PickTarget target)
    {
        if (target == PickTarget.Distance)
            return Distance;

        return null;
    }

    internal GetDistanceViewModel(WizardViewModel parent)
    {
        _parent = parent;
    }

    internal PointFeature? PickingFromPoint => GetHoverItem(PickTarget.FromPoint);
    internal PointFeature? PickingDistance => GetHoverItem(PickTarget.Distance);

    private PointFeature? GetHoverItem(PickTarget target)
    {
        return PickHandler?.Target == target ? PickHandler.HoverItem : null; 
    }

    partial void OnDistanceChanged(string? value)
    {
        PickHandler?.EnteredTextChanged(value);
    }
}