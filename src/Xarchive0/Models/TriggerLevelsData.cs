using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Xarchive0.Core.Extensions;
using Xarchive0.Core.Models;
using Xarchive0.Core.Validation.Attributes;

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
    /// Block time (UTC, RFC 3339 with milliseconds) of the newest trigger-order event the map reflects. A cached answer keeps the time of the data it was built from; an answer served while the live trigger book re-syncs also carries <c>meta.stale: true</c> and repeats this time in <c>meta.as_of</c>, which is absent when the time is unknown. Never the request time. <c>null</c> when unknown. The map is current-state; use this to detect staleness.
    /// </summary>
    [JsonPropertyName("as_of")]
    public required string? AsOf { get; init; }

    /// <summary>
    /// Last Hyperliquid block the map reflects. It can be later than the block of the <c>as_of</c> event when no trigger order on this venue changed in the blocks after it. <c>null</c> when unknown.
    /// </summary>
    [JsonPropertyName("as_of_block")]
    [Minimum(0)]
    public required long? AsOfBlock { get; init; }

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
            && AsOfBlock.ValueEquals(other.AsOfBlock)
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
        hash.AddValue(AsOfBlock);
        hash.AddValue(TotalBidSize);
        hash.AddValue(TotalAskSize);
        hash.AddValue(Levels);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
