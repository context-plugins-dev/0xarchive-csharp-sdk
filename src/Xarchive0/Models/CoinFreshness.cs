using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

/// <summary>
/// Shared route-family freshness shape. Unsupported data-type buckets may be omitted; consult the operation description for each family.
/// </summary>
public record CoinFreshness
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
    /// Exchange name
    /// </summary>
    [JsonPropertyName("exchange")]
    public required string Exchange
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// When the freshness was measured
    /// </summary>
    [JsonPropertyName("measured_at")]
    public required DateTimeOffset MeasuredAt { get; init; }

    /// <summary>
    /// Freshness information for a single data type
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("orderbook")]
    public DataTypeFreshness? Orderbook { get; init; }

    /// <summary>
    /// Freshness information for a single data type
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("trades")]
    public DataTypeFreshness? Trades { get; init; }

    /// <summary>
    /// Freshness information for a single data type
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("funding")]
    public DataTypeFreshness? Funding { get; init; }

    /// <summary>
    /// Freshness information for a single data type
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("open_interest")]
    public DataTypeFreshness? OpenInterest { get; init; }

    /// <summary>
    /// Freshness information for a single data type
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("liquidations")]
    public DataTypeFreshness? Liquidations { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
