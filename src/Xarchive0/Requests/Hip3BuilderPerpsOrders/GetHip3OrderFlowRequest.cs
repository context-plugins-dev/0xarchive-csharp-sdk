using Xarchive0.Core.Validation.Attributes;
using Xarchive0.Models.Enums;

namespace Xarchive0.Requests.Hip3BuilderPerpsOrders;

/// <summary>
/// The inputs of the GetHip3OrderFlow operation.
/// </summary>
public sealed record GetHip3OrderFlowRequest
{
    /// <summary>
    /// HIP-3 symbol (case-sensitive, e.g., hyna:BTC, km:US500)
    /// </summary>
    public required string Symbol { get; init; }

    /// <summary>
    /// Start timestamp, Unix milliseconds (e.g. 1767225600000)
    /// </summary>
    public long? Start { get; init; }

    /// <summary>
    /// End timestamp, Unix milliseconds (e.g. 1767225600000)
    /// </summary>
    public long? End { get; init; }

    /// <summary>
    /// Cursor for pagination (use the value from previous response's <c>next_cursor</c>)
    /// </summary>
    public string? Cursor { get; init; }

    /// <summary>
    /// Maximum number of results (default: 1000, max: 10000)
    /// </summary>
    [Maximum(10000)]
    public int Limit { get; init; } = 1000;

    /// <summary>
    /// Aggregation granularity
    /// </summary>
    public Granularity? Granularity { get; init; }
}
