using System;
using Backsight.Map.Editor.Tools;
using Backsight.Model;

namespace Backsight.Map.Editor.Models;

/// <summary>
/// Handler for an active pick request (allowing data entry by selecting something from the map display).
/// </summary>
internal class PickHandler
{
    private CommandTool Tool { get; }
    private IPickRequest Request { get; }
    private Action<PointFeature?> SelectAction { get; }

    internal PointFeature? SelectedItem { get; set; }

    private bool HasText { get; set; }
    internal PointFeature? HoverItem { get; private set; }

    internal bool Enabled
    {
        get => !HasText;
        set
        {
            field = value;
            HoverItem = null;
            
            if (value)
                Request.State = PickState.Active;
            else
                Request.State = PickState.None;
        }
    }
    
    internal PickHandler(
        CommandTool tool,
        IPickRequest request,
        PointFeature? selectedItem,
        bool enable,
        Action<PointFeature?> selectAction)
    {
        Tool = tool;
        Request = request;
        SelectedItem = selectedItem;
        Enabled = enable;
        SelectAction = selectAction;
    }

    internal bool PickPoint(IPosition p)
    {
        if (!Enabled)
            return false;
        
        var pt = QueryPoint(p);
        if (pt is null)
            return false;

        SelectedItem = pt;
        HoverItem = null;
        SelectAction.Invoke(pt);
        Request.State = PickState.Picked;

        return true;
    }

    internal void MouseMove(IPosition p)
    {
        if (!Enabled)
            return;
        
        var pt = QueryPoint(p);

        if (!ReferenceEquals(pt, HoverItem))
        {
            HoverItem = pt;
            Tool.RefreshMapDisplay();
        }
    }

    private PointFeature? QueryPoint(IPosition p)
    {
        ILength size = new Length(Tool.Store.Settings.PointHeight * 0.5);
        return Tool.Store.Model.Index.QueryClosest(p, size, SpatialType.Point) as PointFeature;
    }
   
    /// <summary>
    /// Concludes pick handling (to be called when focus on the pick field has been lost).
    /// </summary>
    internal void Stop()
    {
        // If nothing has been selected, ensure that any data entry hint has been cleared
        if (Request.State != PickState.Picked)
            Request.State = PickState.None;
    }
}