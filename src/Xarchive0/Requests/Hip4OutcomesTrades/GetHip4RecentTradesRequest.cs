using Xarchive0.Core.Validation.Attributes;

namespace Xarchive0.Requests.Hip4OutcomesTrades;

/// <summary>
/// The inputs of the GetHip4RecentTrades operation.
/// </summary>
public sealed record GetHip4RecentTradesRequest
{
    /// <summary>
    /// HIP-4 coin id (e.g., <c>0</c> for outcome 0 Yes side, <c>1</c> for No side). The <c>#</c>-prefixed form (<c>#0</c>, <c>#1</c>) is also accepted.
    /// </summary>
    public required string Symbol { get; init; }

    /// <summary>
    /// Number of trades to return (default: 100, max: 1000)
    /// </summary>
    [Maximum(1000)]
    public int Limit { get; init; } = 100;
}
