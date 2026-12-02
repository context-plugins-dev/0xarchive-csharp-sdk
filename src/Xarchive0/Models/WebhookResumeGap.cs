using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

/// <summary>
/// The window a resume just closed. Nothing is buffered while a rule is paused, so this describes what was missed rather than replaying it.
/// </summary>
public record WebhookResumeGap
{
    /// <summary>
    /// Start of the gap.
    /// </summary>
    [JsonPropertyName("paused_at")]
    public required DateTimeOffset? PausedAt { get; init; }

    /// <summary>
    /// End of the gap.
    /// </summary>
    [JsonPropertyName("resumed_at")]
    public required DateTimeOffset? ResumedAt { get; init; }

    /// <summary>
    /// The gap as a window to re-read for yourself.
    /// </summary>
    [JsonPropertyName("replay_window")]
    public required ReplayWindow ReplayWindow { get; init; }

    /// <summary>
    /// Cause of the pause that was cleared. Null on a bulk resume whose rules were paused for more than one reason; each rule then carries its own.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reason")]
    public string? Reason { get; init; }

    /// <summary>
    /// Distinct causes across the resumed rules. Present on a bulk resume only.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reasons")]
    public IReadOnlyList<string>? Reasons { get; init; }

    /// <summary>
    /// The cause in plain words.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pause_message")]
    public string? PauseMessage { get; init; }

    /// <summary>
    /// Matches suppressed inside the window. Null when the rules were address scoped, because a paused address scoped rule is left out of the scan entirely and its occurrences were never looked at.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("suppressed_count")]
    public long? SuppressedCount { get; init; }

    /// <summary>
    /// Whether anything inside the window was counted. False means the count is null because nothing was looked at, not because nothing happened.
    /// </summary>
    [JsonPropertyName("counted")]
    public required bool Counted { get; init; }

    /// <summary>
    /// First suppressed match inside the window.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("suppressed_first_at")]
    public DateTimeOffset? SuppressedFirstAt { get; init; }

    /// <summary>
    /// Most recent suppressed match inside the window.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("suppressed_last_at")]
    public DateTimeOffset? SuppressedLastAt { get; init; }

    /// <summary>
    /// How many of the resumed rules were address scoped, and therefore not counted. Present on a bulk resume only.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("uncounted_subscriptions")]
    public int? UncountedSubscriptions { get; init; }

    /// <summary>
    /// What can and cannot be recovered for the window, and how.
    /// </summary>
    [JsonPropertyName("note")]
    public required string Note { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
