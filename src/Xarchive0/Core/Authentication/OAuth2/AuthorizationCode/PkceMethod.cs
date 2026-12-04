using System.Text.Json.Serialization;

namespace Xarchive0.Core.Authentication.OAuth2.AuthorizationCode;

[JsonConverter(typeof(JsonStringEnumConverter<PkceMethod>))]
public enum PkceMethod
{
    S256,
    [JsonStringEnumMemberName("plain")]
    Plain,
}
