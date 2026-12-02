using Xarchive0.Core.Validation.Attributes;

namespace Xarchive0.Requests.Hip3BuilderPerpsTrades;

/// <summary>
/// The inputs of the GetHip3RecentTrades operation.
/// </summary>
public sealed record GetHip3RecentTradesRequest
{
    /// <summary>
    /// Trading pair symbol (e.g., km:US500, xyz:XYZ100). HIP-3 symbols are case-sensitive.
    /// </summary>
    public required string Symbol { get; init; }

    /// <summary>
    /// Number of trades to return (default: 100, max: 1000)
    /// </summary>
    [Maximum(1000)]
    public int Limit { get; init; } = 100;
}
