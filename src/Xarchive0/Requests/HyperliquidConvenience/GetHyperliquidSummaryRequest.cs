namespace Xarchive0.Requests.HyperliquidConvenience;

/// <summary>
/// The inputs of the GetHyperliquidSummary operation.
/// </summary>
public sealed record GetHyperliquidSummaryRequest
{
    /// <summary>
    /// Coin symbol (e.g., BTC, ETH, SOL)
    /// </summary>
    public required string Symbol { get; init; }
}
