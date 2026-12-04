using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Xarchive0.Core.Extensions;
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
    public StatusStatusResponse? Status { get; init; }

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
    public IReadOnlyDictionary<string, ExchangeStatus>? Exchanges
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Per-data-type status
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("data_types")]
    public IReadOnlyDictionary<string, DataTypeStatus>? DataTypes
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Number of active incidents
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("active_incidents")]
    public int? ActiveIncidents { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(StatusResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Status.ValueEquals(other.Status)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && Exchanges.ValueEquals(other.Exchanges)
            && DataTypes.ValueEquals(other.DataTypes)
            && ActiveIncidents.ValueEquals(other.ActiveIncidents)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Status);
        hash.AddValue(UpdatedAt);
        hash.AddValue(Exchanges);
        hash.AddValue(DataTypes);
        hash.AddValue(ActiveIncidents);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
