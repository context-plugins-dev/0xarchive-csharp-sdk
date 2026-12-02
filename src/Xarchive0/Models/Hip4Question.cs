using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

/// <summary>
/// HIP-4 question: multi-choice resolver that groups N binary outcomes under one ballot. One named outcome per choice plus a fallback outcome that wins when no named choice resolves.
/// </summary>
public record Hip4Question
{
    /// <summary>
    /// Question identifier.
    /// </summary>
    [JsonPropertyName("question_id")]
    public required long QuestionId { get; init; }

    /// <summary>
    /// Question name as published on-chain (recurring markets use a generic name such as <c>Recurring</c>).
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>
    /// Pipe-delimited question metadata (class, underlying, expiry, price thresholds, period).
    /// </summary>
    [JsonPropertyName("description")]
    public required string Description { get; init; }

    /// <summary>
    /// Outcome ID that resolves Yes when no named outcome does.
    /// </summary>
    [JsonPropertyName("fallback_outcome_id")]
    public required long FallbackOutcomeId { get; init; }

    /// <summary>
    /// Outcome IDs of the named choices grouped under this question.
    /// </summary>
    [JsonPropertyName("named_outcome_ids")]
    public required IReadOnlyList<long> NamedOutcomeIds { get; init; }

    /// <summary>
    /// Subset of <c>named_outcome_ids</c> that have already settled.
    /// </summary>
    [JsonPropertyName("settled_named_outcomes")]
    public required IReadOnlyList<long> SettledNamedOutcomes { get; init; }

    /// <summary>
    /// When this question was first observed by 0xArchive (UTC).
    /// </summary>
    [JsonPropertyName("first_seen_at")]
    public required DateTimeOffset FirstSeenAt { get; init; }

    /// <summary>
    /// When this question row was last updated (UTC).
    /// </summary>
    [JsonPropertyName("last_updated_at")]
    public required DateTimeOffset LastUpdatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
