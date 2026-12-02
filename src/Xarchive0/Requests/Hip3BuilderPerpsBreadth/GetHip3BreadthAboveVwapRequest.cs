using Xarchive0.Core.Validation.Attributes;
using Xarchive0.Models.Enums;

namespace Xarchive0.Requests.Hip3BuilderPerpsBreadth;

/// <summary>
/// The inputs of the GetHip3BreadthAboveVwap operation.
/// </summary>
public sealed record GetHip3BreadthAboveVwapRequest
{
    /// <summary>
    /// Start timestamp in Unix milliseconds. Defaults to 24h ago.
    /// </summary>
    public long? Start { get; init; }

    /// <summary>
    /// End timestamp in Unix milliseconds. Defaults to now.
    /// </summary>
    public long? End { get; init; }

    /// <summary>
    /// Cursor timestamp in Unix milliseconds. Pass <c>meta.next_cursor</c> from the prior response; results after this timestamp are returned.
    /// </summary>
    public string? Cursor { get; init; }

    /// <summary>
    /// Maximum number of snapshots (default: 100, max: 1000).
    /// </summary>
    [Maximum(1000)]
    public int Limit { get; init; } = 100;

    /// <summary>
    /// Optional aggregation interval. Downsampled intervals select the last stored snapshot in each bucket; percentages are never averaged.
    /// </summary>
    public Interval? Interval { get; init; }
}
