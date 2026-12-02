using System.Text.Json.Serialization;
using Xarchive0.Core.Models;
using Xarchive0.Models.Enums;

namespace Xarchive0.Models;

public record SlaActual
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("uptime")]
    public double? Uptime { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("uptime_status")]
    public UptimeStatus? UptimeStatus { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("data_completeness")]
    public CompletenessMetrics? DataCompleteness { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("completeness_status")]
    public CompletenessStatus? CompletenessStatus { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("api_latency_p99_ms")]
    public int? ApiLatencyP99Ms { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("latency_status")]
    public LatencyStatus? LatencyStatus { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
