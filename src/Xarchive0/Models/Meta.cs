using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

public record Meta
{
    /// <summary>
    /// Unique request ID for support.
    /// </summary>
    [JsonPropertyName("request_id")]
    public required Guid RequestId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
