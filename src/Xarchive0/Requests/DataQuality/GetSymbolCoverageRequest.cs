using Xarchive0.Models.Enums;

namespace Xarchive0.Requests.DataQuality;

/// <summary>
/// The inputs of the GetSymbolCoverage operation.
/// </summary>
public sealed record GetSymbolCoverageRequest
{
    /// <summary>
    /// Exchange name
    /// </summary>
    public required Exchange Exchange { get; init; }

    /// <summary>
    /// Symbol name (e.g., BTC, ETH)
    /// </summary>
    public required string Symbol { get; init; }

    /// <summary>
    /// Start of gap detection window (Unix milliseconds). Default: now - 30 days.
    /// </summary>
    public long? From { get; init; }

    /// <summary>
    /// End of gap detection window (Unix milliseconds). Default: now.
    /// </summary>
    public long? To { get; init; }
}
