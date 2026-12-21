using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.VisualTree;

namespace Backsight.Map.Editor.Windows;

internal partial class GetDistancePage : UserControl
{
    public GetDistancePage()
    {
        InitializeComponent();
    }

    internal GetDistancePage(GetDistanceViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
        SetupFocusTracking(viewModel);
    }

    /// <summary>
    /// Initializes data entry for fields that can be defined by selecting something
    /// from the map display. 
    /// </summary>
    /// <param name="vm"></param>
    private void SetupFocusTracking(GetDistanceViewModel vm)
    {
        AddHandler(InputElement.GotFocusEvent, (sender, e) =>
        {
            if (e.Source is not TextBox tb)
                return;
            
            var po = FindPickObserver(tb.Name);

            if (po is null)
            {
                vm.StopPick();
            }
            else
            {
                // If we haven't previously focused on this field, figure out what
                // to do whenever the pick completes
                
                if (po.OnPicked is null)
                {
                    var next = FindControlByTabIndex(this, tb.TabIndex + 1);
                    
                    if (next is null)
                        po.OnPicked = () => { /* do nothing */ };
                    else
                        po.OnPicked = () => { next.Focus(); };
                }
                
                vm.StartPick(po);
            }
        });
    }

    /// <summary>
    /// Recursively searches the visual tree for a control with the given TabIndex.
    /// </summary>
    private Control? FindControlByTabIndex(Visual root, int tabIndex)
    {
        if (root is Control ctrl && ctrl.TabIndex == tabIndex)
            return ctrl;

        foreach (var child in root.GetVisualChildren())
        {
            var result = FindControlByTabIndex(child, tabIndex);
            if (result is not null)
                return result;
        }

        return null;
    }
    
    private PickObserver? FindPickObserver(string? fieldName)
    {
        if (fieldName is null)
            return null;
        
        if (Resources.TryGetValue(fieldName, out var resource))
            return resource as PickObserver;

        return null;
    }
}