using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;
using Xarchive0.Models.Enums;

namespace Xarchive0.Models;

/// <summary>
/// One hourly funding settlement of one position of a wallet.
/// </summary>
public record FundingPayment
{
    /// <summary>
    /// Settlement time (UTC).
    /// </summary>
    [JsonPropertyName("timestamp")]
    public required DateTimeOffset Timestamp { get; init; }

    /// <summary>
    /// Market symbol (HIP-3: <c>dex:COIN</c>).
    /// </summary>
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
    /// HIP-3 only: dex of the market.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dex")]
    public string? Dex { get; init; }

    /// <summary>
    /// Signed position size at settlement, in base units. Negative is short.
    /// </summary>
    [JsonPropertyName("position_size")]
    public required string? PositionSize { get; init; }

    /// <summary>
    /// Hourly funding rate that settled, as a fraction (up to 10 decimals).
    /// </summary>
    [JsonPropertyName("funding_rate")]
    public required string? FundingRate { get; init; }

    /// <summary>
    /// The wallet's funding cash flow in the market's collateral, 6 decimals: positive when received, negative when paid.
    /// </summary>
    [JsonPropertyName("funding_amount")]
    public required string? FundingAmount { get; init; }

    /// <summary>
    /// <c>received</c> or <c>paid</c>, following the sign of <c>funding_amount</c>; <c>none</c> when the payment rounds to zero.
    /// </summary>
    [JsonPropertyName("direction")]
    public required Direction Direction
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Hyperliquid block of the settlement. Omitted when unknown.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("block_number")]
    public long? BlockNumber { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
