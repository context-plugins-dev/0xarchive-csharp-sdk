using System;
using System.Collections.Generic;
using Xarchive0.Core.Authentication;
using Xarchive0.Core.Configuration;
using Xarchive0.Core.Hooks;
using Xarchive0.Servers;

namespace Xarchive0;

public class Xarchive0ClientOptions
{
    public ServerEnvironment Environment { get; set; } = ServerEnvironment.Default();
    public RetryOptions Retry { get; set; } = new();
    public LoggingOptions Logging { get; set; } = new();
    public TimeProvider TimeProvider { get; set; } = TimeProvider.System;
    public ServerOptions Server { get; set; } = new();
    public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(100);
    /// <summary>
    /// Maximum time to wait for the next frame of a streaming (SSE) response before the stream is
    /// torn down with a timeout. Bounds only the wait for the server between frames, never the
    /// caller's own processing time. Set to <c>System.Threading.Timeout.InfiniteTimeSpan</c> to wait
    /// indefinitely.
    /// </summary>
    public TimeSpan StreamReadTimeout { get; set; } = TimeSpan.FromSeconds(60);
    public IReadOnlyList<SdkHook> Hooks { get; set; } = [];
    /// <summary>
    /// API key for authentication. Get yours at https://0xarchive.io/dashboard
    /// </summary>
    public string? ApiKeyAuth { get; set; }
    public CredentialProvider<string>? ApiKeyAuthProvider { get; set; }
    /// <summary>
    /// Optional bearer access token. OAuth access tokens require the mcp:feedback.write scope.
    /// </summary>
    public string? BearerAuth { get; set; }
    public CredentialProvider<string>? BearerAuthProvider { get; set; }
    /// <summary>
    /// Optional browser session cookie. The API associates the submission with an account only after validating this credential.
    /// </summary>
    public string? BrowserSessionCookieAuth { get; set; }
    public CredentialProvider<string>? BrowserSessionCookieAuthProvider { get; set; }
}
