using Xarchive0.Core.Validation.Attributes;
using Xarchive0.Models.Enums;

namespace Xarchive0.Requests.LighterOrderBook;

/// <summary>
/// The inputs of the GetLighterOrderbookHistory operation.
/// </summary>
public sealed record GetLighterOrderbookHistoryRequest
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
    public long? Cursor { get; init; }

    /// <summary>
    /// Maximum number of results (default: 100, max: 1000)
    /// </summary>
    [Maximum(1000)]
    public int Limit { get; init; } = 100;

    /// <summary>
    /// Requested price levels per side. The Lighter native L2 route includes all served levels.
    /// </summary>
    public int? Depth { get; init; }

    /// <summary>
    /// Data resolution: checkpoint (1min, default), 30s, 10s, 1s, tick. Checkpoint history starts January 29, 2026; 30s/10s/1s start January 30, 2026. Billed per row returned (about 1 credit per 1,000 rows, minimum 1 credit per request). Higher resolutions return more rows. <b>Note:</b> When granularity=tick, the response format changes to return <c>checkpoint</c> and <c>deltas</c> instead of a <c>data</c> array.
    /// </summary>
    public Granularity0XArchiveLighterL3OrderBookApi Granularity { get; init; } = Granularity0XArchiveLighterL3OrderBookApi.Checkpoint;
}
