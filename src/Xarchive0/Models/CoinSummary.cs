using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

/// <summary>
/// Shared market-summary shape. Route families omit unsupported optional fields; consult the operation description for family-specific applicability.
/// </summary>
public record CoinSummary
{
    /// <summary>
    /// Trading pair symbol
    /// </summary>
    [JsonPropertyName("symbol")]
    public required string Symbol
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Trading pair symbol (deprecated, use symbol instead)
    /// </summary>
    [JsonPropertyName("coin")]
    public required string Coin
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Time of the market data the summary is built from (UTC): the market-context sample its prices, open interest and funding come from. When the open-interest and funding samples differ, the older of the two; HIP-4 has no funding and uses the open-interest sample. Trailing 24-hour totals do not set it. Never the request time. <c>null</c> when no market data was available.
    /// </summary>
    [JsonPropertyName("timestamp")]
    public required DateTimeOffset? Timestamp { get; init; }

    /// <summary>
    /// Current mark price
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mark_price")]
    public string? MarkPrice { get; init; }

    /// <summary>
    /// Current oracle price
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("oracle_price")]
    public string? OraclePrice { get; init; }

    /// <summary>
    /// Current mid price
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mid_price")]
    public string? MidPrice { get; init; }

    /// <summary>
    /// Current funding rate
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("funding_rate")]
    public string? FundingRate { get; init; }

    /// <summary>
    /// Current premium
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("premium")]
    public string? Premium { get; init; }

    /// <summary>
    /// Current open interest
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("open_interest")]
    public string? OpenInterest { get; init; }

    /// <summary>
    /// 24-hour notional volume
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("volume_24h")]
    public string? Volume24H { get; init; }

    /// <summary>
    /// Total 24h liquidation volume in USD
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("liquidation_volume_24h")]
    public double? LiquidationVolume24H { get; init; }

    /// <summary>
    /// Long 24h liquidation volume in USD
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("long_liquidation_volume_24h")]
    public double? LongLiquidationVolume24H { get; init; }

    /// <summary>
    /// Short 24h liquidation volume in USD
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("short_liquidation_volume_24h")]
    public double? ShortLiquidationVolume24H { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
