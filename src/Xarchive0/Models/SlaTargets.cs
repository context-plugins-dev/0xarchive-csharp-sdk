using System.Text.Json.Serialization;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

public record SlaTargets
{
    /// <summary>
    /// Uptime target percentage
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("uptime")]
    public double? Uptime { get; init; }

    /// <summary>
    /// Data completeness target percentage
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("data_completeness")]
    public double? DataCompleteness { get; init; }

    /// <summary>
    /// API P99 latency target in ms
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("api_latency_p99_ms")]
    public int? ApiLatencyP99Ms { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
