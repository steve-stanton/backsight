using System;
using System.Collections.Generic;
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Data.Converters;
using Avalonia.Media;
using Backsight.Map.Editor.Models;
using Backsight.Model;

namespace Backsight.Map.Editor.Converters;

/// <summary>
/// Converter to return the icon (if any) that should be displayed for a data
/// entry field that may be defined by picking something from the map display.
/// <para/>
/// The result will typically be bound to <see cref="TextBox.InnerLeftContent"/>.
/// </summary>
public class PickFieldContentConverter : IMultiValueConverter
{
    private static readonly Avalonia.Media.Geometry PickIconGeometry = Avalonia.Media.Geometry.Parse(
        "M19,4H15a1,1,0,0,0,0,2h1.59L4.29,18.29a1,1,0,0,0,0,1.42,1,1,0,0,0,1.42,0L18,7.41V9a1,1,0,0,0,2,0V5A1,1,0,0,0,19,4Z");

    public static readonly PickFieldContentConverter Instance = new();

    /// <summary>
    /// Obtains the icon (if any) to be displayed.
    /// </summary>
    /// <param name="values">Three (possibly four) values governing the result:
    /// <list type="bullet">
    /// <item>The <see cref="PickTarget"/> that identifies the data entry field that currently has focus.</item>
    /// <item>The associated <see cref="PointFeature"/> (if any) that may have been selected.</item>
    /// <item>The <see cref="Avalonia.Media.IBrush"/> that should be used to fill in a rectangular
    /// icon representing a selected point.</item>
    /// <item>(Optional) Any text that has been provided (a defined value overrides the requirement to
    /// pick a point). This should be provided if the data entry field is not readonly.</item>
    /// </list>
    /// </param>
    /// <param name="targetType"></param>
    /// <param name="parameter">The <see cref="PickTarget"/> that identifies the data entry field that
    /// this conversion relates to.</param>
    /// <param name="culture">Not used.</param>
    /// <returns>The content to be displayed (null if nothing needs to be rendered).</returns>
    public object? Convert(
        IList<object?> values,
        Type targetType,
        object? parameter,
        CultureInfo culture)
    {
        if (values.Count < 3 || parameter is not PickTarget target || target == PickTarget.None ||
            values[2] is not IBrush markerBrush)
            return null;

        // Return nothing if the user has keyed-in something
        if (values.Count > 3 && values[3] is string { Length: > 0 })
            return null;

        // Return a point marker if a point has already been selected
        if (values[1] is PointFeature)
            return CreatePointMarker(markerBrush);

        // Return nothing if some other field currently has focus
        if (!target.Equals(values[0]))
            return null;

        // Return an icon like the cursor if the field has focus, but a point hasn't been selected
        return new PathIcon
        {
            Data = PickIconGeometry,
            Width = 16,
            Height = 16 
        };
    }

    private static Rectangle CreatePointMarker(IBrush markerBrush)
    {
        return new Rectangle
        {
            Width = 10,
            Height = 10,
            Fill = markerBrush,
            Margin = new Thickness(6)
        };
    }
}