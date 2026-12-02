using System.Text.Json.Serialization;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

/// <summary>
/// Successful SIWE verification response for an existing wallet account. The route also sets auth cookies for browser/session flows.
/// </summary>
public record Web3AuthResponse
{
    [JsonPropertyName("success")]
    public required bool Success { get; init; }

    [JsonPropertyName("user")]
    public required Web3UserInfo User { get; init; }

    /// <summary>
    /// Always false. SIWE verification does not create wallet accounts.
    /// </summary>
    [JsonPropertyName("is_new_user")]
    public string IsNewUser { get; } = "False";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
