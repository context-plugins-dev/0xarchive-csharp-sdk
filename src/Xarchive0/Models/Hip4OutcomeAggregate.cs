using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Xarchive0.Core.Extensions;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

/// <summary>
/// Per-outcome aggregate (both sides combined). Returned by <c>/outcomes</c> (list, without <c>aggregated_oi</c>) and <c>/outcomes/{outcome_id}</c> (detail, with <c>aggregated_oi</c> populated).
/// </summary>
public record Hip4OutcomeAggregate
{
    /// <summary>
    /// Numeric outcome identifier
    /// </summary>
    [JsonPropertyName("outcome_id")]
    public required long OutcomeId { get; init; }

    /// <summary>
    /// Human-readable outcome name (without per-side suffix)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// Pipe-delimited recurring-market metadata as emitted upstream
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description_raw")]
    public string? DescriptionRaw { get; init; }

    /// <summary>
    /// Outcome class (e.g., <c>priceBinary</c>)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("class")]
    public string? Class { get; init; }

    /// <summary>
    /// Underlying asset for recurring price-binary outcomes
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("underlying")]
    public string? Underlying { get; init; }

    /// <summary>
    /// Settlement timestamp (UTC)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("expiry")]
    public DateTimeOffset? Expiry { get; init; }

    /// <summary>
    /// Target price for the binary outcome
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("target_price")]
    public double? TargetPrice { get; init; }

    /// <summary>
    /// Cadence of the recurring market (e.g., <c>1d</c>, <c>1h</c>)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("period")]
    public string? Period { get; init; }

    /// <summary>
    /// Per-side specs. Typically two elements: side 0 (Yes) and side 1 (No).
    /// </summary>
    [JsonPropertyName("side_specs")]
    public required IReadOnlyList<Hip4SideSpec> SideSpecs
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Whether the outcome has settled
    /// </summary>
    [JsonPropertyName("is_settled")]
    public required bool IsSettled { get; init; }

    /// <summary>
    /// Lifecycle status (<c>live</c>, <c>settled</c>, ...)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public string? Status { get; init; }

    /// <summary>
    /// Last time the outcome was seen upstream
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("source_seen_at")]
    public DateTimeOffset? SourceSeenAt { get; init; }

    /// <summary>
    /// Display/paired/parity OI aggregates. Populated ONLY on the <c>/outcomes/{outcome_id}</c> detail response. Omitted (or null) on the <c>/outcomes</c> list response.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("aggregated_oi")]
    public Hip4AggregatedOi? AggregatedOi { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Hip4OutcomeAggregate? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return OutcomeId.ValueEquals(other.OutcomeId)
            && Name.ValueEquals(other.Name)
            && DescriptionRaw.ValueEquals(other.DescriptionRaw)
            && Class.ValueEquals(other.Class)
            && Underlying.ValueEquals(other.Underlying)
            && Expiry.ValueEquals(other.Expiry)
            && TargetPrice.ValueEquals(other.TargetPrice)
            && Period.ValueEquals(other.Period)
            && SideSpecs.ValueEquals(other.SideSpecs)
            && IsSettled.ValueEquals(other.IsSettled)
            && Status.ValueEquals(other.Status)
            && SourceSeenAt.ValueEquals(other.SourceSeenAt)
            && AggregatedOi.ValueEquals(other.AggregatedOi)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(OutcomeId);
        hash.AddValue(Name);
        hash.AddValue(DescriptionRaw);
        hash.AddValue(Class);
        hash.AddValue(Underlying);
        hash.AddValue(Expiry);
        hash.AddValue(TargetPrice);
        hash.AddValue(Period);
        hash.AddValue(SideSpecs);
        hash.AddValue(IsSettled);
        hash.AddValue(Status);
        hash.AddValue(SourceSeenAt);
        hash.AddValue(AggregatedOi);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
