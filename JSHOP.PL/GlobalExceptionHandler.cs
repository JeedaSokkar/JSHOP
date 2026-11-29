
using JSHOP.BLL.Common.Results;
using Microsoft.AspNetCore.Diagnostics;

namespace JSHOP.PL
{
    public class GlobalExceptionHandler : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            var result = Result<object>.Failure(
                new Error(
                    "INTERNAL_SERVER_ERROR",
                    "An unexpected error occurred."
                )
            );

            httpContext.Response.StatusCode =
                StatusCodes.Status500InternalServerError;

            await httpContext.Response.WriteAsJsonAsync(
                result,
                cancellationToken
            );

            return true;
        }
    }
}
