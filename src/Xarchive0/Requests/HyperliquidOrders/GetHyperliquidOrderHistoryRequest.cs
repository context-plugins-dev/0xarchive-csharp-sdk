using Xarchive0.Core.Validation.Attributes;
using Xarchive0.Models.Enums;

namespace Xarchive0.Requests.HyperliquidOrders;

/// <summary>
/// The inputs of the GetHyperliquidOrderHistory operation.
/// </summary>
public sealed record GetHyperliquidOrderHistoryRequest
{
    /// <summary>
    /// Trading pair symbol (e.g., BTC, ETH, SOL)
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
