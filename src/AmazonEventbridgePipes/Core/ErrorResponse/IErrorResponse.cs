using System.Threading;
using System.Threading.Tasks;
using AmazonEventbridgePipes.Core.Models;

namespace AmazonEventbridgePipes.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
