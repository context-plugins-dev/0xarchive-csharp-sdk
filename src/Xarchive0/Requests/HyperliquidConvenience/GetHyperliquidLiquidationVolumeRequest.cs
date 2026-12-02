using Xarchive0.Core.Validation.Attributes;
using Xarchive0.Models.Enums;

namespace Xarchive0.Requests.HyperliquidConvenience;

/// <summary>
/// The inputs of the GetHyperliquidLiquidationVolume operation.
/// </summary>
public sealed record GetHyperliquidLiquidationVolumeRequest
{
    /// <summary>
    /// Coin symbol (e.g., BTC, ETH, SOL)
    /// </summary>
    public required string Symbol { get; init; }

    /// <summary>
    /// Start timestamp in milliseconds
    /// </summary>
    public long? Start { get; init; }

    /// <summary>
    /// End timestamp in milliseconds
    /// </summary>
    public long? End { get; init; }

    /// <summary>
    /// Aggregation interval
    /// </summary>
    public Interval? Interval { get; init; }

    /// <summary>
    /// Maximum number of results (default: 100, max: 1000)
    /// </summary>
    [Maximum(1000)]
    public int Limit { get; init; } = 100;

    /// <summary>
    /// Cursor for pagination
    /// </summary>
    public string? Cursor { get; init; }
}
