using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;
using Xarchive0.Models.Enums;

namespace Xarchive0.Models;

/// <summary>
/// Individual resting order in a Lighter L3 snapshot.
/// </summary>
public record L3Order
{
    /// <summary>
    /// Numeric order index assigned by Lighter.
    /// </summary>
    [JsonPropertyName("order_index")]
    public required long OrderIndex { get; init; }

    /// <summary>
    /// Numeric Lighter account index associated with the resting order.
    /// </summary>
    [JsonPropertyName("owner_account_index")]
    public required long OwnerAccountIndex { get; init; }

    /// <summary>
    /// Book side.
    /// </summary>
    [JsonPropertyName("side")]
    public required Side0XArchiveLighterL3OrderBookApi Side
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Lighter venue-native resting order price.
    /// </summary>
    [JsonPropertyName("price")]
    public required double Price { get; init; }

    /// <summary>
    /// Remaining venue-native order size.
    /// </summary>
    [JsonPropertyName("remaining_size")]
    public required double RemainingSize { get; init; }

    /// <summary>
    /// Original venue-native order size.
    /// </summary>
    [JsonPropertyName("original_size")]
    public required double OriginalSize { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
