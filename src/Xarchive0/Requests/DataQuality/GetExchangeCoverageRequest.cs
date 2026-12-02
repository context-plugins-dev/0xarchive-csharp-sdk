using Xarchive0.Models.Enums;

namespace Xarchive0.Requests.DataQuality;

/// <summary>
/// The inputs of the GetExchangeCoverage operation.
/// </summary>
public sealed record GetExchangeCoverageRequest
{
    /// <summary>
    /// Exchange name
    /// </summary>
    public required Exchange Exchange { get; init; }
}
