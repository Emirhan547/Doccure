using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Doccure.OrderService.Security;

public sealed class InternalServiceKeyAuthorizationFilter(IConfiguration configuration)
    : IAsyncAuthorizationFilter
{
    private const string HeaderName = "X-Doccure-Service-Key";

    public Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        var expectedKey = configuration["InternalService:ApiKey"];
        if (string.IsNullOrWhiteSpace(expectedKey))
        {
            context.Result = new ObjectResult(new ProblemDetails
            {
                Title = "Internal service authentication is not configured.",
                Status = StatusCodes.Status503ServiceUnavailable
            })
            {
                StatusCode = StatusCodes.Status503ServiceUnavailable
            };
            return Task.CompletedTask;
        }

        var providedKey = context.HttpContext.Request.Headers[HeaderName].ToString();
        var expectedBytes = Encoding.UTF8.GetBytes(expectedKey);
        var providedBytes = Encoding.UTF8.GetBytes(providedKey);

        if (providedBytes.Length == 0 ||
            !CryptographicOperations.FixedTimeEquals(expectedBytes, providedBytes))
        {
            context.Result = new UnauthorizedResult();
        }

        return Task.CompletedTask;
    }
}
