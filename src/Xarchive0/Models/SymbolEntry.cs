using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Xarchive0.Core.Extensions;

namespace Xarchive0.Models;

/// <summary>
/// Public market symbol entry.
/// </summary>
public record SymbolEntry
{
    [JsonPropertyName("symbol")]
    public required string Symbol
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Venue-family key. The <c>exchange</c> filter of <c>/v1/symbols</c> takes the same values.
    /// </summary>
    [JsonPropertyName("exchange")]
    public required string Exchange
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("coverage_from")]
    public DateTimeOffset? CoverageFrom { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("coverage_to")]
    public DateTimeOffset? CoverageTo { get; init; }

    [JsonPropertyName("data_types")]
    public required IReadOnlyList<string> DataTypes
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("coverage_by_type")]
    public IReadOnlyDictionary<string, DateTimeOffset>? CoverageByType
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("size_per_day")]
    public IReadOnlyDictionary<string, double>? SizePerDay
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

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

    public virtual bool Equals(SymbolEntry? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Symbol.ValueEquals(other.Symbol)
            && Exchange.ValueEquals(other.Exchange)
            && CoverageFrom.ValueEquals(other.CoverageFrom)
            && CoverageTo.ValueEquals(other.CoverageTo)
            && DataTypes.ValueEquals(other.DataTypes)
            && CoverageByType.ValueEquals(other.CoverageByType)
            && SizePerDay.ValueEquals(other.SizePerDay)
            && Slug.ValueEquals(other.Slug)
            && OutcomePair.ValueEquals(other.OutcomePair)
            && DisplayTitle.ValueEquals(other.DisplayTitle)
            && IsSettled.ValueEquals(other.IsSettled)
            && IsActive.ValueEquals(other.IsActive);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Symbol);
        hash.AddValue(Exchange);
        hash.AddValue(CoverageFrom);
        hash.AddValue(CoverageTo);
        hash.AddValue(DataTypes);
        hash.AddValue(CoverageByType);
        hash.AddValue(SizePerDay);
        hash.AddValue(Slug);
        hash.AddValue(OutcomePair);
        hash.AddValue(DisplayTitle);
        hash.AddValue(IsSettled);
        hash.AddValue(IsActive);

        return hash.ToHashCode();
    }
}
