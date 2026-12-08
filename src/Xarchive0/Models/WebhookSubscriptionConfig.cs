using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Xarchive0.Core.Extensions;
using Xarchive0.Core.Models;
using Xarchive0.Models.AnyOf;

namespace Xarchive0.Models;

/// <summary>
/// What a subscription matches on. Every key is checked against the event type's catalog declaration, so an unknown key, an undeclared parameter or a condition on an undeclared metric is refused rather than ignored. The stored config is the normalised form: venues and addresses lowercased, declared parameters filled in at their defaults, and operators written in their canonical spelling.
/// </summary>
public record WebhookSubscriptionConfig
{
    /// <summary>
    /// Venue or venues to match, from the event type's <c>venues</c> list. Accepts a single string, a pipe separated string or a list. Omit to match every covered venue.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("venue")]
    public Venue0XarchiveWebhooksPreviewsApi? Venue { get; init; }

    /// <summary>
    /// Instrument symbols to match. Omit to match every symbol.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("symbols")]
    public IReadOnlyList<string>? Symbols { get; init; }

    /// <summary>
    /// Wallets to match, for an address scoped event type. Every address must already be on your watched list. Omit to match all of them.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("addresses")]
    public IReadOnlyList<string>? Addresses { get; init; }

    /// <summary>
    /// Parameter values for the event type, keyed by the parameter names it declares. A declared parameter you leave out is stored at its default. A declared parameter may also be written at the top level of the config.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("params")]
    public IReadOnlyDictionary<string, JsonElement>? Params
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Conditions on the event's metrics, all of which must hold for a delivery. At most 16 per subscription.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("conditions")]
    public IReadOnlyList<WebhookSubscriptionCondition>? Conditions { get; init; }

    /// <summary>
    /// Shorthand for a <c>notional_usd</c> at-or-above condition, kept for compatibility. It is stored as a condition, and it is mirrored back here as the loosest notional lower bound the config carries.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("min_notional_usd")]
    public double? MinNotionalUsd { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(WebhookSubscriptionConfig? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Venue.ValueEquals(other.Venue)
            && Symbols.ValueEquals(other.Symbols)
            && Addresses.ValueEquals(other.Addresses)
            && Params.ValueEquals(other.Params)
            && Conditions.ValueEquals(other.Conditions)
            && MinNotionalUsd.ValueEquals(other.MinNotionalUsd)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Venue);
        hash.AddValue(Symbols);
        hash.AddValue(Addresses);
        hash.AddValue(Params);
        hash.AddValue(Conditions);
        hash.AddValue(MinNotionalUsd);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
