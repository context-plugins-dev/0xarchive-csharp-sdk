using Xarchive0.Core.Validation.Attributes;

namespace Xarchive0.Requests.HyperliquidSpot;

/// <summary>
/// The inputs of the GetHyperliquidSpotOrderHistory operation.
/// </summary>
public sealed record GetHyperliquidSpotOrderHistoryRequest
{
    /// <summary>
    /// Hyperliquid Spot pair symbol, for example HYPE-USDC
    /// </summary>
    public required string Symbol { get; init; }

    /// <summary>
    /// Start timestamp, Unix milliseconds (e.g. 1767225600000)
    /// </summary>
    public long? Start { get; init; }

    /// <summary>
    /// End timestamp, Unix milliseconds
    /// </summary>
    public long? End { get; init; }

    /// <summary>
    /// Cursor for pagination. Use the value from the previous response metadata.
    /// </summary>
    public string? Cursor { get; init; }

    /// <summary>
    /// Maximum number of records to return.
    /// </summary>
    [Maximum(10000)]
    public int Limit { get; init; } = 100;
}
