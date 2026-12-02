using Xarchive0.Core.Validation.Attributes;
using Xarchive0.Models.Enums;

namespace Xarchive0.Requests.Hip3BuilderPerpsLiquidations;

/// <summary>
/// The inputs of the GetHip3LiquidationVolume operation.
/// </summary>
public sealed record GetHip3LiquidationVolumeRequest
{
    /// <summary>
    /// HIP-3 trading pair symbol (e.g., hyna:BTC, km:US500). Case-sensitive.
    /// </summary>
    public required string Symbol { get; init; }

    /// <summary>
    /// Start timestamp (Unix milliseconds)
    /// </summary>
    public required long Start { get; init; }

    /// <summary>
    /// End timestamp (Unix milliseconds). Defaults to now.
    /// </summary>
    public long? End { get; init; }

    /// <summary>
    /// Pagination cursor (timestamp in milliseconds)
    /// </summary>
    public string? Cursor { get; init; }

    /// <summary>
    /// Maximum buckets to return (1-1000)
    /// </summary>
    [Maximum(1000)]
    public int Limit { get; init; } = 1000;

    /// <summary>
    /// Aggregation interval
    /// </summary>
    public Interval Interval { get; init; } = Interval._1H;
}
