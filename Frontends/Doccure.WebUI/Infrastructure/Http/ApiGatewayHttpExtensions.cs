using System.Net;

namespace Doccure.WebUI.Infrastructure.Http;

public static class ApiGatewayHttpExtensions
{
    public static async Task EnsureGatewaySuccessAsync(
        this HttpResponseMessage response,
        CancellationToken cancellationToken = default)
    {
        if (response.IsSuccessStatusCode)
        {
            return;
        }

        if (response.StatusCode == HttpStatusCode.Unauthorized)
        {
            throw new UnauthorizedAccessException("401");
        }

        if (response.StatusCode == HttpStatusCode.Forbidden)
        {
            throw new UnauthorizedAccessException("403");
        }

        var body = await response.Content.ReadAsStringAsync(cancellationToken);
        var detail = string.IsNullOrWhiteSpace(body)
            ? response.ReasonPhrase
            : body;

        throw new HttpRequestException(
            $"API Gateway isteği başarısız oldu. HTTP {(int)response.StatusCode}: {detail}",
            inner: null,
            statusCode: response.StatusCode);
    }
}
