namespace Xarchive0.Requests.HyperliquidOpenInterest;

/// <summary>
/// The inputs of the GetCurrentHyperliquidOpenInterest operation.
/// </summary>
public sealed record GetCurrentHyperliquidOpenInterestRequest
{
    /// <summary>
    /// Trading pair symbol (e.g., BTC, ETH, SOL)
    /// </summary>
    public required string Symbol { get; init; }
}
