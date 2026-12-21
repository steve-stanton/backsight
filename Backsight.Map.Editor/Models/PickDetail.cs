using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Media;
using Backsight.Model;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Backsight.Map.Editor.Models;

internal partial class PickDetail : ObservableObject
{
    private static readonly Avalonia.Media.Geometry PickIconGeometry = Avalonia.Media.Geometry.Parse(
        "M19,4H15a1,1,0,0,0,0,2h1.59L4.29,18.29a1,1,0,0,0,0,1.42,1,1,0,0,0,1.42,0L18,7.41V9a1,1,0,0,0,2,0V5A1,1,0,0,0,19,4Z");

    [ObservableProperty] private uint _changeCount;

    [ObservableProperty] private object? _displayHint;
    
    // Is this actually needed? 
    internal PickTarget Target { get; init; }
    internal Avalonia.Media.Color Color { get; init; }

    internal PointFeature? SelectedItem
    {
        get;
        set
        {
            field = value;
            UpdateDisplayHint();
            ChangeCount++;
        }
    }

    internal void Accept(PointFeature point)
    {
        Accepted = true;
        SelectedItem = point;
    }
    
    internal bool Accepted { get; set; }

    internal bool Activated { get; set; }
    
    internal string? Text
    {
        get;
        set
        {
            field = value;
            UpdateDisplayHint();
            ChangeCount++;
        }
    }

    void UpdateDisplayHint()
    {
        DisplayHint = GetDisplayHint();
    }

    partial void OnDisplayHintChanged(object? value)
    {
        Console.WriteLine("display hint changed");
    }

    // TODO: Return a PickState enum, then provide a converter to get the UI element
    // None
    // Picking
    // Done
    private object? GetDisplayHint()
    {
        // Return nothing if the user has keyed-in something
        if (!String.IsNullOrWhiteSpace(Text))
            return null;

        // Return a point marker if a point has already been selected (and accepted)
        if (SelectedItem is not null && Accepted)
            //return CreatePointMarker();
            return null;

        // Return nothing if some other field currently has focus
        /*
        if (!target.Equals(values[0]))
            return null;
*/
        // Return an icon like the cursor if the field has focus, but a point hasn't been selected
        return new PathIcon
        {
            Data = PickIconGeometry,
            Width = 16,
            Height = 16 
        };
    }

}