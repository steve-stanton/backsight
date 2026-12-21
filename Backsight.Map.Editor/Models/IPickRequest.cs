using Backsight.Model;

namespace Backsight.Map.Editor.Models;

internal interface IPickRequest
{
    PickTarget Target { get; }
    PickState State { get; set; }
    
    /// <summary>
    /// The currently selected map feature (if any). 
    /// </summary>
    PointFeature? SelectedItem { get; set; }
}