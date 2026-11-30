using CatalogHub.Application.Products;

using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace CatalogHub.Api.ErrorHandling;

internal sealed class GlobalExceptionHandler(IProblemDetailsService problemDetailsService) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        ProblemDetails? problemDetails = exception switch
        {
            DuplicateSkuException duplicateSku => new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "Duplicate SKU",
                Detail = duplicateSku.Message,
                Extensions = { ["code"] = "product.duplicate_sku", ["sku"] = duplicateSku.Sku }
            },
            ArgumentException argument => new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Invalid request",
                Detail = argument.Message,
                Extensions = { ["code"] = "request.invalid" }
            },
            _ => null
        };

        if (problemDetails is null)
        {
            return false;
        }

        httpContext.Response.StatusCode = problemDetails.Status ?? StatusCodes.Status500InternalServerError;

        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = problemDetails,
            Exception = exception
        });
    }
}
