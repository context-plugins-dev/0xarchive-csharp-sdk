using System.Threading;
using System.Threading.Tasks;
using Xarchive0.Core.Models;

namespace Xarchive0.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
