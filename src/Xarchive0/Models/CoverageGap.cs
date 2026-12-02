using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

/// <summary>
/// A gap in data coverage
/// </summary>
public record CoverageGap
{
    /// <summary>
    /// Start of gap (last data before gap)
    /// </summary>
    [JsonPropertyName("start")]
    public required DateTimeOffset Start { get; init; }

    /// <summary>
    /// End of gap (first data after gap)
    /// </summary>
    [JsonPropertyName("end")]
    public required DateTimeOffset End { get; init; }

    /// <summary>
    /// Gap duration in minutes
    /// </summary>
    [JsonPropertyName("duration_minutes")]
    public required int DurationMinutes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
