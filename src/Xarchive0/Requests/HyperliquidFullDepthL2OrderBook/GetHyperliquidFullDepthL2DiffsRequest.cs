using Xarchive0.Core.Validation.Attributes;

namespace Xarchive0.Requests.HyperliquidFullDepthL2OrderBook;

/// <summary>
/// The inputs of the GetHyperliquidFullDepthL2Diffs operation.
/// </summary>
public sealed record GetHyperliquidFullDepthL2DiffsRequest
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
    /// Cursor for pagination in <c>timestamp_ms_block_number</c> form from the previous response's <c>next_cursor</c>.
    /// </summary>
    public string? Cursor { get; init; }

    /// <summary>
    /// Maximum number of diff events (default: 100, max: 1000)
    /// </summary>
    [Maximum(1000)]
    public int Limit { get; init; } = 100;
}
