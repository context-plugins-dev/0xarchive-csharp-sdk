using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Xarchive0.Core.Extensions;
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
    public required IReadOnlyList<CoverageGap> Gaps
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Empirical data cadence measurement (present when sufficient data exists)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cadence")]
    public DataCadence? Cadence { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SymbolDataTypeCoverage? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Earliest.ValueEquals(other.Earliest)
            && Latest.ValueEquals(other.Latest)
            && TotalRecords.ValueEquals(other.TotalRecords)
            && Completeness.ValueEquals(other.Completeness)
            && HistoricalCoverage.ValueEquals(other.HistoricalCoverage)
            && Gaps.ValueEquals(other.Gaps)
            && Cadence.ValueEquals(other.Cadence)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Earliest);
        hash.AddValue(Latest);
        hash.AddValue(TotalRecords);
        hash.AddValue(Completeness);
        hash.AddValue(HistoricalCoverage);
        hash.AddValue(Gaps);
        hash.AddValue(Cadence);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
