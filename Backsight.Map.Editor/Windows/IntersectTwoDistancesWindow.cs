using Backsight.Map.Editor.Tools;

namespace Backsight.Map.Editor.Windows;

internal class IntersectTwoDistancesWindow : WizardWindow
{
    internal IntersectTwoDistancesWindow(CommandTool tool) :
        base(new IntersectTwoDistancesViewModel(tool))
    {
        Title = "Intersect Two Distances";
        Pages.Add(new GetDistancePage(Model.Distance1));
        Pages.Add(new GetDistancePage(Model.Distance2));
    }
    
    internal IntersectTwoDistancesViewModel Model => (IntersectTwoDistancesViewModel)ViewModel;

}