using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Xarchive0.Core.Extensions;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

/// <summary>
/// Currently pending stop-loss and take-profit trigger orders grouped into price buckets around the current mid/mark price. Voluntary trigger orders, not projected forced liquidations.
/// </summary>
public record TriggerLevelsData
{
    /// <summary>
    /// Current mid/mark price, center of the requested range.
    /// </summary>
    [JsonPropertyName("mid_price")]
    public required double MidPrice { get; init; }

    /// <summary>
    /// UTC RFC3339 server time the pending-trigger state was read. The map is current-state; use this to detect staleness.
    /// </summary>
    [JsonPropertyName("as_of")]
    public required string AsOf
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Total pending bid size across the returned window.
    /// </summary>
    [JsonPropertyName("total_bid_size")]
    public required double TotalBidSize { get; init; }

    /// <summary>
    /// Total pending ask size across the returned window.
    /// </summary>
    [JsonPropertyName("total_ask_size")]
    public required double TotalAskSize { get; init; }

    [JsonPropertyName("levels")]
    public required IReadOnlyList<TriggerLevel> Levels
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TriggerLevelsData? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return MidPrice.ValueEquals(other.MidPrice)
            && AsOf.ValueEquals(other.AsOf)
            && TotalBidSize.ValueEquals(other.TotalBidSize)
            && TotalAskSize.ValueEquals(other.TotalAskSize)
            && Levels.ValueEquals(other.Levels)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(MidPrice);
        hash.AddValue(AsOf);
        hash.AddValue(TotalBidSize);
        hash.AddValue(TotalAskSize);
        hash.AddValue(Levels);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
