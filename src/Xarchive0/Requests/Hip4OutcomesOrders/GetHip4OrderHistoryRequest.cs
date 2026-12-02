using Xarchive0.Core.Validation.Attributes;
using Xarchive0.Models.Enums;

namespace Xarchive0.Requests.Hip4OutcomesOrders;

/// <summary>
/// The inputs of the GetHip4OrderHistory operation.
/// </summary>
public sealed record GetHip4OrderHistoryRequest
{
    /// <summary>
    /// HIP-4 coin id (e.g., <c>0</c> for outcome 0 Yes side, <c>1</c> for No side). The <c>#</c>-prefixed form (<c>#0</c>, <c>#1</c>) is also accepted.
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
    /// Filter by order status
    /// </summary>
    public Status0XArchiveHip3BuilderPerpsOrdersApi? Status { get; init; }

    /// <summary>
    /// Filter by order type
    /// </summary>
    public OrderType? OrderType { get; init; }

    /// <summary>
    /// Filter by whether order was triggered
    /// </summary>
    public bool? Triggered { get; init; }

    /// <summary>
    /// Filter by user wallet address
    /// </summary>
    public string? User { get; init; }
}
