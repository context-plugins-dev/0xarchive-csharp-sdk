using System.Text.Json.Serialization;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

public record Web3ErrorResponseError
{
    [JsonPropertyName("code")]
    public required int Code { get; init; }

    [JsonPropertyName("error")]
    public required string Error { get; init; }

    [JsonPropertyName("error_code")]
    public required string ErrorCode { get; init; }

    [JsonPropertyName("request_id")]
    public required string RequestId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
