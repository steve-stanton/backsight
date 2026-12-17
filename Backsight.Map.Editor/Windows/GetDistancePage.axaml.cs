using Avalonia.Controls;
using Avalonia.Input;
using Backsight.Map.Editor.Models;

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
            if (ReferenceEquals(e.Source, FromPointField))
                vm.StartPick(new PickRequest(PickTarget.FromPoint, OnPick));
            else if (ReferenceEquals(e.Source, DistanceField))
                vm.StartPick(new PickRequest(PickTarget.Distance, OnPick));
            else
                vm.StopPick();
        });
    }

    /// <summary>
    /// Action to be performed once the user has selected a point.
    /// </summary>
    /// <param name="request">Details for the data entry field.</param>
    private void OnPick(PickRequest request)
    {
        // Focusing on a different field will lead to the handler setup via SetupFocusTracking
        if (request.Target == PickTarget.FromPoint)
            DistanceField.Focus();
    }
}