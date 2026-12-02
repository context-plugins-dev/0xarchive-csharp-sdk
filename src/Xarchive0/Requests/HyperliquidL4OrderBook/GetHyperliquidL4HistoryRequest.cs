using Xarchive0.Core.Validation.Attributes;

namespace Xarchive0.Requests.HyperliquidL4OrderBook;

/// <summary>
/// The inputs of the GetHyperliquidL4History operation.
/// </summary>
public sealed record GetHyperliquidL4HistoryRequest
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
    /// Timestamp cursor in Unix milliseconds from the previous response metadata.
    /// </summary>
    public long? Cursor { get; init; }

    /// <summary>
    /// Maximum number of results (default: 100, max: 1000)
    /// </summary>
    [Maximum(1000)]
    public long Limit { get; init; } = 100L;
}
