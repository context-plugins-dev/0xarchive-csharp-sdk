using System.Text.Json.Serialization;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

/// <summary>
/// One rung of the threshold ladder: the daily rate the same configuration would have had at a different threshold.
/// </summary>
public record WebhookEstimateRung
{
    /// <summary>
    /// Threshold on the primary metric.
    /// </summary>
    [JsonPropertyName("value")]
    public required double Value { get; init; }

    /// <summary>
    /// Deliveries a day at that threshold, everything else unchanged.
    /// </summary>
    [JsonPropertyName("per_day")]
    public required double PerDay { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
