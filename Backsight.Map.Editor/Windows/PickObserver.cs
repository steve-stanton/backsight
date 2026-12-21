using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Media;
using Backsight.Map.Editor.Models;
using Backsight.Model;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Backsight.Map.Editor.Windows;

internal partial class PickObserver : ObservableObject, IPickRequest
{
    public PickTarget Target { get; init; }
    public PointFeature? SelectedItem { get; set; }
    internal Color Color { private get; init; }
    internal Action? OnPicked { get; set; }

    [ObservableProperty] private PickState _state = PickState.None;
    [ObservableProperty] private object? _hint;

    partial void OnStateChanged(PickState value)
    {
        Hint = value switch
        {
            PickState.Active => CreatePathIcon(),
            PickState.Picked => CreateRectangle(Color),
            _ => null
        };
        
        if (value == PickState.Picked && OnPicked is not null)
            OnPicked();
    }

    private static PathIcon CreatePathIcon()
    {
        var iconGeometry = Avalonia.Media.Geometry.Parse(
            "M19,4H15a1,1,0,0,0,0,2h1.59L4.29,18.29a1,1,0,0,0,0,1.42,1,1,0,0,0,1.42,0L18,7.41V9a1,1,0,0,0,2,0V5A1,1,0,0,0,19,4Z");

        return new PathIcon
        {
            Data = iconGeometry,
            Width = 16,
            Height = 16 
        };
    }

    private static Rectangle CreateRectangle(Color color)
    {
        return new Rectangle
        {
            Width = 10,
            Height = 10,
            Fill = new SolidColorBrush(color),
            Margin = new Thickness(6)
        };
    }    
}