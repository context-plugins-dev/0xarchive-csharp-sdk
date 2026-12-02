namespace Xarchive0.Requests.HyperliquidFunding;

/// <summary>
/// The inputs of the GetCurrentHyperliquidFunding operation.
/// </summary>
public sealed record GetCurrentHyperliquidFundingRequest
{
    /// <summary>
    /// Trading pair symbol (e.g., BTC, ETH, SOL)
    /// </summary>
    public required string Symbol { get; init; }
}
