using Xarchive0.Core.Validation.Attributes;

namespace Xarchive0.Requests.Hip3BuilderPerpsFullDepthL2OrderBook;

/// <summary>
/// The inputs of the GetHip3FullDepthL2History operation.
/// </summary>
public sealed record GetHip3FullDepthL2HistoryRequest
{
    /// <summary>
    /// HIP-3 symbol (case-sensitive, e.g., hyna:BTC, km:US500)
    /// </summary>
    public required string Symbol { get; init; }

    /// <summary>
    /// Start timestamp in Unix milliseconds. Defaults to 24h ago.
    /// </summary>
    public long? Start { get; init; }

    /// <summary>
    /// End timestamp in Unix milliseconds. Defaults to now.
    /// </summary>
    public long? End { get; init; }

    /// <summary>
    /// Cursor for pagination (timestamp from previous response's <c>next_cursor</c>)
    /// </summary>
    public long? Cursor { get; init; }

    /// <summary>
    /// Maximum number of checkpoint snapshots (default: 100, max: 1000)
    /// </summary>
    [Maximum(1000)]
    public int Limit { get; init; } = 100;
}
