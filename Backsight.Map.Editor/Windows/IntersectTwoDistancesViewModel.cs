using Backsight.Map.Editor.Tools;

namespace Backsight.Map.Editor.Windows;

internal class IntersectTwoDistancesViewModel : WizardViewModel
{
    internal GetDistanceViewModel Distance1 { get; }
    internal GetDistanceViewModel Distance2 { get; }

    internal IntersectTwoDistancesViewModel(CommandTool tool) : base(tool)
    {
        Distance1 = new GetDistanceViewModel(this);
        Distance2 = new GetDistanceViewModel(this);
    }

    internal bool MouseDown(IPosition p)
    {
        var distancePage = GetCurrentDistancePage();
        if (distancePage?.PickHandler is null)
            return false;

        return distancePage.PickHandler.PickPoint(p);
    }

    internal void MouseMove(IPosition p)
    {
        GetCurrentDistancePage()?.PickHandler?.MouseMove(p);
    }

    private GetDistanceViewModel? GetCurrentDistancePage()
    {
        return CurrentPageIndex switch
        {
            0 => Distance1,
            1 => Distance2,
            _ => null
        };
    }
}