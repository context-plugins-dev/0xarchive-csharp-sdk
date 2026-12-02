using Xarchive0.Core.Validation.Attributes;

namespace Xarchive0.Requests.DataQuality;

/// <summary>
/// The inputs of the GetSlaMetrics operation.
/// </summary>
public sealed record GetSlaMetricsRequest
{
    /// <summary>
    /// Year (defaults to current year)
    /// </summary>
    public int? Year { get; init; }

    /// <summary>
    /// Month 1-12 (defaults to current month)
    /// </summary>
    [Minimum(1)]
    [Maximum(12)]
    public int? Month { get; init; }
}
