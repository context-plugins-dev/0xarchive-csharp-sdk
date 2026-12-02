using Xarchive0.Core;
using Xarchive0.Core.Authentication;
using Xarchive0.Core.Authentication.ApiKey;

namespace Xarchive0;

internal sealed class AuthSchemes
{
    public IAuthScheme ApiKeyAuth { get; }

    public AuthSchemes(Xarchive0ClientOptions options)
    {
        ApiKeyAuth =
            ApiKeyHeaderScheme.Create(
                "ApiKeyAuth",
                "X-API-Key",
                options.ApiKeyAuthProvider,
                options.ApiKeyAuth ?? EnvironmentVariables.Get("XARCHIVE0_API_KEY_AUTH"));
    }
}
