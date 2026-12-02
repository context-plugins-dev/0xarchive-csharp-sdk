using Xarchive0.Core.Validation.Attributes;
using Xarchive0.Models.Enums;

namespace Xarchive0.Requests.LighterLiquidations;

/// <summary>
/// The inputs of the GetLighterLiquidationVolume operation.
/// </summary>
public sealed record GetLighterLiquidationVolumeRequest
{
    /// <summary>
    /// Lighter market symbol.
    /// </summary>
    public required string Symbol { get; init; }

    /// <summary>
    /// Start timestamp in Unix milliseconds. Defaults depend on the route family.
    /// </summary>
    public long? Start { get; init; }

    /// <summary>
    /// End timestamp in Unix milliseconds. Defaults to now.
    /// </summary>
    public long? End { get; init; }

    /// <summary>
    /// Cursor for pagination. Use the value from the previous response metadata.
    /// </summary>
    public string? Cursor { get; init; }

    /// <summary>
    /// Maximum number of results (default: 100, max: 1000)
    /// </summary>
    [Maximum(1000)]
    public int Limit { get; init; } = 100;

    /// <summary>
    /// Aggregation interval. Defaults to 1h.
    /// </summary>
    public Interval Interval { get; init; } = Interval._1H;
}
