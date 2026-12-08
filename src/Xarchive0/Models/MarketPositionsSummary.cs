using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

/// <summary>
/// Long and short aggregates of every open position in one market at one snapshot. Averages cover only positions with a known entry (<c>*_positions_with_entry</c>). Shares are decimal ratios of the side or total value held by the ten largest positions.
/// </summary>
public record MarketPositionsSummary
{
    /// <summary>
    /// Snapshot the aggregates describe.
    /// </summary>
    [JsonPropertyName("snapshot_ts")]
    public required DateTimeOffset? SnapshotTs { get; init; }

    [JsonPropertyName("symbol")]
    public required string Symbol
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Alias of <c>symbol</c>.
    /// </summary>
    [JsonPropertyName("coin")]
    public required string Coin
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// HIP-3 only.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dex")]
    public string? Dex { get; init; }

    [JsonPropertyName("long_count")]
    public required long LongCount { get; init; }

    [JsonPropertyName("short_count")]
    public required long ShortCount { get; init; }

    /// <summary>
    /// Total long size in base units.
    /// </summary>
    [JsonPropertyName("long_size")]
    public required string LongSize
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Total short size in base units.
    /// </summary>
    [JsonPropertyName("short_size")]
    public required string ShortSize
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Total long value in USD. Null when any long position has no mark.
    /// </summary>
    [JsonPropertyName("long_value")]
    public required string? LongValue { get; init; }

    /// <summary>
    /// Total short value in USD. Null when any short position has no mark.
    /// </summary>
    [JsonPropertyName("short_value")]
    public required string? ShortValue { get; init; }

    /// <summary>
    /// Size-weighted average entry of long positions with a known entry.
    /// </summary>
    [JsonPropertyName("long_avg_entry_price")]
    public required string? LongAvgEntryPrice { get; init; }

    /// <summary>
    /// Size-weighted average entry of short positions with a known entry.
    /// </summary>
    [JsonPropertyName("short_avg_entry_price")]
    public required string? ShortAvgEntryPrice { get; init; }

    [JsonPropertyName("long_positions_with_entry")]
    public required long LongPositionsWithEntry { get; init; }

    [JsonPropertyName("short_positions_with_entry")]
    public required long ShortPositionsWithEntry { get; init; }

    /// <summary>
    /// Share of long value held by the ten largest long positions.
    /// </summary>
    [JsonPropertyName("long_top10_value_share")]
    public required string? LongTop10ValueShare { get; init; }

    /// <summary>
    /// Share of short value held by the ten largest short positions.
    /// </summary>
    [JsonPropertyName("short_top10_value_share")]
    public required string? ShortTop10ValueShare { get; init; }

    /// <summary>
    /// Share of total value held by the ten largest positions.
    /// </summary>
    [JsonPropertyName("top10_value_share")]
    public required string? Top10ValueShare { get; init; }

    /// <summary>
    /// <c>complete</c>, <c>partial</c>, or <c>degraded</c>, from this market's own rows. <c>partial</c>: a position has no value, so the value totals and top-10 shares that include it are null, or, on Hyperliquid and HIP-3, a position has no entry price, so it is left out of the average entry price (<c>long_positions_with_entry</c> and <c>short_positions_with_entry</c> count the positions each average covers). Leverage does not affect it.
    /// </summary>
    [JsonPropertyName("quality")]
    public required string Quality
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
