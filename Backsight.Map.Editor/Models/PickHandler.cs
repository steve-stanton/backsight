using System;
using Backsight.Map.Editor.Tools;
using Backsight.Model;

namespace Backsight.Map.Editor.Models;

/// <summary>
/// Handler for an active pick request (allowing data entry by selecting something from the map display).
/// </summary>
/// <remarks>
/// An instance of this class should be created each time focus arrives in a field that
/// supports specification of a map feature. This frequently involves a <c>TextBox</c> that may
/// also accept text as an alternative. Any data entry dialog that allows for entry of text needs to
/// notify the pick handler whenever that text changes, by making a call to <see cref="EnteredTextChanged"/>.
/// </remarks>
internal class PickHandler
{
    private CommandTool Tool { get; }
    private IPickRequest Request { get; }
    private Action<PointFeature?> SelectAction { get; }
    
    /// <summary>
    /// The map feature that has been picked.
    /// </summary>
    /// <remarks>
    /// When a new PickHandler is created, this may refer to a feature that was selected via a previous
    /// pick request. This will only be changed if:
    /// <list type="bullet">
    /// <item>The user makes a new selection (at that time, the handler is not expected to make any further change).</item>
    /// <item>The user clicks in empty space. Any previous selection will be discarded.</item>
    /// <item>The user starts to specify the field by entering text. Any previous selection will be discarded.</item>
    /// </list>
    /// </remarks>
    private PointFeature? SelectedItem { get; set; }

    /// <summary>
    /// Any map feature located at the current mouse position. 
    /// </summary>
    internal PointFeature? HoverItem { get; private set; }

    /// <summary>
    /// Is picking currently enabled? 
    /// </summary>
    /// <remarks>
    /// Certain data entry fields will accept input either by selecting something from the map, or
    /// by entering some text (e.g. a new circle can be created by picking the center point, together
    /// with a point on the circumference - but you can also type in the actual radius). A pick request
    /// needs to be disabled if some sort of text has been provided, but it may need to be re-enabled
    /// if that text is subsequently cleared. 
    /// </remarks>
    private bool Enabled
    {
        get;
        set
        {
            field = value;
            HoverItem = null;

            // Display appropriate data entry hints (any point selected via a previous pick is irrelevant
            // while the pick request remains active)

            if (value)
            {
                Request.State = PickState.Active;
                Tool.SetCursor(EditingCursors.PickCursor);
            }
            else
            {
                // Discard any previous selection (it will NOT come back if the user subsequently clears the text)
                ClearSelection();
                
                Request.State = PickState.None;
                Tool.SetCursor(null);
            }

            // Ensure the map display reflects all the above
            Tool.RefreshMapDisplay();
        }
    }

    /// <summary>
    /// Initializes a new instance of <see cref="PickHandler"/> for a new pick request.
    /// </summary>
    /// <param name="tool">The data entry tool that is driving the pick request.</param>
    /// <param name="request">The pick request (specifying the target type).</param>
    /// <param name="selectedItem">The map feature (if any) that was previously selected for the request target
    /// (specify null if <paramref name="enteredText"/> has a defined value).</param>
    /// <param name="selectAction">The action the caller should take when a map feature gets selected.
    /// This is normally just a matter of assigning the property that corresponds to the request target.</param>
    /// <param name="enteredText">Any text that has been entered in place of a map feature
    /// (specify null if <paramref name="selectedItem"/> has a defined value).</param>
    internal PickHandler(
        CommandTool tool,
        IPickRequest request,
        PointFeature? selectedItem,
        Action<PointFeature?> selectAction,
        string? enteredText)
    {
        Tool = tool;
        Request = request;
        SelectedItem = selectedItem;
        SelectAction = selectAction;
        Enabled = String.IsNullOrWhiteSpace(enteredText); // also sets Request.State and map cursor
    }

    /// <summary>
    /// The meaning of the field that the pick request relates to.
    /// </summary>
    internal PickTarget Target => Request.Target;

    /// <summary>
    /// Updates pick state when any text associated with the pick request had been changed.
    /// </summary>
    /// <param name="text">The text (if any).</param>
    internal void EnteredTextChanged(string? text)
    {
        // Enable only if the text is undefined
        Enabled = String.IsNullOrWhiteSpace(text);
    }

    /// <summary>
    /// Clears any map selection that was made via a previous pick request.
    /// </summary>
    private void ClearSelection()
    {
        if (SelectedItem is not null)
        {
            SelectedItem = null;
            SelectAction.Invoke(null);
        }
    }

    /// <summary>
    /// Attempts to select a map feature at a specific location.
    /// </summary>
    /// <param name="p">The search position.</param>
    /// <returns>True if something was selected (this should conclude the pick request).
    /// False if nothing was found at the specified position (any previous selection gets discarded).</returns>
    internal bool PickPoint(IPosition p)
    {
        if (!Enabled)
            return false;
        
        var pt = QueryPoint(p);
        if (pt is null)
        {
            ClearSelection();
            return false;
        }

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
        // If nothing has been selected during this pick (and nothing was previously selected),
        // ensure that any data entry hint has been cleared

        if (Request.State != PickState.Picked)
            Request.State = SelectedItem is null ? PickState.None : PickState.Picked;
    }
}