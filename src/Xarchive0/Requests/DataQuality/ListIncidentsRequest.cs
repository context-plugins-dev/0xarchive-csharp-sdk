using Xarchive0.Core.Validation.Attributes;
using Xarchive0.Models.Enums;

namespace Xarchive0.Requests.DataQuality;

/// <summary>
/// The inputs of the ListIncidents operation.
/// </summary>
public sealed record ListIncidentsRequest
{
    /// <summary>
    /// Filter by incident status
    /// </summary>
    public StatusOpen? Status { get; init; }

    /// <summary>
    /// Filter by exchange
    /// </summary>
    public string? Exchange { get; init; }

    /// <summary>
    /// Only show incidents starting after this timestamp (Unix ms)
    /// </summary>
    public long? Since { get; init; }

    /// <summary>
    /// Maximum results per page (default: 20, max: 100)
    /// </summary>
    [Maximum(100)]
    public int Limit { get; init; } = 20;

    /// <summary>
    /// Pagination offset
    /// </summary>
    public int Offset { get; init; } = 0;
}
