using Xarchive0.Core.Validation.Attributes;

namespace Xarchive0.Requests.HyperliquidSpot;

/// <summary>
/// The inputs of the GetHyperliquidSpotL4History operation.
/// </summary>
public sealed record GetHyperliquidSpotL4HistoryRequest
{
    /// <summary>
    /// Hyperliquid Spot pair symbol, for example HYPE-USDC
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
    /// Maximum number of records to return (default: 10, hard cap: 10).
    /// </summary>
    [Maximum(10)]
    public long Limit { get; init; } = 10L;
}
