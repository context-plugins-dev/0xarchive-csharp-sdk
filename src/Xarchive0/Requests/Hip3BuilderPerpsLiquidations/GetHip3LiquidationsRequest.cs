using Xarchive0.Core.Validation.Attributes;

namespace Xarchive0.Requests.Hip3BuilderPerpsLiquidations;

/// <summary>
/// The inputs of the GetHip3Liquidations operation.
/// </summary>
public sealed record GetHip3LiquidationsRequest
{
    /// <summary>
    /// HIP-3 trading pair symbol (e.g., hyna:BTC, km:US500). Case-sensitive.
    /// </summary>
    public required string Symbol { get; init; }

    /// <summary>
    /// Start timestamp (Unix milliseconds)
    /// </summary>
    public required long Start { get; init; }

    /// <summary>
    /// End timestamp (Unix milliseconds). Defaults to now.
    /// </summary>
    public long? End { get; init; }

    /// <summary>
    /// Pagination cursor (format: {timestamp_ms}_{trade_id})
    /// </summary>
    public string? Cursor { get; init; }

    /// <summary>
    /// Maximum records to return (1-1000)
    /// </summary>
    [Maximum(1000)]
    public int Limit { get; init; } = 1000;
}
