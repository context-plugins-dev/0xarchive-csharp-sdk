namespace Xarchive0.Requests.HyperliquidSpot;

/// <summary>
/// The inputs of the GetHyperliquidSpotFreshness operation.
/// </summary>
public sealed record GetHyperliquidSpotFreshnessRequest
{
    /// <summary>
    /// Hyperliquid Spot pair symbol, for example HYPE-USDC
    /// </summary>
    public required string Symbol { get; init; }
}
