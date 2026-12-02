namespace Xarchive0.Requests.HyperliquidConvenience;

/// <summary>
/// The inputs of the GetHyperliquidFreshness operation.
/// </summary>
public sealed record GetHyperliquidFreshnessRequest
{
    /// <summary>
    /// Coin symbol (e.g., BTC, ETH, SOL)
    /// </summary>
    public required string Symbol { get; init; }
}
