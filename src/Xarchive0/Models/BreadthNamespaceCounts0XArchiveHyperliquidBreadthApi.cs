using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Xarchive0.Core.Extensions;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

/// <summary>
/// Per-namespace count breakdowns for the shared core and HIP-3 breadth shape. Core perpetual responses always return empty maps. HIP-3 responses use builder namespace keys where counts are nonzero, so an individual map may be empty.
/// </summary>
public record BreadthNamespaceCounts0XArchiveHyperliquidBreadthApi
{
    /// <summary>
    /// Eligible instrument counts by builder namespace for HIP-3; always empty for core perpetuals.
    /// </summary>
    [JsonPropertyName("eligible")]
    public required IReadOnlyDictionary<string, int> Eligible
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    /// <summary>
    /// Above-VWAP instrument counts by builder namespace for HIP-3; always empty for core perpetuals.
    /// </summary>
    [JsonPropertyName("above")]
    public required IReadOnlyDictionary<string, int> Above
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    /// <summary>
    /// At-VWAP instrument counts by builder namespace for HIP-3; always empty for core perpetuals.
    /// </summary>
    [JsonPropertyName("at")]
    public required IReadOnlyDictionary<string, int> At
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    /// <summary>
    /// Below-VWAP instrument counts by builder namespace for HIP-3; always empty for core perpetuals.
    /// </summary>
    [JsonPropertyName("below")]
    public required IReadOnlyDictionary<string, int> Below
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BreadthNamespaceCounts0XArchiveHyperliquidBreadthApi? other)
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
