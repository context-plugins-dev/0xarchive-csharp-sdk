using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;
using Xarchive0.Models.Enums;

namespace Xarchive0.Models;

/// <summary>
/// Response metadata of the account positions routes. Every instant is RFC 3339 UTC with milliseconds and comes from the data, never the request time.
/// </summary>
public record PositionsMeta
{
    /// <summary>
    /// Number of records returned.
    /// </summary>
    [JsonPropertyName("count")]
    public required int Count { get; init; }

    /// <summary>
    /// Signed, opaque cursor for the next page, bound to the request; present exactly when <c>has_more</c> is <c>true</c>. Pass it back with the same parameters. A market cursor pins its snapshot; if that snapshot is replaced or expires the next page answers 409 <c>snapshot_advanced</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("next_cursor")]
    public string? NextCursor { get; init; }

    /// <summary>
    /// Unique request ID for support.
    /// </summary>
    [JsonPropertyName("request_id")]
    public required Guid RequestId { get; init; }

    /// <summary>
    /// Instant the returned state describes: the snapshot tick or hour, or the requested as-of time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("as_of")]
    public DateTimeOffset? AsOf { get; init; }

    /// <summary>
    /// Committed snapshot the response was read from. Market routes echo the resolved <c>hour</c> here.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("snapshot_ts")]
    public DateTimeOffset? SnapshotTs { get; init; }

    /// <summary>
    /// How the rows were produced: <c>snapshot</c> (live or hourly snapshot), <c>reconstructed</c> (as-of state between snapshots), or <c>changes</c> (change log), or <c>funding</c> (wallet funding payments).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("source")]
    public Source? Source { get; init; }

    /// <summary>
    /// Completeness of the snapshot the response was read from: <c>complete</c>, <c>partial</c>, or <c>degraded</c>. Rows carry their own <c>quality</c>. On Lighter and Robinhood Chain, snapshots from the latest day, before the venue's daily trade reconcile, can read <c>degraded</c> while their rows read <c>preliminary</c>; they read <c>complete</c> once the reconcile has run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("quality")]
    public string? Quality { get; init; }

    /// <summary>
    /// True on current reads when the latest snapshot is older than 12 minutes; paired with <c>notice</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stale")]
    public bool? Stale { get; init; }

    /// <summary>
    /// Every event before this instant is built into the change log and as-of state. Reads are clamped to it.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("built_through")]
    public DateTimeOffset? BuiltThrough { get; init; }

    /// <summary>
    /// Every event before this instant is final and will not be re-derived (Lighter: the trade finalization watermark). Never later than <c>built_through</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("finalized_through")]
    public DateTimeOffset? FinalizedThrough { get; init; }

    /// <summary>
    /// The <c>end</c> or <c>timestamp</c> the caller asked for, echoed when the read was clamped.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("requested_end")]
    public DateTimeOffset? RequestedEnd { get; init; }

    /// <summary>
    /// Boundary the read was clamped to (<c>built_through</c>). Present only when clamped.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clamped_to")]
    public DateTimeOffset? ClampedTo { get; init; }

    /// <summary>
    /// Market listings, first page only: aggregates over the whole filtered result set, not just this page.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("totals")]
    public MarketPositionsSummary? Totals { get; init; }

    /// <summary>
    /// Coverage start, present with <c>notice</c> when the request falls before coverage or the address has no recorded activity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("coverage_from")]
    public DateTimeOffset? CoverageFrom { get; init; }

    /// <summary>
    /// Human-readable advisory: before coverage, no recorded activity, or a stale snapshot.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("notice")]
    public string? Notice { get; init; }

    /// <summary>
    /// Cursor-paged routes: whether another page follows. <c>next_cursor</c> is present exactly when this is <c>true</c>. A final page can be empty when the previous page was exactly full; <c>has_more</c> is <c>false</c> on it.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("has_more")]
    public bool? HasMore { get; init; }

    /// <summary>
    /// Per-symbol routes: the canonical public symbol the response describes (for example <c>BTC</c>, <c>xyz:TSLA</c>, <c>HYPE-USDC</c>, <c>#0</c>).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("symbol")]
    public string? Symbol { get; init; }

    /// <summary>
    /// Per-symbol routes: the venue the response describes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("venue")]
    public Venue? Venue { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
