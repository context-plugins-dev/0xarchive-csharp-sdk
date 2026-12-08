using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;
using Xarchive0.Models.Enums;

namespace Xarchive0.Models;

/// <summary>
/// Trading instrument specification (Lighter). Different schema from Hyperliquid Instrument.
/// </summary>
public record LighterInstrument
{
    /// <summary>
    /// Instrument symbol
    /// </summary>
    [JsonPropertyName("symbol")]
    public required string Symbol
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Unique market identifier
    /// </summary>
    [JsonPropertyName("market_id")]
    public required int MarketId { get; init; }

    /// <summary>
    /// Type of market
    /// </summary>
    [JsonPropertyName("market_type")]
    public required MarketType MarketType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Market status
    /// </summary>
    [JsonPropertyName("status")]
    public required Status0XarchiveLighterInstrumentsApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Taker fee rate (e.g., 0.0004 = 0.04%)
    /// </summary>
    [JsonPropertyName("taker_fee")]
    public required double TakerFee { get; init; }

    /// <summary>
    /// Maker fee rate (can be negative for rebates)
    /// </summary>
    [JsonPropertyName("maker_fee")]
    public required double MakerFee { get; init; }

    /// <summary>
    /// Liquidation fee rate
    /// </summary>
    [JsonPropertyName("liquidation_fee")]
    public required double LiquidationFee { get; init; }

    /// <summary>
    /// Minimum order size in base currency
    /// </summary>
    [JsonPropertyName("min_base_amount")]
    public required double MinBaseAmount { get; init; }

    /// <summary>
    /// Minimum order value in quote currency
    /// </summary>
    [JsonPropertyName("min_quote_amount")]
    public required double MinQuoteAmount { get; init; }

    /// <summary>
    /// Size decimal precision
    /// </summary>
    [JsonPropertyName("size_decimals")]
    public required int SizeDecimals { get; init; }

    /// <summary>
    /// Price decimal precision
    /// </summary>
    [JsonPropertyName("price_decimals")]
    public required int PriceDecimals { get; init; }

    /// <summary>
    /// Quote currency decimal precision
    /// </summary>
    [JsonPropertyName("quote_decimals")]
    public required int QuoteDecimals { get; init; }

    /// <summary>
    /// Whether the instrument is currently tradeable
    /// </summary>
    [JsonPropertyName("is_active")]
    public required bool IsActive { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
