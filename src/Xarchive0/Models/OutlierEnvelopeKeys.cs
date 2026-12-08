using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

/// <summary>
/// Keys added to the default body of the data quality routes and <c>/v1/status/coverage</c>: <c>success</c> first and <c>meta.request_id</c> last. The rest of the body is unchanged. With <c>0xArchive-Version: 2026-10-01</c> the body is the standard envelope instead, with the route's own object under <c>data</c>.
/// </summary>
public record OutlierEnvelopeKeys
{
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
}
