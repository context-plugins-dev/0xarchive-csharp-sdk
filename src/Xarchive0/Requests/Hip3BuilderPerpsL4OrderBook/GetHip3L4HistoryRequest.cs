using Xarchive0.Core.Validation.Attributes;

namespace Xarchive0.Requests.Hip3BuilderPerpsL4OrderBook;

/// <summary>
/// The inputs of the GetHip3L4History operation.
/// </summary>
public sealed record GetHip3L4HistoryRequest
{
    /// <summary>
    /// HIP-3 symbol (case-sensitive, e.g., hyna:BTC, km:US500)
    /// </summary>
    public required string Symbol { get; init; }

    /// <summary>
    /// Start of the requested window as a Unix timestamp in milliseconds. ISO 8601 strings are rejected.
    /// </summary>
    public long? Start { get; init; }

    /// <summary>
    /// End of the requested window as a Unix timestamp in milliseconds. ISO 8601 strings are rejected.
    /// </summary>
    public long? End { get; init; }

    /// <summary>
    /// Timestamp cursor in Unix milliseconds from the previous response metadata.
    /// </summary>
    public long? Cursor { get; init; }

    /// <summary>
    /// Maximum number of results (default: 100, max: 1000)
    /// </summary>
    [Maximum(1000)]
    public long Limit { get; init; } = 100L;
}
