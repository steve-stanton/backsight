namespace Backsight.Map.Editor.Models;

internal enum PickState
{
    /// <summary>
    /// Nothing currently needs to be selected from the map. 
    /// </summary>
    None = 0,
    
    /// <summary>
    /// Selection of a map feature has been initiated.
    /// </summary>
    Active,
    
    /// <summary>
    /// A map feature has been selected.
    /// </summary>
    Picked,
}
