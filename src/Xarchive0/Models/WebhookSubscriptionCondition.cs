using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using Xarchive0.Core.Extensions;
using Xarchive0.Core.Models;
using Xarchive0.Models.Enums;

namespace Xarchive0.Models;

/// <summary>
/// One condition on an event metric. The operator vocabulary is grouped by the metric's type; see <c>operators</c> on the event type.
/// </summary>
public record WebhookSubscriptionCondition
{
    /// <summary>
    /// A metric declared by the event type.
    /// </summary>
    [JsonPropertyName("metric")]
    public required string Metric
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Comparison to apply. Symbol spellings such as <c>&gt;=</c> are accepted on the way in and stored in the canonical spelling shown here.
    /// </summary>
    [JsonPropertyName("op")]
    public required Op Op
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// What to compare against. A number, string, boolean or RFC 3339 timestamp for a single value comparison; a two entry <c>[low, high]</c> list for <c>between</c> and <c>not_between</c>; a non-empty list for <c>in</c> and <c>not_in</c>. Omitted for <c>is_empty</c> and <c>is_not_empty</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("value")]
    public JsonElement? Value { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(WebhookSubscriptionCondition? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Metric.ValueEquals(other.Metric)
            && Op.ValueEquals(other.Op)
            && Value.ValueEquals(other.Value)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Metric);
        hash.AddValue(Op);
        hash.AddValue(Value);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
