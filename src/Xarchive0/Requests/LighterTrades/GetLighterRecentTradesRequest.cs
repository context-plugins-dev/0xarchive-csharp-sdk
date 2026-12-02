using Xarchive0.Core.Validation.Attributes;

namespace Xarchive0.Requests.LighterTrades;

/// <summary>
/// The inputs of the GetLighterRecentTrades operation.
/// </summary>
public sealed record GetLighterRecentTradesRequest
{
    /// <summary>
    /// Trading pair symbol (e.g., ETH, BTC)
    /// </summary>
    public required string Symbol { get; init; }

    /// <summary>
    /// Number of trades to return (default: 100, max: 1000)
    /// </summary>
    [Maximum(1000)]
    public int Limit { get; init; } = 100;
}
