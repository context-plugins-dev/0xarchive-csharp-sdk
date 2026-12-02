using Xarchive0.Core.Validation.Attributes;
using Xarchive0.Models.Enums;

namespace Xarchive0.Requests.LighterL3OrderBook;

/// <summary>
/// The inputs of the GetLighterL3OrderbookHistory operation.
/// </summary>
public sealed record GetLighterL3OrderbookHistoryRequest
{
    /// <summary>
    /// Trading pair symbol (e.g., BTC, ETH, SOL)
    /// </summary>
    public required string Symbol { get; init; }

    /// <summary>
    /// Start timestamp in Unix milliseconds. Defaults to 24 hours before the request. ISO 8601 strings are rejected.
    /// </summary>
    public long? Start { get; init; }

    /// <summary>
    /// End timestamp in Unix milliseconds. Defaults to now. ISO 8601 strings are rejected.
    /// </summary>
    public long? End { get; init; }

    /// <summary>
    /// Timestamp cursor in Unix milliseconds from the previous response metadata.
    /// </summary>
    public long? Cursor { get; init; }

    /// <summary>
    /// Maximum number of snapshots per response; effective values are clamped to 1–1000 (default: 100).
    /// </summary>
    [Maximum(1000)]
    public long Limit { get; init; } = 100L;

    /// <summary>
    /// Optional history resolution. Canonical values are checkpoint (default), 30s, 10s, 1s, and tick.
    /// </summary>
    public Granularity0XArchiveLighterL3OrderBookApi Granularity { get; init; } = Granularity0XArchiveLighterL3OrderBookApi.Checkpoint;

    /// <summary>
    /// Optional numeric Lighter account index filter.
    /// </summary>
    public long? Account { get; init; }
}
