using Xarchive0.Core.Validation.Attributes;

namespace Xarchive0.Requests.HyperliquidSpot;

/// <summary>
/// The inputs of the GetSpotTradesRecent operation.
/// </summary>
public sealed record GetSpotTradesRecentRequest
{
    /// <summary>
    /// Spot trading pair symbol in dashed form (e.g., HYPE-USDC, PURR-USDC)
    /// </summary>
    public required string Symbol { get; init; }

    /// <summary>
    /// Number of trades to return (default: 100, max: 10000)
    /// </summary>
    [Maximum(10000)]
    public int Limit { get; init; } = 100;
}
