using System.Text.Json.Serialization;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

/// <summary>
/// Public lightweight API/site statistics.
/// </summary>
public record StatsResponse
{
    /// <summary>
    /// Current L4 open-order count used by public status/product surfaces.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("l4_open_orders")]
    public long? L4OpenOrders { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
