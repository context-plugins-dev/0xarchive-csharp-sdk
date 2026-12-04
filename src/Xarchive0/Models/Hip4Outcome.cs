using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;
using Xarchive0.Models.Enums;

namespace Xarchive0.Models;

/// <summary>
/// HIP-4 per-side instrument metadata. One row per <c>#N</c> coin. Each outcome has two sides: side 0 (Yes) and side 1 (No). Public asset_id formula: <c>100_000_000 + 10*outcome_id + side</c>. Coin format: <c>#&lt;10*outcome_id + side&gt;</c>.
/// </summary>
public record Hip4Outcome
{
    /// <summary>
    /// Numeric outcome identifier
    /// </summary>
    [JsonPropertyName("outcome_id")]
    public required long OutcomeId { get; init; }

    /// <summary>
    /// Side index: 0 = Yes, 1 = No
    /// </summary>
    [JsonPropertyName("side")]
    public required Side0XArchiveHip4OutcomesInstrumentsApi Side
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Public asset ID. Formula: <c>100_000_000 + 10*outcome_id + side</c>.
    /// </summary>
    [JsonPropertyName("asset_id")]
    public required long AssetId { get; init; }

    /// <summary>
    /// Coin identifier. Returned in <c>#</c>-prefixed form. REST paths accept either the bare numeric id (e.g. <c>0</c>) or the <c>#</c>-prefixed form (e.g. <c>#0</c>). Format: <c>10*outcome_id + side</c>.
    /// </summary>
    [JsonPropertyName("coin")]
    public required string Coin
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Same value as <c>coin</c>. Provided for consistency with other venues.
    /// </summary>
    [JsonPropertyName("symbol")]
    public required string Symbol
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Human-readable per-side market name
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// Pipe-delimited recurring-market metadata
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// Human label for this side (typically <c>Yes</c> or <c>No</c>)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("side_name")]
    public string? SideName { get; init; }

    /// <summary>
    /// Recurring market class (e.g., <c>priceBinary</c>)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recurring_class")]
    public string? RecurringClass { get; init; }

    /// <summary>
    /// Underlying asset for recurring price-binary outcomes
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recurring_underlying")]
    public string? RecurringUnderlying { get; init; }

    /// <summary>
    /// Settlement timestamp (UTC)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recurring_expiry")]
    public DateTimeOffset? RecurringExpiry { get; init; }

    /// <summary>
    /// Target price for the binary outcome
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recurring_target_px")]
    public double? RecurringTargetPx { get; init; }

    /// <summary>
    /// Cadence of the recurring market (e.g., <c>1d</c>, <c>1h</c>)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recurring_period")]
    public string? RecurringPeriod { get; init; }

    /// <summary>
    /// Builder wallet address that deployed the outcome
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("builder_address")]
    public string? BuilderAddress { get; init; }

    /// <summary>
    /// Whether the outcome has settled. Once settled, live tracking ends for the market, but historical data remains queryable.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("is_settled")]
    public bool? IsSettled { get; init; }

    /// <summary>
    /// Settlement value once the outcome settles (0.0 or 1.0 for binary outcomes). Omitted while unsettled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("settlement_value")]
    public double? SettlementValue { get; init; }

    /// <summary>
    /// Settlement timestamp (UTC). Omitted while unsettled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("settlement_at")]
    public DateTimeOffset? SettlementAt { get; init; }

    /// <summary>
    /// When this outcome side was first observed by 0xArchive (UTC)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("first_seen_at")]
    public DateTimeOffset? FirstSeenAt { get; init; }

    /// <summary>
    /// Timestamp when the side metadata was last updated
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("last_updated_at")]
    public DateTimeOffset? LastUpdatedAt { get; init; }

    /// <summary>
    /// Per-side human-readable title, deterministic from parsed metadata.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("display_title")]
    public string? DisplayTitle { get; init; }

    /// <summary>
    /// Per-side URL slug mirroring Hyperliquid's pattern.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("slug")]
    public string? Slug { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
