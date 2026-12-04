using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;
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
    public required Side0XArchiveHip3BuilderPerpsL4OrderBookApi Side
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
    /// Queue-join timestamp in Unix epoch milliseconds; 0 when unknown.
    /// </summary>
    [JsonPropertyName("timestamp")]
    public required long Timestamp { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
