using System.Net;
using Doccure.WebUI.Services.AppointmentServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Doccure.WebUI.Controllers;

[Authorize(Roles = "Admin,Doctor,Patient")]
[Route("Notifications")]
public sealed class QueueNotificationsController(
    IAppointmentService appointmentService,
    ILogger<QueueNotificationsController> logger) : Controller
{
    [HttpGet("HubAccessToken")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> HubAccessToken(CancellationToken cancellationToken)
    {
        try
        {
            // The typed API client runs SessionBearerTokenHandler first. This ensures
            // the access token is refreshed before it is returned for the SignalR handshake.
            if (User.IsInRole("Admin"))
                await appointmentService.GetAllAsync(cancellationToken);
            else
                await appointmentService.GetMineAsync(cancellationToken);

            await HttpContext.Session.LoadAsync(cancellationToken);
            var accessToken = HttpContext.Session.GetString("JwtToken");
            if (string.IsNullOrWhiteSpace(accessToken))
                return Unauthorized();

            Response.Headers["Cache-Control"] = "no-store, no-cache, must-revalidate";
            Response.Headers["Pragma"] = "no-cache";
            Response.Headers["Expires"] = "0";
            return Ok(new { accessToken });
        }
        catch (UnauthorizedAccessException exception) when (exception.Message == "403")
        {
            return Forbid();
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized();
        }
        catch (HttpRequestException exception)
        {
            logger.LogWarning(exception, "SignalR access token hazırlanırken API Gateway erişilemedi.");
            return StatusCode(StatusCodes.Status503ServiceUnavailable);
        }
    }
}
