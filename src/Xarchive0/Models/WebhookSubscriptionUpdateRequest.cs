using System.Text.Json.Serialization;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

/// <summary>
/// Edit a rule in place. Send <c>filters</c> (or its alias <c>config</c>), <c>enabled</c>, or both; a field you leave out is left alone, and other keys are ignored. A configuration is validated exactly as on create. Send <c>{}</c> as the configuration to clear it. Changing the configuration never requires deleting and recreating the rule.
/// </summary>
public record WebhookSubscriptionUpdateRequest
{
    /// <summary>
    /// New rule configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("filters")]
    public WebhookSubscriptionConfig? Filters { get; init; }

    /// <summary>
    /// Alias of <c>filters</c>. Send one or the other.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("config")]
    public WebhookSubscriptionConfig? Config { get; init; }

    /// <summary>
    /// Your own on and off switch for the rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enabled")]
    public bool? Enabled { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
