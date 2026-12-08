using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Xarchive0.Core.Extensions;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

/// <summary>
/// Without <c>0xArchive-Version</c>: the route's own object plus <c>success</c> and <c>meta.request_id</c>.
/// </summary>
public record DefaultShapeGetLatencyMetrics
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("measured_at")]
    public DateTimeOffset? MeasuredAt { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("exchanges")]
    public IReadOnlyDictionary<string, ExchangeLatency>? Exchanges
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonPropertyName("success")]
    public bool Success { get; } = true;

    [JsonPropertyName("meta")]
    public required Meta Meta
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DefaultShapeGetLatencyMetrics? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return MeasuredAt.ValueEquals(other.MeasuredAt)
            && Exchanges.ValueEquals(other.Exchanges)
            && Success.ValueEquals(other.Success)
            && Meta.ValueEquals(other.Meta)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(MeasuredAt);
        hash.AddValue(Exchanges);
        hash.AddValue(Success);
        hash.AddValue(Meta);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
