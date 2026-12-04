using Xarchive0.Models.Enums;

namespace Xarchive0.Requests.Hip3BuilderPerpsConvenience;

/// <summary>
/// The inputs of the GetHip3Cvd operation.
/// </summary>
public sealed record GetHip3CvdRequest
{
    /// <summary>
    /// HIP-3 symbol with builder prefix. Case-sensitive.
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
    /// Aggregation interval. Supported public buckets are 1h, 4h, 1d, and 1w.
    /// </summary>
    public IntervalGetHip3Cvd Interval { get; init; } = IntervalGetHip3Cvd._1H;
}
