using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Xarchive0.Core.Exceptions;
using Xarchive0.Core.Models;

namespace Xarchive0.Core.Authentication;

internal sealed class UnconfiguredAuthScheme(string name) : IAuthScheme
{
    public string Name { get; } = name;

    public ValueTask<AuthOutcome> Apply(HttpRequestMessage request, CancellationToken cancellationToken) =>
        throw AuthSchemeException.Unconfigured(CallContext.For(request), MissingSchemes.Of([[Name]]));
}
