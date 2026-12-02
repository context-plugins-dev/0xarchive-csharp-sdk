using Xarchive0.Core.Validation.Attributes;
using Xarchive0.Models.AnyOf;

namespace Xarchive0.Requests.HyperliquidSpot;

/// <summary>
/// The inputs of the GetHyperliquidSpotUserTwap operation.
/// </summary>
public sealed record GetHyperliquidSpotUserTwapRequest
{
    /// <summary>
    /// Hyperliquid user address.
    /// </summary>
    public required string User { get; init; }

    /// <summary>
    /// Start timestamp for bounded historical queries.
    /// </summary>
    public Start? Start { get; init; }

    /// <summary>
    /// End timestamp for bounded historical queries.
    /// </summary>
    public End? End { get; init; }

    /// <summary>
    /// Cursor for pagination. Use the value from the previous response metadata.
    /// </summary>
    public string? Cursor { get; init; }

    /// <summary>
    /// Maximum number of records to return.
    /// </summary>
    [Maximum(10000)]
    public int Limit { get; init; } = 100;
}
