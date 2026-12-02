using Xarchive0.Core.Validation.Attributes;
using Xarchive0.Models.Enums;

namespace Xarchive0.Requests.Hip4OutcomesConvenience;

/// <summary>
/// The inputs of the GetHip4PriceHistory operation.
/// </summary>
public sealed record GetHip4PriceHistoryRequest
{
    /// <summary>
    /// HIP-4 coin id (e.g., <c>0</c> for outcome 0 Yes side, <c>1</c> for No side). The <c>#</c>-prefixed form (<c>#0</c>, <c>#1</c>) is also accepted.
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
