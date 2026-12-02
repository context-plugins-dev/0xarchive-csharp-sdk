using Xarchive0.Core.Validation.Attributes;
using Xarchive0.Models.Enums;

namespace Xarchive0.Requests.Hip3BuilderPerpsCandles;

/// <summary>
/// The inputs of the GetHip3Candles operation.
/// </summary>
public sealed record GetHip3CandlesRequest
{
    /// <summary>
    /// Trading pair symbol (e.g., km:US500, xyz:XYZ100). HIP-3 symbols are case-sensitive.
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
