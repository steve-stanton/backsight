using System;
using Backsight.Model;

namespace Backsight.Map.Editor.Models;

/// <summary>
/// Request to initiate selection of a map feature.
/// </summary>
/// <param name="Target">Identifier for the thing that needs to be selected.</param>
/// <param name="OnPick">The action to be performed when the selection has been made.</param>
/// <param name="Result">The current choice (if any).</param>
/// <param name="OnEmptyPick">Optional action to be performed when the user makes an attempt to
/// select something, but a map feature is not found.</param>
internal record PickRequest(
    PickTarget Target,
    Action<PickRequest> OnPick,
    PointFeature? Result = null,
    Action<PickRequest>? OnEmptyPick = null);