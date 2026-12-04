using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

/// <summary>
/// The smallest occurrence this type reports at all, below which nothing is detected. Null when the type has no floor.
/// </summary>
public record CostFloor
{
    /// <summary>
    /// Metric the floor applies to.
    /// </summary>
    [JsonPropertyName("metric")]
    public required string Metric
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Lowest value still reported.
    /// </summary>
    [JsonPropertyName("min")]
    public required double Min { get; init; }

    /// <summary>
    /// Unit of <c>min</c> when it is not the metric's own unit.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("unit")]
    public string? Unit { get; init; }

    /// <summary>
    /// How the floor applies, when it needs saying.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("note")]
    public string? Note { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
