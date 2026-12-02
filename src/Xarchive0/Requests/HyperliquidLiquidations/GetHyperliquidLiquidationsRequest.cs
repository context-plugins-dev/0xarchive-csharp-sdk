using Xarchive0.Core.Validation.Attributes;

namespace Xarchive0.Requests.HyperliquidLiquidations;

/// <summary>
/// The inputs of the GetHyperliquidLiquidations operation.
/// </summary>
public sealed record GetHyperliquidLiquidationsRequest
{
    /// <summary>
    /// Trading pair symbol (e.g., BTC, ETH)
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
    /// Cursor for pagination (format: timestamp_tradeId)
    /// </summary>
    public string? Cursor { get; init; }

    /// <summary>
    /// Maximum number of results (default: 100, max: 1000)
    /// </summary>
    [Maximum(1000)]
    public int Limit { get; init; } = 100;
}
