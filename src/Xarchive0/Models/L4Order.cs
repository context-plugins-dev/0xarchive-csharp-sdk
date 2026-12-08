using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;
using Xarchive0.Models.AnyOf;
using Xarchive0.Models.Enums;

namespace Xarchive0.Models;

/// <summary>
/// Individual resting order in a Hyperliquid-family L4 snapshot.
/// </summary>
public record L4Order
{
    /// <summary>
    /// Hyperliquid order identifier.
    /// </summary>
    [JsonPropertyName("oid")]
    public required long Oid { get; init; }

    /// <summary>
    /// Address attributed to the resting order.
    /// </summary>
    [JsonPropertyName("user_address")]
    public required string UserAddress
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Book side: B for bid or A for ask.
    /// </summary>
    [JsonPropertyName("side")]
    public required Side0XarchiveHip3BuilderPerpsL4OrderBookApi Side
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Venue-native resting order price.
    /// </summary>
    [JsonPropertyName("price")]
    public required double Price { get; init; }

    /// <summary>
    /// Venue-native remaining order size.
    /// </summary>
    [JsonPropertyName("size")]
    public required double Size { get; init; }

    /// <summary>
    /// Queue-join time: when the order joined the queue at its price. By default an integer, Unix milliseconds. <c>0</c> when unknown. With <c>0xArchive-Version: 2026-10-01</c> an RFC 3339 UTC string with millisecond precision (<c>null</c> when unknown), and the integer moves to <c>timestamp_ms</c>.
    /// </summary>
    [JsonPropertyName("timestamp")]
    public required Timestamp0XarchiveHip3BuilderPerpsL4OrderBookApi Timestamp
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// With <c>0xArchive-Version: 2026-10-01</c> only: <c>timestamp</c> as Unix milliseconds. <c>0</c> means unknown.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timestamp_ms")]
    public long? TimestampMs { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
