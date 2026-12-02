using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

/// <summary>
/// Coverage for a symbol and data type
/// </summary>
public record SymbolDataTypeCoverage
{
    [JsonPropertyName("earliest")]
    public required DateTimeOffset Earliest { get; init; }

    [JsonPropertyName("latest")]
    public required DateTimeOffset Latest { get; init; }

    [JsonPropertyName("total_records")]
    public required long TotalRecords { get; init; }

    /// <summary>
    /// 24-hour completeness percentage (0-100)
    /// </summary>
    [JsonPropertyName("completeness")]
    public required double Completeness { get; init; }

    /// <summary>
    /// Historical coverage percentage (0-100) based on hours with data / total hours in range
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("historical_coverage")]
    public double? HistoricalCoverage { get; init; }

    /// <summary>
    /// Detected data gaps within the requested time window
    /// </summary>
    [JsonPropertyName("gaps")]
    public required IReadOnlyList<CoverageGap> Gaps { get; init; }

    /// <summary>
    /// Empirical data cadence measurement (present when sufficient data exists)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cadence")]
    public DataCadence? Cadence { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
