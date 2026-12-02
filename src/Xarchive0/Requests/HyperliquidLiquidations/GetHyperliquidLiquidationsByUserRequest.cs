using Xarchive0.Core.Validation.Attributes;

namespace Xarchive0.Requests.HyperliquidLiquidations;

/// <summary>
/// The inputs of the GetHyperliquidLiquidationsByUser operation.
/// </summary>
public sealed record GetHyperliquidLiquidationsByUserRequest
{
    /// <summary>
    /// User wallet address (e.g., 0x...)
    /// </summary>
    public required string User { get; init; }

    /// <summary>
    /// Start timestamp in Unix milliseconds. Defaults to 24h ago.
    /// </summary>
    public long? Start { get; init; }

    /// <summary>
    /// End timestamp in Unix milliseconds. Defaults to now.
    /// </summary>
    public long? End { get; init; }

    /// <summary>
    /// Optional symbol filter (e.g., BTC, ETH)
    /// </summary>
    public string? Symbol { get; init; }

    /// <summary>
    /// Cursor for pagination (timestamp in milliseconds)
    /// </summary>
    public string? Cursor { get; init; }

    /// <summary>
    /// Maximum number of results (default: 100, max: 1000)
    /// </summary>
    [Maximum(1000)]
    public int Limit { get; init; } = 100;
}
