using Xarchive0.Core.Validation.Attributes;
using Xarchive0.Models.Enums;

namespace Xarchive0.Requests.Hip4OutcomesCandles;

/// <summary>
/// The inputs of the GetHip4Candles operation.
/// </summary>
public sealed record GetHip4CandlesRequest
{
    /// <summary>
    /// HIP-4 coin id (numeric <c>0</c>, <c>1</c>, <c>10</c>, <c>11</c>, ...) where id = <c>10*outcome_id + side</c>. The <c>#</c>-prefixed form (<c>#0</c>, <c>#10</c>) is also accepted.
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
    /// Maximum number of results (default: 100, max: 1000)
    /// </summary>
    [Maximum(1000)]
    public int Limit { get; init; } = 100;
}
