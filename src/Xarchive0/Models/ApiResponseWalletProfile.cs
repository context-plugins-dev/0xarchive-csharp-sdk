using System.Text.Json.Serialization;
using Xarchive0.Core.Models;
using Xarchive0.Models.AllOf;

namespace Xarchive0.Models;

public record ApiResponseWalletProfile
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("success")]
    public bool? Success { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("data")]
    public WalletProfile? Data { get; init; }

    /// <summary>
    /// Deprecated name of <c>ResponseMeta</c>, kept so existing references resolve.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("meta")]
    public ApiMeta? Meta { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
