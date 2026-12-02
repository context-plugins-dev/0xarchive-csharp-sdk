using Xarchive0.Core.Validation.Attributes;

namespace Xarchive0.Requests.HyperliquidL4OrderBook;

/// <summary>
/// The inputs of the GetHyperliquidL4Diffs operation.
/// </summary>
public sealed record GetHyperliquidL4DiffsRequest
{
    /// <summary>
    /// Trading pair symbol (e.g., BTC, ETH, SOL)
    /// </summary>
    public required string Symbol { get; init; }

    /// <summary>
    /// Start of the requested window as a Unix timestamp in milliseconds. ISO 8601 strings are rejected.
    /// </summary>
    public long? Start { get; init; }

    /// <summary>
    /// End of the requested window as a Unix timestamp in milliseconds. ISO 8601 strings are rejected.
    /// </summary>
    public long? End { get; init; }

    /// <summary>
    /// Cursor for pagination (use the value from previous response's <c>next_cursor</c>)
    /// </summary>
    public string? Cursor { get; init; }

    /// <summary>
    /// Maximum number of results (default: 1000, max: 10000)
    /// </summary>
    [Maximum(10000)]
    public int Limit { get; init; } = 1000;
}
