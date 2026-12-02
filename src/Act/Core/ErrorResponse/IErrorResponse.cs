using System.Threading;
using System.Threading.Tasks;
using Act.Core.Models;

namespace Act.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
