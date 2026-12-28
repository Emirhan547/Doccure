using System.Security.Claims;
using System.Net.Http.Headers;
using Doccure.QueueService.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace Doccure.QueueService.Hubs;

[Authorize]
public sealed class QueueHub(
    IDoctorMembershipResolver doctorMembershipResolver,
    ILogger<QueueHub> logger) : Hub
{
    public override async Task OnConnectedAsync()
    {
        var user = Context.User;
        var userId = user?.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? user?.FindFirstValue("sub");

        if (string.IsNullOrWhiteSpace(userId))
        {
            Context.Abort();
            return;
        }

        var cancellationToken = Context.ConnectionAborted;
        await Groups.AddToGroupAsync(
            Context.ConnectionId,
            QueueHubGroups.User(userId),
            cancellationToken);

        if (user!.IsInRole("Admin"))
        {
            await Groups.AddToGroupAsync(
                Context.ConnectionId,
                QueueHubGroups.Admins,
                cancellationToken);
        }

        if (user.IsInRole("Patient"))
        {
            await Groups.AddToGroupAsync(
                Context.ConnectionId,
                QueueHubGroups.Patient(userId),
                cancellationToken);
        }

        if (user.IsInRole("Doctor"))
        {
            var accessToken = GetAccessToken(Context.GetHttpContext());
            var membership = await doctorMembershipResolver.ResolveAsync(
                accessToken,
                cancellationToken);

            if (membership is null ||
                string.IsNullOrWhiteSpace(membership.DoctorId) ||
                string.IsNullOrWhiteSpace(membership.BranchId))
            {
                logger.LogWarning(
                    "SignalR connection rejected because doctor membership could not be resolved. UserId: {UserId}",
                    userId);
                Context.Abort();
                return;
            }

            await Groups.AddToGroupAsync(
                Context.ConnectionId,
                QueueHubGroups.Doctor(membership.DoctorId),
                cancellationToken);

            await Groups.AddToGroupAsync(
                Context.ConnectionId,
                QueueHubGroups.Branch(membership.BranchId),
                cancellationToken);
        }

        await base.OnConnectedAsync();
    }

    private static string? GetAccessToken(HttpContext? httpContext)
    {
        if (httpContext is null)
        {
            return null;
        }

        var authorizationHeader = httpContext.Request.Headers.Authorization.ToString();
        if (AuthenticationHeaderValue.TryParse(authorizationHeader, out var authorization) &&
            string.Equals(authorization.Scheme, "Bearer", StringComparison.OrdinalIgnoreCase))
        {
            return authorization.Parameter;
        }

        var queryToken = httpContext.Request.Query["access_token"].ToString();
        return string.IsNullOrWhiteSpace(queryToken) ? null : queryToken;
    }
}
