using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Xarchive0.Core.Extensions;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

/// <summary>
/// One occurrence that would have been delivered, in the shape the delivered payload carries.
/// </summary>
public record WebhookPreviewOccurrence
{
    /// <summary>
    /// The occurrence's own timestamp. A real delivery's <c>observed_at</c> is this plus the time it takes to see the occurrence.
    /// </summary>
    [JsonPropertyName("observed_at_estimate")]
    public required DateTimeOffset ObservedAtEstimate { get; init; }

    /// <summary>
    /// The occurrence body, the same <c>data</c> a delivery would carry.
    /// </summary>
    [JsonPropertyName("data")]
    public required IReadOnlyDictionary<string, JsonElement> Data
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(WebhookPreviewOccurrence? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ObservedAtEstimate.ValueEquals(other.ObservedAtEstimate)
            && Data.ValueEquals(other.Data)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ObservedAtEstimate);
        hash.AddValue(Data);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
