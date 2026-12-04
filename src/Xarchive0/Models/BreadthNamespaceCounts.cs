using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Xarchive0.Core.Extensions;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

/// <summary>
/// Per-builder-namespace count breakdowns keyed by namespace.
/// </summary>
public record BreadthNamespaceCounts
{
    /// <summary>
    /// Eligible instrument counts by builder namespace.
    /// </summary>
    [JsonPropertyName("eligible")]
    public required IReadOnlyDictionary<string, int> Eligible
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    /// <summary>
    /// Above-VWAP counts by builder namespace.
    /// </summary>
    [JsonPropertyName("above")]
    public required IReadOnlyDictionary<string, int> Above
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    /// <summary>
    /// At-VWAP counts by builder namespace.
    /// </summary>
    [JsonPropertyName("at")]
    public required IReadOnlyDictionary<string, int> At
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    /// <summary>
    /// Below-VWAP counts by builder namespace.
    /// </summary>
    [JsonPropertyName("below")]
    public required IReadOnlyDictionary<string, int> Below
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BreadthNamespaceCounts? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Eligible.ValueEquals(other.Eligible)
            && Above.ValueEquals(other.Above)
            && At.ValueEquals(other.At)
            && Below.ValueEquals(other.Below)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Eligible);
        hash.AddValue(Above);
        hash.AddValue(At);
        hash.AddValue(Below);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
