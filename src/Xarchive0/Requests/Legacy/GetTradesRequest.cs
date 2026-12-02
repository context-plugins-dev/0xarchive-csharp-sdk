using Xarchive0.Core.Validation.Attributes;

namespace Xarchive0.Requests.Legacy;

/// <summary>
/// The inputs of the GetTrades operation.
/// </summary>
public sealed record GetTradesRequest
{
    /// <summary>
    /// Trading pair symbol (e.g., BTC, ETH, SOL)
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
    /// <b>Recommended.</b> Cursor for pagination (use the value from previous response's <c>next_cursor</c>). The cursor is an opaque string that should be passed as-is.
    /// </summary>
    public string? Cursor { get; init; }

    /// <summary>
    /// Maximum number of results (default: 100, max: 1000)
    /// </summary>
    [Maximum(1000)]
    public int Limit { get; init; } = 100;
}
