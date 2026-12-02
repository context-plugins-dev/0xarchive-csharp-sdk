using Xarchive0.Core.Validation.Attributes;
using Xarchive0.Models.Enums;

namespace Xarchive0.Requests.HyperliquidCandles;

/// <summary>
/// The inputs of the GetHyperliquidCandles operation.
/// </summary>
public sealed record GetHyperliquidCandlesRequest
{
    /// <summary>
    /// Trading pair symbol (e.g., BTC, ETH, SOL)
    /// </summary>
    public required string Symbol { get; init; }

    /// <summary>
    /// Start timestamp in Unix milliseconds. Defaults to 24h ago.
    /// </summary>
    public long? Start { get; init; }

    /// <summary>
    /// End timestamp in Unix milliseconds. Defaults to now.
    /// </summary>
    public long? End { get; init; }

    /// <summary>
    /// Candle interval (default: 1h)
    /// </summary>
    public Interval0XArchiveHip3BuilderPerpsCandlesApi Interval { get; init; } = Interval0XArchiveHip3BuilderPerpsCandlesApi._1H;

    /// <summary>
    /// Cursor for pagination (use the value from previous response's <c>next_cursor</c>)
    /// </summary>
    public string? Cursor { get; init; }

    /// <summary>
    /// Maximum number of results (default: 100, max: 10000)
    /// </summary>
    [Maximum(10000)]
    public int Limit { get; init; } = 100;
}
