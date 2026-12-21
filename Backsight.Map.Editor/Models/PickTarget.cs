namespace Backsight.Map.Editor.Models;

/// <summary>
/// Identifies the nature of a feature that needs to be selected from the map (for
/// inclusion in a <see cref="PickRequest"/>).
/// </summary>
internal enum PickTarget
{
    None = 0,
    FromPoint,
    Distance,
    Test
}