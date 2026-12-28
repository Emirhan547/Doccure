using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Doccure.WebUI.Dtos.TokenDtos;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace Doccure.WebUI.Infrastructure.Http;

/// <summary>
/// Adds the current session JWT to API requests and transparently rotates it
/// once when the API Gateway returns 401. The refresh client deliberately does
/// not use this handler, preventing recursive refresh calls.
/// </summary>
public sealed class SessionBearerTokenHandler(
    IHttpContextAccessor httpContextAccessor,
    IHttpClientFactory httpClientFactory,
    ILogger<SessionBearerTokenHandler> logger) : DelegatingHandler
{
    private static readonly SemaphoreSlim RefreshGate = new(1, 1);

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        var context = httpContextAccessor.HttpContext;
        if (context is null)
        {
            return await base.SendAsync(request, cancellationToken);
        }

        await context.Session.LoadAsync(cancellationToken);

        var accessToken = context.Session.GetString("JwtToken");
        if (ShouldRefresh(context.Session))
        {
            var refreshed = await RefreshSessionAsync(context, accessToken, cancellationToken);
            if (refreshed)
            {
                accessToken = context.Session.GetString("JwtToken");
            }
        }

        if (string.IsNullOrWhiteSpace(accessToken))
        {
            if (string.IsNullOrWhiteSpace(context.Session.GetString("RefreshToken")) &&
                context.User.Identity?.IsAuthenticated == true)
            {
                await ClearAuthenticationAsync(context);
            }

            return await base.SendAsync(request, cancellationToken);
        }

        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        var replayRequest = await CloneRequestAsync(request, cancellationToken);
        var response = await base.SendAsync(request, cancellationToken);

        if (response.StatusCode != HttpStatusCode.Unauthorized)
        {
            replayRequest.Dispose();
            return response;
        }

        if (string.IsNullOrWhiteSpace(context.Session.GetString("RefreshToken")))
        {
            replayRequest.Dispose();
            await ClearAuthenticationAsync(context);
            return response;
        }

        response.Dispose();
        var retryReady = await RefreshSessionAsync(context, accessToken, cancellationToken);
        var newAccessToken = context.Session.GetString("JwtToken");

        if (!retryReady || string.IsNullOrWhiteSpace(newAccessToken))
        {
            replayRequest.Dispose();
            return new HttpResponseMessage(HttpStatusCode.Unauthorized)
            {
                RequestMessage = request,
                ReasonPhrase = "WebUI oturumu yenilenemedi."
            };
        }

        replayRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", newAccessToken);
        return await base.SendAsync(replayRequest, cancellationToken);
    }

    private static bool ShouldRefresh(ISession session)
    {
        var token = session.GetString("RefreshToken");
        if (string.IsNullOrWhiteSpace(token))
        {
            return false;
        }

        var expiry = session.GetString("AccessTokenExpiresAtUtc");
        return !DateTime.TryParse(expiry, null, System.Globalization.DateTimeStyles.RoundtripKind, out var expiresAt)
            || expiresAt <= DateTime.UtcNow.AddSeconds(45);
    }

    private async Task<bool> RefreshSessionAsync(
        HttpContext context,
        string? accessTokenUsed,
        CancellationToken cancellationToken)
    {
        await RefreshGate.WaitAsync(cancellationToken);
        try
        {
            await context.Session.LoadAsync(cancellationToken);
            var currentAccessToken = context.Session.GetString("JwtToken");

            // Another request may already have rotated this user's refresh token.
            if (!string.IsNullOrWhiteSpace(currentAccessToken) &&
                !string.Equals(currentAccessToken, accessTokenUsed, StringComparison.Ordinal) &&
                !ShouldRefresh(context.Session))
            {
                return true;
            }

            var refreshToken = context.Session.GetString("RefreshToken");
            if (string.IsNullOrWhiteSpace(refreshToken))
            {
                return false;
            }

            try
            {
                var client = httpClientFactory.CreateClient("IdentityRefresh");
                using var response = await client.PostAsJsonAsync(
                    "api/logins/refresh",
                    new { RefreshToken = refreshToken },
                    cancellationToken);

                if (response.StatusCode is HttpStatusCode.BadRequest or HttpStatusCode.Unauthorized)
                {
                    await ClearAuthenticationAsync(context);
                    return false;
                }

                if (!response.IsSuccessStatusCode)
                {
                    logger.LogWarning("Identity refresh endpoint returned HTTP {StatusCode}.", (int)response.StatusCode);
                    return false;
                }

                var tokenPair = await response.Content.ReadFromJsonAsync<TokenResponseDto>(
                    cancellationToken: cancellationToken);

                if (tokenPair is null ||
                    string.IsNullOrWhiteSpace(tokenPair.AccessToken) ||
                    string.IsNullOrWhiteSpace(tokenPair.RefreshToken))
                {
                    logger.LogWarning("Identity refresh endpoint returned an invalid token pair.");
                    return false;
                }

                context.Session.SetString("JwtToken", tokenPair.AccessToken);
                context.Session.SetString("RefreshToken", tokenPair.RefreshToken);
                context.Session.SetString("AccessTokenExpiresAtUtc", tokenPair.AccessTokenExpiresAtUtc.ToString("O"));
                context.Session.SetString("RefreshTokenExpiresAtUtc", tokenPair.RefreshTokenExpiresAtUtc.ToString("O"));

                if (context.User.Identity?.IsAuthenticated == true)
                {
                    await context.SignInAsync(
                        CookieAuthenticationDefaults.AuthenticationScheme,
                        context.User,
                        new AuthenticationProperties
                        {
                            IsPersistent = false,
                            ExpiresUtc = new DateTimeOffset(DateTime.SpecifyKind(
                                tokenPair.RefreshTokenExpiresAtUtc,
                                DateTimeKind.Utc))
                        });
                }

                return true;
            }
            catch (HttpRequestException exception)
            {
                logger.LogWarning(exception, "Identity refresh request could not reach the API Gateway.");
                return false;
            }
        }
        finally
        {
            RefreshGate.Release();
        }
    }

    private static async Task ClearAuthenticationAsync(HttpContext context)
    {
        context.Session.Clear();
        await context.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    }

    private static async Task<HttpRequestMessage> CloneRequestAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        var clone = new HttpRequestMessage(request.Method, request.RequestUri)
        {
            Version = request.Version,
            VersionPolicy = request.VersionPolicy
        };

        foreach (var header in request.Headers)
        {
            clone.Headers.TryAddWithoutValidation(header.Key, header.Value);
        }

        if (request.Content is not null)
        {
            var bytes = await request.Content.ReadAsByteArrayAsync(cancellationToken);
            clone.Content = new ByteArrayContent(bytes);
            foreach (var header in request.Content.Headers)
            {
                clone.Content.Headers.TryAddWithoutValidation(header.Key, header.Value);
            }
        }

        return clone;
    }
}
