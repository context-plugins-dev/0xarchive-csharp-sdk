using System.Net.Http;

namespace Xarchive0.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
