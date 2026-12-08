using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

/// <summary>
/// Freshness of one positions product.
/// </summary>
public record PositionsFreshness
{
    /// <summary>
    /// <c>hyperliquid</c>, <c>lighter</c>, or <c>rh_lighter</c>.
    /// </summary>
    [JsonPropertyName("venue")]
    public required string Venue
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// <c>core</c>, <c>hip3</c>, <c>lighter</c>, or <c>rh_lighter</c>.
    /// </summary>
    [JsonPropertyName("product")]
    public required string Product
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Latest live snapshot.
    /// </summary>
    [JsonPropertyName("live_snapshot_ts")]
    public required DateTimeOffset? LiveSnapshotTs { get; init; }

    /// <summary>
    /// Age of the latest live snapshot in seconds.
    /// </summary>
    [JsonPropertyName("live_age_seconds")]
    public required long? LiveAgeSeconds { get; init; }

    /// <summary>
    /// True when the latest live snapshot is older than 12 minutes, or there is none.
    /// </summary>
    [JsonPropertyName("stale")]
    public required bool Stale { get; init; }

    /// <summary>
    /// Quality of the latest live snapshot.
    /// </summary>
    [JsonPropertyName("live_quality")]
    public required string? LiveQuality { get; init; }

    /// <summary>
    /// Latest committed hourly snapshot.
    /// </summary>
    [JsonPropertyName("hourly_snapshot_ts")]
    public required DateTimeOffset? HourlySnapshotTs { get; init; }

    /// <summary>
    /// Every event before this instant is built into the change log and as-of state.
    /// </summary>
    [JsonPropertyName("built_through")]
    public required DateTimeOffset? BuiltThrough { get; init; }

    /// <summary>
    /// Every event before this instant is final and will not be re-derived.
    /// </summary>
    [JsonPropertyName("finalized_through")]
    public required DateTimeOffset? FinalizedThrough { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
