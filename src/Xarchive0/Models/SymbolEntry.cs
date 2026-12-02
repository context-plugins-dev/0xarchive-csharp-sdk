using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Xarchive0.Models;

/// <summary>
/// Public market symbol entry.
/// </summary>
public record SymbolEntry
{
    [JsonPropertyName("symbol")]
    public required string Symbol { get; init; }

    /// <summary>
    /// Venue-family key.
    /// </summary>
    [JsonPropertyName("exchange")]
    public required string Exchange { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("coverage_from")]
    public DateTimeOffset? CoverageFrom { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("coverage_to")]
    public DateTimeOffset? CoverageTo { get; init; }

    [JsonPropertyName("data_types")]
    public required IReadOnlyList<string> DataTypes { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("coverage_by_type")]
    public IReadOnlyDictionary<string, DateTimeOffset>? CoverageByType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("size_per_day")]
    public IReadOnlyDictionary<string, double>? SizePerDay { get; init; }

    /// <summary>
    /// HIP-4 slug when available.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("slug")]
    public string? Slug { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("outcome_pair")]
    [MinLength(2)]
    [MaxLength(2)]
    public IReadOnlyList<string>? OutcomePair { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("display_title")]
    public string? DisplayTitle { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("is_settled")]
    public bool? IsSettled { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("is_active")]
    public bool? IsActive { get; init; }
}
