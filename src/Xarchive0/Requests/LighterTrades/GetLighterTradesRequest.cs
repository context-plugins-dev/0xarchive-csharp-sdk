using Xarchive0.Core.Validation.Attributes;

namespace Xarchive0.Requests.LighterTrades;

/// <summary>
/// The inputs of the GetLighterTrades operation.
/// </summary>
public sealed record GetLighterTradesRequest
{
    /// <summary>
    /// Trading pair symbol (e.g., ETH, BTC)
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
    /// Cursor for pagination
    /// </summary>
    public string? Cursor { get; init; }

    /// <summary>
    /// Maximum number of results (default: 100, max: 1000)
    /// </summary>
    [Maximum(1000)]
    public int Limit { get; init; } = 100;
}
