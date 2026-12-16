using Backsight.Map.Editor.Mapping;
using Backsight.Map.Editor.Windows;
using Backsight.Model;
using SkiaSharp;

namespace Backsight.Map.Editor.Tools;

internal class IntersectTwoDistancesTool : CommandTool
{
    private readonly IntersectTwoDistancesWindow _dialog;
    
    internal IntersectTwoDistancesTool(MapEditorViewModel viewModel)
        : base(viewModel, EditingActionId.DistIntersect)
    {
        _dialog = new IntersectTwoDistancesWindow(this);
    }

    internal override bool Run()
    {
        ViewModel.Show(_dialog);
        return true;
    }

    internal override bool MouseDown(IPosition p, MouseButton b)
    {
        var selectionChanged = _dialog.Model.MouseDown(p);

        if (selectionChanged)
            ViewModel.RefreshMapDisplay();

        return true;
    }

    internal override void MouseMove(IPosition p, MouseButton b)
    {
        _dialog.Model.MouseMove(p);
    }

    internal override void Escape()
    {
        _dialog.Model.EscapePick();
    }

    internal override void Render(MapCanvas canvas)
    {
        
        Render(canvas, _dialog.Model.Distance1, SKColors.Blue);
        Render(canvas, _dialog.Model.Distance2, SKColors.Aqua);
    }

    private void Render(MapCanvas canvas, GetDistanceViewModel distanceModel, SKColor pointColor)
    {
        var pointStyle = new PaintStyle
        {
            Color = pointColor,
            Style = SKPaintStyle.Fill
        };
        
        var from = distanceModel.FromPoint ?? distanceModel.PickingFromPoint;
        if (from is not null)
            canvas.DrawPoint(from, pointStyle with { Color = SKColors.Blue });

        var distance = distanceModel.DistancePoint ?? distanceModel.PickingDistance;
        if (distance is not null)
            canvas.DrawPoint(distance, pointStyle with { Color = SKColors.Aqua });
    }
    
}