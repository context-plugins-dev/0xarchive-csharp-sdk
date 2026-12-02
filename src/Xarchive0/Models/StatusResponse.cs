using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;
using Xarchive0.Models.Enums;

namespace Xarchive0.Models;

/// <summary>
/// Overall system status
/// </summary>
public record StatusResponse
{
    /// <summary>
    /// Overall system status
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public Status2? Status { get; init; }

    /// <summary>
    /// When this status was computed
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updated_at")]
    public DateTimeOffset? UpdatedAt { get; init; }

    /// <summary>
    /// Per-exchange status
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("exchanges")]
    public IReadOnlyDictionary<string, ExchangeStatus>? Exchanges { get; init; }

    /// <summary>
    /// Per-data-type status
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("data_types")]
    public IReadOnlyDictionary<string, DataTypeStatus>? DataTypes { get; init; }

    /// <summary>
    /// Number of active incidents
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("active_incidents")]
    public int? ActiveIncidents { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
