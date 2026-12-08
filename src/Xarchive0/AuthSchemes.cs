using Xarchive0.Core;
using Xarchive0.Core.Authentication;
using Xarchive0.Core.Authentication.ApiKey;
using Xarchive0.Core.Authentication.Bearer;

namespace Xarchive0;

internal sealed class AuthSchemes
{
    public IAuthScheme ApiKeyAuth { get; }
    public IAuthScheme BearerAuth { get; }
    public IAuthScheme BrowserSessionCookieAuth { get; }

    public AuthSchemes(Xarchive0ClientOptions options)
    {
        ApiKeyAuth =
            ApiKeyHeaderScheme.Create(
                "ApiKeyAuth",
                "X-API-Key",
                options.ApiKeyAuthProvider,
                options.ApiKeyAuth ?? EnvironmentVariables.Get("XARCHIVE0_API_KEY_AUTH"));
        BearerAuth =
            BearerAuthScheme.Create(
                "BearerAuth",
                options.BearerAuthProvider,
                options.BearerAuth ?? EnvironmentVariables.Get("XARCHIVE0_BEARER_AUTH"));
        BrowserSessionCookieAuth =
            ApiKeyCookieScheme.Create(
                "BrowserSessionCookieAuth",
                "ox_access_token",
                options.BrowserSessionCookieAuthProvider,
                options.BrowserSessionCookieAuth ?? EnvironmentVariables.Get("XARCHIVE0_BROWSER_SESSION_COOKIE_AUTH"));
    }
}
